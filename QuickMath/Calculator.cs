namespace QuickMath
{
    public class Calculator
    {
        // Basic Operations
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;
        public double Divide(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Cannot divide by zero!");
            return a / b;
        }

        // Scientific Operations
        public double Power(double baseNum, double exponent)
        {
            return Math.Pow(baseNum, exponent);
        }

        public double SquareRoot(double num)
        {
            if (num < 0)
                throw new ArgumentException("Cannot calculate square root of negative number!");
            return Math.Sqrt(num);
        }

        public double Modulus(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Cannot calculate modulus with zero!");
            return a % b;
        }

        public double Sine(double angle)
        {
            return Math.Sin(angle * Math.PI / 180); // Convert to radians
        }

        public double Cosine(double angle)
        {
            return Math.Cos(angle * Math.PI / 180);
        }

        public double Tangent(double angle)
        {
            return Math.Tan(angle * Math.PI / 180);
        }

        /// <summary>
        /// Calculates the base-10 logarithm of a number.
        /// </summary>
        /// <param name="num">The number to calculate log10 for (must be positive).</param>
        /// <returns>The base-10 logarithm of the number.</returns>
        public double Log10(double num)
        {
            if (num <= 0)
                throw new ArgumentException("Cannot calculate logarithm of zero or a negative number!");
            return Math.Log10(num);
        }

        /// <summary>
        /// Calculates the natural logarithm (base e) of a number.
        /// </summary>
        /// <param name="num">The number to calculate ln for (must be positive).</param>
        /// <returns>The natural logarithm of the number.</returns>
        public double NaturalLog(double num)
        {
            if (num <= 0)
                throw new ArgumentException("Cannot calculate logarithm of zero or a negative number!");
            return Math.Log(num);
        }

        public string Calculate(string operation, double num1, double num2)
        {
            double result = 0;
            switch (operation.ToLower())
            {
                case "add":
                case "+":
                    result = Add(num1, num2);
                    break;
                case "subtract":
                case "-":
                    result = Subtract(num1, num2);
                    break;
                case "multiply":
                case "*":
                    result = Multiply(num1, num2);
                    break;
                case "divide":
                case "/":
                    result = Divide(num1, num2);
                    break;
                case "power":
                case "^":
                    result = Power(num1, num2);
                    break;
                case "mod":
                case "%":
                    result = Modulus(num1, num2);
                    break;
                default:
                    return "Invalid operation!";
            }
            return $"{num1} {operation} {num2} = {result}";
        }

        public string CalculateSingle(string operation, double num)
        {
            double result = 0;
            switch (operation.ToLower())
            {
                case "sqrt":
                    result = SquareRoot(num);
                    return $"√{num} = {result}";
                case "sin":
                    result = Sine(num);
                    return $"sin({num}°) = {result:F4}";
                case "cos":
                    result = Cosine(num);
                    return $"cos({num}°) = {result:F4}";
                case "tan":
                    result = Tangent(num);
                    return $"tan({num}°) = {result:F4}";
                case "log10":
                case "log":
                    result = Log10(num);
                    return $"log₁₀({num}) = {result:F4}";
                case "ln":
                    result = NaturalLog(num);
                    return $"ln({num}) = {result:F4}";
                default:
                    return "Invalid operation!";
            }
        }
    }
}