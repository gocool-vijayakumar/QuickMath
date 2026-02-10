namespace QuickMath
{
    public class Statistics
    {
        public double CalculateMean(double[] numbers)
        {
            if (numbers.Length == 0)
                throw new ArgumentException("Cannot calculate mean of empty array!");

            return numbers.Average();
        }

        public double CalculateMedian(double[] numbers)
        {
            if (numbers.Length == 0)
                throw new ArgumentException("Cannot calculate median of empty array!");

            double[] sortedNumbers = numbers.OrderBy(n => n).ToArray();
            int middle = sortedNumbers.Length / 2;

            if (sortedNumbers.Length % 2 == 0)
            {
                return (sortedNumbers[middle - 1] + sortedNumbers[middle]) / 2.0;
            }
            else
            {
                return sortedNumbers[middle];
            }
        }

        public double CalculateStandardDeviation(double[] numbers)
        {
            if (numbers.Length == 0)
                throw new ArgumentException("Cannot calculate standard deviation of empty array!");

            double mean = CalculateMean(numbers);
            double sumOfSquares = numbers.Sum(n => Math.Pow(n - mean, 2));
            return Math.Sqrt(sumOfSquares / numbers.Length);
        }

        public void DisplayStatistics(double[] numbers)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=== Statistical Analysis ===");
            Console.ResetColor();

            Console.WriteLine($"Count: {numbers.Length}");
            Console.WriteLine($"Mean: {CalculateMean(numbers):F2}");
            Console.WriteLine($"Median: {CalculateMedian(numbers):F2}");
            Console.WriteLine($"Std Dev: {CalculateStandardDeviation(numbers):F2}");
            Console.WriteLine($"Min: {numbers.Min()}");
            Console.WriteLine($"Max: {numbers.Max()}");
            Console.WriteLine($"Range: {numbers.Max() - numbers.Min()}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===========================\n");
            Console.ResetColor();
        }
    }
}