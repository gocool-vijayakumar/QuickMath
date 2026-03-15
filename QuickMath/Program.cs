namespace QuickMath
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();
            HistoryManager history = new HistoryManager();
            Statistics stats = new Statistics();
            ExpressionParser parser = new ExpressionParser();

            ShowBanner();

            while (true)
            {
                ShowMenu();
                Console.Write("> ");
                string command = Console.ReadLine()?.ToLower();

                switch (command)
                {
                    case "1":
                    case "basic":
                        DoBasicCalculation(calc, history);
                        break;
                    case "2":
                    case "scientific":
                        DoScientificCalculation(calc, history);
                        break;
                    case "3":
                    case "expression":
                        DoExpressionCalculation(parser, history);
                        break;
                    case "4":
                    case "stats":
                        DoStatistics(stats);
                        break;
                    case "5":
                    case "history":
                        history.ShowHistory();
                        break;
                    case "6":
                    case "clear":
                        history.ClearHistory();
                        break;
                    case "7":
                    case "exit":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Thanks for using QuickMath! Goodbye!");
                        Console.ResetColor();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid command!\n");
                        Console.ResetColor();
                        break;
                }
            }
        }

        static void ShowBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║     Welcome to QuickMath CLI!     ║");
            Console.WriteLine("║   Advanced Calculator & Stats     ║");
            Console.WriteLine("╚════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        static void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("┌─ MENU ─────────────────────────────┐");
            Console.ResetColor();
            Console.WriteLine("│ 1. Basic Calculator                │");
            Console.WriteLine("│ 2. Scientific Calculator           │");
            Console.WriteLine("│ 3. Expression Parser (5+3*2)       │");
            Console.WriteLine("│ 4. Statistics Mode                 │");
            Console.WriteLine("│ 5. View History                    │");
            Console.WriteLine("│ 6. Clear History                   │");
            Console.WriteLine("│ 7. Exit                            │");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("└────────────────────────────────────┘");
            Console.ResetColor();
        }

        static void DoBasicCalculation(Calculator calc, HistoryManager history)
        {
            try
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter first number: ");
                Console.ResetColor();
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter operation (+, -, *, /, ^, %): ");
                Console.ResetColor();
                string operation = Console.ReadLine();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter second number: ");
                Console.ResetColor();
                double num2 = Convert.ToDouble(Console.ReadLine());

                string result = calc.Calculate(operation, num1, num2);

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"\n✓ Result: {result}\n");
                Console.ResetColor();

                history.AddToHistory(result);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}\n");
                Console.ResetColor();
            }
        }

        static void DoScientificCalculation(Calculator calc, HistoryManager history)
        {
            try
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                // Updated to include logarithm operations
                Console.WriteLine("Scientific Operations: sqrt, sin, cos, tan, log10, ln");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter operation: ");
                Console.ResetColor();
                string operation = Console.ReadLine()?.ToLower();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter number: ");
                Console.ResetColor();
                double num = Convert.ToDouble(Console.ReadLine());

                string result = calc.CalculateSingle(operation, num);

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"\n✓ Result: {result}\n");
                Console.ResetColor();

                history.AddToHistory(result);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}\n");
                Console.ResetColor();
            }
        }

        static void DoExpressionCalculation(ExpressionParser parser, HistoryManager history)
        {
            try
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Enter expression (e.g., 5 + 3 * 2, (10 + 5) / 3)");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Expression: ");
                Console.ResetColor();
                string expression = Console.ReadLine();

                double result = parser.Evaluate(expression);
                string resultStr = $"{expression} = {result}";

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"\n✓ Result: {resultStr}\n");
                Console.ResetColor();

                history.AddToHistory(resultStr);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}\n");
                Console.ResetColor();
            }
        }

        static void DoStatistics(Statistics stats)
        {
            try
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter numbers separated by commas: ");
                Console.ResetColor();

                string input = Console.ReadLine();
                string[] parts = input.Split(',');

                List<double> numbers = new List<double>();
                foreach (string part in parts)
                {
                    numbers.Add(Convert.ToDouble(part.Trim()));
                }

                stats.DisplayStatistics(numbers.ToArray());
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}\n");
                Console.ResetColor();
            }
        }
    }
}