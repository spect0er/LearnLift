using System.Text;

namespace ConsoleDemos
{
    // Unit II: User-defined Exception class
    public class InvalidMarksException : Exception
    {
        public InvalidMarksException(string message) : base(message) { }
    }

    // Unit II: Class named after favourite subject with attributes and methods
    public class ModernWebProgramming
    {
        public string CourseCode { get; set; }
        public string Topic { get; set; }
        public int CreditHours { get; set; }
        public List<string> Modules { get; set; }

        public ModernWebProgramming(string courseCode, string topic, int creditHours)
        {
            CourseCode = courseCode;
            Topic = topic;
            CreditHours = creditHours;
            Modules = new List<string> { "ASP.NET Core MVC", "Entity Framework Core", "SQL Server", "Web API" };
        }

        public void DisplayOverview()
        {
            Console.WriteLine($"Course: {CourseCode} - {Topic} ({CreditHours} Credits)");
            Console.WriteLine("Core Modules: " + string.Join(", ", Modules));
        }

        public double CalculateProjectScore(double internalMarks, double vivaMarks)
        {
            return internalMarks + vivaMarks;
        }
    }

    // Unit II: Student class for total marks, percentage, and division
    public class StudentMarksRecord
    {
        public string Name { get; set; }
        public int[] SubjectMarks { get; set; }

        public StudentMarksRecord(string name, int[] marks)
        {
            Name = name;
            SubjectMarks = marks;
        }

        public int GetTotal()
        {
            int sum = 0;
            for (int i = 0; i < SubjectMarks.Length; i++)
            {
                sum += SubjectMarks[i];
            }
            return sum;
        }

        public double GetPercentage()
        {
            return GetTotal() / (double)SubjectMarks.Length;
        }

        public string GetDivision()
        {
            double pct = GetPercentage();
            if (pct >= 60) return "First Division";
            if (pct >= 45) return "Second Division";
            if (pct >= 33) return "Third Division";
            return "Needs Improvement";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== INT402 C# Console Practicals Menu ===");
                Console.WriteLine(" 1. Arithmetic Operations");
                Console.WriteLine(" 2. Swap Two Variables");
                Console.WriteLine(" 3. Odd / Even Check");
                Console.WriteLine(" 4. Largest of Numbers (Conditional ?: Operator)");
                Console.WriteLine(" 5. Leap Year Check");
                Console.WriteLine(" 6. Total Marks, Percentage & Division (1 and 2 Students)");
                Console.WriteLine(" 7. String Concatenation & String Methods");
                Console.WriteLine(" 8. User-Defined Exception with try/catch/finally");
                Console.WriteLine(" 9. Simple Calculator");
                Console.WriteLine("10. Personalized Greeting (Name and Age)");
                Console.WriteLine("11. Bubble Sort & Quick Sort on Integer Array");
                Console.WriteLine("12. Favourite Subject Class (Attributes & Methods)");
                Console.WriteLine("13. Read Text File, Transform, Write to Another File");
                Console.WriteLine(" 0. Exit");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": DemoArithmetic(); break;
                    case "2": DemoSwap(); break;
                    case "3": DemoOddEven(); break;
                    case "4": DemoLargestTernary(); break;
                    case "5": DemoLeapYear(); break;
                    case "6": DemoStudentMarks(); break;
                    case "7": DemoStrings(); break;
                    case "8": DemoUserDefinedException(); break;
                    case "9": DemoCalculator(); break;
                    case "10": DemoGreeting(); break;
                    case "11": DemoSorting(); break;
                    case "12": DemoFavouriteSubjectClass(); break;
                    case "13": DemoFileReadWrite(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Invalid option. Please try again."); break;
                }
            }
        }

        // 1. Arithmetic operations (Unit I & II)
        static void DemoArithmetic()
        {
            Console.Write("Enter first number: ");
            double a = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Enter second number: ");
            double b = double.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine($"Sum: {a + b}");
            Console.WriteLine($"Difference: {a - b}");
            Console.WriteLine($"Product: {a * b}");
            Console.WriteLine(b != 0 ? $"Quotient: {a / b:0.00}" : "Quotient: Cannot divide by zero");
        }

        // 2. Swap two variables
        static void DemoSwap()
        {
            Console.Write("Enter value for A: ");
            int a = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Enter value for B: ");
            int b = int.Parse(Console.ReadLine() ?? "0");

            int temp = a;
            a = b;
            b = temp;
            Console.WriteLine($"After swap -> A = {a}, B = {b}");
        }

        // 3. Odd or Even
        static void DemoOddEven()
        {
            Console.Write("Enter an integer: ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine(n % 2 == 0 ? $"{n} is Even." : $"{n} is Odd.");
        }

        // 4. Largest of three numbers using conditional (ternary) operator
        static void DemoLargestTernary()
        {
            Console.Write("Enter 3 numbers separated by spaces: ");
            string[] parts = (Console.ReadLine() ?? "0 0 0").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int a = int.Parse(parts[0]);
            int b = parts.Length > 1 ? int.Parse(parts[1]) : 0;
            int c = parts.Length > 2 ? int.Parse(parts[2]) : 0;

            int largest = (a > b) ? ((a > c) ? a : c) : ((b > c) ? b : c);
            Console.WriteLine($"Largest number is: {largest}");
        }

        // 5. Leap year
        static void DemoLeapYear()
        {
            Console.Write("Enter year: ");
            int year = int.Parse(Console.ReadLine() ?? "2026");
            bool isLeap = (year % 400 == 0) || (year % 4 == 0 && year % 100 != 0);
            Console.WriteLine(isLeap ? $"{year} is a Leap Year." : $"{year} is NOT a Leap Year.");
        }

        // 6. Total marks, percentage, division of one student and two students
        static void DemoStudentMarks()
        {
            var s1 = new StudentMarksRecord("Aarav Sample", new[] { 72, 68, 81, 75, 64 });
            var s2 = new StudentMarksRecord("Diya Example", new[] { 48, 52, 44, 50, 46 });

            StudentMarksRecord[] pair = { s1, s2 };
            foreach (var st in pair)
            {
                Console.WriteLine($"{st.Name}: Total={st.GetTotal()}/500, Percentage={st.GetPercentage():0.0}%, Division={st.GetDivision()}");
            }
        }

        // 7. String concatenation and string methods
        static void DemoStrings()
        {
            string first = "Modern";
            string second = "Web Programming";
            string full = string.Concat(first, " ", second);
            Console.WriteLine($"Concatenated: {full}");
            Console.WriteLine($"Upper: {full.ToUpper()}");
            Console.WriteLine($"Length: {full.Length}");
            Console.WriteLine($"Contains 'Web': {full.Contains("Web")}");
        }

        // 8. User-defined exception with try/catch/finally
        static void DemoUserDefinedException()
        {
            Console.Write("Enter marks (0-100): ");
            try
            {
                int marks = int.Parse(Console.ReadLine() ?? "-1");
                if (marks < 0 || marks > 100)
                {
                    throw new InvalidMarksException($"Marks {marks} are out of the valid 0-100 range.");
                }
                Console.WriteLine($"Valid marks entered: {marks}");
            }
            catch (InvalidMarksException ex)
            {
                Console.WriteLine($"Custom Exception Caught: {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a valid integer.");
            }
            finally
            {
                Console.WriteLine("Exception handling block completed.");
            }
        }

        // 9. Simple calculator
        static void DemoCalculator()
        {
            Console.Write("Enter expression (e.g. 12 + 4): ");
            string[] tokens = (Console.ReadLine() ?? "0 + 0").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length < 3)
            {
                Console.WriteLine("Please enter format: <num1> <op> <num2>");
                return;
            }
            double x = double.Parse(tokens[0]);
            string op = tokens[1];
            double y = double.Parse(tokens[2]);

            double ans = op switch
            {
                "+" => x + y,
                "-" => x - y,
                "*" => x * y,
                "/" => y != 0 ? x / y : double.NaN,
                _ => double.NaN
            };
            Console.WriteLine($"Result: {ans}");
        }

        // 10. Personalized greeting from name and age
        static void DemoGreeting()
        {
            Console.Write("Enter your name: ");
            string name = (Console.ReadLine() ?? "Student").Trim();
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine() ?? "20");

            Console.WriteLine($"Hello {name}! At age {age}, welcome to INT402 Modern Web Programming.");
        }

        // 11. Bubble sort and Quick sort on an integer array
        static void DemoSorting()
        {
            int[] arr1 = { 42, 17, 89, 5, 31, 64, 12 };
            int[] arr2 = (int[])arr1.Clone();

            Console.WriteLine("Original Array: " + string.Join(", ", arr1));

            BubbleSort(arr1);
            Console.WriteLine("Bubble Sorted:  " + string.Join(", ", arr1));

            QuickSort(arr2, 0, arr2.Length - 1);
            Console.WriteLine("Quick Sorted:   " + string.Join(", ", arr2));
        }

        static void BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int tmp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = tmp;
                    }
                }
            }
        }

        static void QuickSort(int[] arr, int low, int high)
        {
            if (low >= high) return;
            int pivot = arr[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                if (arr[j] <= pivot)
                {
                    i++;
                    int tmp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = tmp;
                }
            }
            int swapTmp = arr[i + 1];
            arr[i + 1] = arr[high];
            arr[high] = swapTmp;
            int pi = i + 1;

            QuickSort(arr, low, pi - 1);
            QuickSort(arr, pi + 1, high);
        }

        // 12. Favourite subject class demo
        static void DemoFavouriteSubjectClass()
        {
            var subject = new ModernWebProgramming("INT402", "Modern Web Programming Tools and Techniques", 4);
            subject.DisplayOverview();
            Console.WriteLine($"Sample Project Score: {subject.CalculateProjectScore(38, 46)} / 100");
        }

        // 13. File read, transform, write to another file
        static void DemoFileReadWrite()
        {
            string inputFile = Path.Combine(Path.GetTempPath(), "console_demo_input.txt");
            string outputFile = Path.Combine(Path.GetTempPath(), "console_demo_output.txt");

            File.WriteAllLines(inputFile, new[]
            {
                "bca501, aarav, 78",
                "bca502, diya, 34",
                "bca503, kabir, 85"
            });

            string[] lines = File.ReadAllLines(inputFile);
            var transformed = new List<string>();
            for (int i = 0; i < lines.Length; i++)
            {
                transformed.Add($"Line {i + 1}: {lines[i].Trim().ToUpper()}");
            }

            File.WriteAllLines(outputFile, transformed, Encoding.UTF8);

            Console.WriteLine($"Read from: {inputFile}");
            Console.WriteLine($"Wrote transformed output to: {outputFile}");
            foreach (string outLine in transformed)
            {
                Console.WriteLine("  " + outLine);
            }
        }
    }
}
