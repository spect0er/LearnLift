using LearnLift.Models;

namespace LearnLift.Services
{
    // Unit IV: Interface for Report & File I/O Service registered as Scoped
    public interface IReportService
    {
        ClassReportViewModel BuildClassReport(string? className);
        byte[] GenerateClassCsv(string? className);
        MarksImportViewModel ImportMarksFromStream(Stream fileStream, string fileName, string performedBy);
    }
}
