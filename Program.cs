//Task1---------------------------------------
/*delegate bool NumberFilter(int number);
class Program
{
    static List<int> ApplyFilter(int[] numbers, NumberFilter filter)
    {
        List<int> result = new List<int>();
        foreach (int number in numbers)
        {
            if (filter(number))
            {
                result.Add(number);
            }
        }
        return result;
    }
    static bool Cut(int eded) => eded % 2 == 0;
    static bool Tek(int eded) => eded % 2 == 1;    
    static bool Musbet(int eded) => eded > 0;      
    static bool Menfi(int eded) => eded < 0;           

    static void Main()
    {
        int[] numbers = { -3, -2, -1, 0, 1, 2, 3, 4, 5 };

        var cut = ApplyFilter(numbers, Cut);
        var tek = ApplyFilter(numbers, Tek);
        var musbet = ApplyFilter(numbers, Musbet);
        var menfi = ApplyFilter(numbers, Menfi);

        Console.WriteLine("cut: " + string.Join(", ", cut)); 
    }
}
*/
//Task2---------------------------------------
/*delegate int Compare(int a, int b);
class Program
{
    static void CustomSort(int[] arr, Compare cmp)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = i + 1; j < arr.Length; j++)
            {
                if (cmp(arr[i], arr[j]) > 0)
                {
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }
        }
    }
    static void Main()
    {
        int[] numbers = { 5, 2, 9, 1, 3, -1, -3, -5, -9 };
        CustomSort(numbers, (a, b) => a - b);
        foreach (int n in numbers)
            Console.Write(n + " ");
        Console.WriteLine();
        CustomSort(numbers, (a, b) => b - a);
        foreach (int n in numbers)
            Console.Write(n + " ");
        Console.WriteLine();
        CustomSort(numbers, (a, b) =>
        {
            if (a % 2 != 0 && b % 2 == 0) return -1;
            if (a % 2 == 0 && b % 2 != 0) return 1;
            return a - b;
        });
        Console.WriteLine("Siralanmis massiv (tek ededler):");
        foreach (int n in numbers)
            Console.Write(n + " ");
    }
}*/
//Task3---------------------------------------
/*class Program
    {
        delegate void Logger(string text);

        static void Main(string[] args)
        {
            Logger consoleLogger = ConsoleLogger;
            Logger timeLogger = TimeLogger;
            Logger upperLogger = UpperCaseLogger;
            Logger fileLogger = FileLogger;
            LogMessage("Salam, dünya!", consoleLogger);
            LogMessage("Salam, dünya!", timeLogger);
            LogMessage("Salam, dünya!", upperLogger);
            LogMessage("Salam, dünya!", fileLogger);
        }
        static void LogMessage(string text, Logger logger)
        {
            logger(text);
        }
        static void ConsoleLogger(string text)
        {
            Console.WriteLine(text);
        }
        static void TimeLogger(string text)
        {
            Console.WriteLine($"[{DateTime.Now}] {text}");
        }
        static void UpperCaseLogger(string text)
        {
            Console.WriteLine(text.ToUpper());
        }
        static void FileLogger(string text)
        {
            Console.WriteLine($"Fayla yazıldı: {text}");
    }
}*/
