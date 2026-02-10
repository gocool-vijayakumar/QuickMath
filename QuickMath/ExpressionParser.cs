namespace QuickMath
{
    public class ExpressionParser
    {
        private Dictionary<string, int> precedence = new Dictionary<string, int>
        {
            { "+", 1 },
            { "-", 1 },
            { "*", 2 },
            { "/", 2 },
            { "^", 3 }
        };

        public double Evaluate(string expression)
        {
            // Remove spaces
            expression = expression.Replace(" ", "");

            // Convert to postfix notation (Reverse Polish Notation)
            List<string> postfix = ConvertToPostfix(expression);

            // Evaluate postfix expression
            return EvaluatePostfix(postfix);
        }

        private List<string> ConvertToPostfix(string expression)
        {
            List<string> output = new List<string>();
            Stack<string> operators = new Stack<string>();
            string number = "";

            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];

                if (char.IsDigit(c) || c == '.')
                {
                    number += c;
                }
                else if (c == '(')
                {
                    if (!string.IsNullOrEmpty(number))
                    {
                        output.Add(number);
                        number = "";
                    }
                    operators.Push(c.ToString());
                }
                else if (c == ')')
                {
                    if (!string.IsNullOrEmpty(number))
                    {
                        output.Add(number);
                        number = "";
                    }

                    while (operators.Count > 0 && operators.Peek() != "(")
                    {
                        output.Add(operators.Pop());
                    }

                    if (operators.Count > 0)
                        operators.Pop(); // Remove '('
                }
                else if ("+-*/^".Contains(c))
                {
                    if (!string.IsNullOrEmpty(number))
                    {
                        output.Add(number);
                        number = "";
                    }

                    string op = c.ToString();

                    while (operators.Count > 0 &&
                           operators.Peek() != "(" &&
                           precedence.ContainsKey(operators.Peek()) &&
                           precedence[operators.Peek()] >= precedence[op])
                    {
                        output.Add(operators.Pop());
                    }

                    operators.Push(op);
                }
            }

            if (!string.IsNullOrEmpty(number))
            {
                output.Add(number);
            }

            while (operators.Count > 0)
            {
                output.Add(operators.Pop());
            }

            return output;
        }

        private double EvaluatePostfix(List<string> postfix)
        {
            Stack<double> stack = new Stack<double>();

            foreach (string token in postfix)
            {
                if (double.TryParse(token, out double number))
                {
                    stack.Push(number);
                }
                else
                {
                    double b = stack.Pop();
                    double a = stack.Pop();

                    double result = token switch
                    {
                        "+" => a + b,
                        "-" => a - b,
                        "*" => a * b,
                        "/" => a / b,
                        "^" => Math.Pow(a, b),
                        _ => throw new ArgumentException($"Invalid operator: {token}")
                    };

                    stack.Push(result);
                }
            }

            return stack.Pop();
        }
    }
}