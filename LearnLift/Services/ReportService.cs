using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using LearnLift.Data;
using LearnLift.Models;

namespace LearnLift.Services
{
    // Unit IV & Practicals: Report generation, StreamWriter CSV export, and File Read/Write import
    public class ReportService : IReportService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public ReportService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public ClassReportViewModel BuildClassReport(string? className)
        {
            // Unit V: Query SQL Server View vw_StudentPerformance using EF Core FromSqlRaw
            var allRows = _context.StudentPerformanceView
                .FromSqlRaw("SELECT * FROM dbo.vw_StudentPerformance")
                .OrderBy(r => r.RollNo)
                .ToList();

            var classes = new List<string>();
            var filteredRows = new List<StudentPerformanceViewRow>();

            foreach (var row in allRows)
            {
                if (!classes.Contains(row.ClassName))
                {
                    classes.Add(row.ClassName);
                }

                if (string.IsNullOrWhiteSpace(className) || row.ClassName == className)
                {
                    filteredRows.Add(row);
                }
            }

            classes.Sort();

            double sumMarks = 0;
            double sumAtt = 0;
            int reviewCount = 0;
            foreach (var r in filteredRows)
            {
                sumMarks += r.AverageMarksPercentage;
                sumAtt += r.AttendancePercentage;
                if (r.PerformanceStatus == "Needs Teacher Review")
                {
                    reviewCount++;
                }
            }

            return new ClassReportViewModel
            {
                SelectedClass = string.IsNullOrWhiteSpace(className) ? "All Classes" : className,
                AvailableClasses = classes,
                Rows = filteredRows,
                ClassAverageMarks = filteredRows.Count > 0 ? Math.Round(sumMarks / filteredRows.Count, 1) : 0,
                ClassAverageAttendance = filteredRows.Count > 0 ? Math.Round(sumAtt / filteredRows.Count, 1) : 0,
                ReviewCount = reviewCount
            };
        }

        // Practical: Export CSV using MemoryStream and StreamWriter / StringBuilder
        public byte[] GenerateClassCsv(string? className)
        {
            var report = BuildClassReport(className);
            using var memoryStream = new MemoryStream();
            using (var writer = new StreamWriter(memoryStream, new UTF8Encoding(true), leaveOpen: true))
            {
                writer.WriteLine("RollNo,FullName,ClassName,Section,AverageMarksPct,AttendancePct,MonitoringStatus");
                foreach (var row in report.Rows)
                {
                    var lineBuilder = new StringBuilder();
                    lineBuilder.Append(EscapeCsv(row.RollNo)).Append(',');
                    lineBuilder.Append(EscapeCsv(row.FullName)).Append(',');
                    lineBuilder.Append(EscapeCsv(row.ClassName)).Append(',');
                    lineBuilder.Append(EscapeCsv(row.Section)).Append(',');
                    lineBuilder.Append(row.AverageMarksPercentage.ToString("0.0", CultureInfo.InvariantCulture)).Append(',');
                    lineBuilder.Append(row.AttendancePercentage.ToString("0.0", CultureInfo.InvariantCulture)).Append(',');
                    lineBuilder.Append(EscapeCsv(row.PerformanceStatus));
                    writer.WriteLine(lineBuilder.ToString());
                }
                writer.Flush();
            }

            return memoryStream.ToArray();
        }

        // Practical: File read/write — reads uploaded CSV/TXT line by line, validates rows, writes result log
        public MarksImportViewModel ImportMarksFromStream(Stream fileStream, string fileName, string performedBy)
        {
            var result = new MarksImportViewModel { HasResult = true };
            var logLines = new List<string>
            {
                $"Marks Import Log - {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC",
                $"File: {fileName}",
                $"Uploaded By: {performedBy}",
                "------------------------------------------------------------"
            };

            var studentsByRoll = new Dictionary<string, Student>(StringComparer.OrdinalIgnoreCase);
            foreach (var s in _context.Students.ToList())
            {
                studentsByRoll[s.RollNo.Trim()] = s;
            }

            var subjectsByCode = new Dictionary<string, Subject>(StringComparer.OrdinalIgnoreCase);
            foreach (var sub in _context.Subjects.ToList())
            {
                subjectsByCode[sub.Code.Trim()] = sub;
            }

            using (var reader = new StreamReader(fileStream))
            {
                int lineNumber = 0;
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    // Skip header line if present
                    if (lineNumber == 1 && line.StartsWith("RollNo", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    result.TotalRows++;
                    string[] cols = line.Split(',');
                    if (cols.Length < 6)
                    {
                        string msg = "Rejected: Expected 6 comma-separated columns (RollNo,SubjectCode,AssessmentType,MarksObtained,MaxMarks,Date).";
                        result.RowsRejected++;
                        result.Details.Add(new ImportRowResult { LineNumber = lineNumber, RawLine = line, Accepted = false, Message = msg });
                        logLines.Add($"Line {lineNumber}: {msg} | Data: {line}");
                        continue;
                    }

                    try
                    {
                        string roll = cols[0].Trim();
                        string subCode = cols[1].Trim();
                        string type = cols[2].Trim();
                        double obtained = double.Parse(cols[3].Trim(), CultureInfo.InvariantCulture);
                        double max = double.Parse(cols[4].Trim(), CultureInfo.InvariantCulture);
                        DateTime date = DateTime.Parse(cols[5].Trim(), CultureInfo.InvariantCulture);

                        if (!studentsByRoll.TryGetValue(roll, out var student))
                        {
                            throw new InvalidOperationException($"Unknown student RollNo '{roll}'.");
                        }

                        if (!subjectsByCode.TryGetValue(subCode, out var subject))
                        {
                            throw new InvalidOperationException($"Unknown subject code '{subCode}'.");
                        }

                        if (max <= 0)
                        {
                            throw new InvalidOperationException("MaxMarks must be greater than 0.");
                        }

                        if (obtained < 0 || obtained > max)
                        {
                            throw new InvalidOperationException($"MarksObtained ({obtained}) must be between 0 and MaxMarks ({max}).");
                        }

                        if (string.IsNullOrWhiteSpace(type))
                        {
                            type = "Quiz";
                        }

                        _context.Assessments.Add(new Assessment
                        {
                            StudentId = student.Id,
                            SubjectId = subject.Id,
                            AssessmentType = type,
                            MarksObtained = obtained,
                            MaxMarks = max,
                            AssessmentDate = date,
                            Remarks = "Imported from file"
                        });

                        result.RowsImported++;
                        string okMsg = $"Imported: {student.RollNo} | {subject.Code} | {obtained}/{max}";
                        result.Details.Add(new ImportRowResult { LineNumber = lineNumber, RawLine = line, Accepted = true, Message = okMsg });
                        logLines.Add($"Line {lineNumber}: {okMsg}");
                    }
                    catch (Exception ex)
                    {
                        result.RowsRejected++;
                        string errMsg = $"Rejected: {ex.Message}";
                        result.Details.Add(new ImportRowResult { LineNumber = lineNumber, RawLine = line, Accepted = false, Message = errMsg });
                        logLines.Add($"Line {lineNumber}: {errMsg} | Data: {line}");
                    }
                }
            }

            if (result.RowsImported > 0)
            {
                _context.SaveChanges();
            }

            logLines.Add("------------------------------------------------------------");
            logLines.Add($"Summary: Total={result.TotalRows}, Imported={result.RowsImported}, Rejected={result.RowsRejected}");

            result.LogFilePath = WriteImportLog(logLines);
            return result;
        }

        private string WriteImportLog(List<string> lines)
        {
            string configuredDir = _configuration["Logging:RequestLogDirectory"] ?? "logs";
            string fileName = $"import-{DateTime.UtcNow:yyyyMMdd-HHmmss}.txt";

            try
            {
                Directory.CreateDirectory(configuredDir);
                string fullPath = Path.Combine(configuredDir, fileName);
                using (var writer = new StreamWriter(fullPath, false, Encoding.UTF8))
                {
                    foreach (string line in lines)
                    {
                        writer.WriteLine(line);
                    }
                }
                return fullPath;
            }
            catch
            {
                // Fallback safely to OS temp directory if host folder is read-only
                string fallbackPath = Path.Combine(Path.GetTempPath(), fileName);
                File.WriteAllLines(fallbackPath, lines);
                return fallbackPath;
            }
        }

        private static string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }
    }
}
