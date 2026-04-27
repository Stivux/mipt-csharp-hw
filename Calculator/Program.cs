using System.Globalization;

namespace Calculator
{
    internal enum Operation
    {
        None = 0,
        Add,
        Subtract,
        Multiply,
        Divide,
    }

    internal class Program
    {
        static void Main()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

            Console.WriteLine("To exit, type 'q' at any time");

            while (true)
            {
                string? leftStr = ReadInput("Enter the first number: ");
                if (IsExit(leftStr)) break;

                string? rightStr = ReadInput("Enter the second number: ");
                if (IsExit(rightStr)) break;

                string? opStr = ReadInput("Enter an operation ('+', '-', '*', '/'): ");
                if (IsExit(opStr)) break;

                Operation operation = GetOperationByString(opStr ?? "");
                if (operation == Operation.None)
                {
                    WriteError($"Wrong operation: {opStr}. Valid operations are '+', '-', '*', '/'");
                    continue;
                }

                if (!double.TryParse(leftStr, out var left) || !double.TryParse(rightStr, out var right))
                {
                    WriteError("Invalid number format. Please enter numeric values.");
                    continue;
                }

                var result = ApplyOperation(left, right, operation);

                if (result.HasValue)
                {
                    Console.WriteLine($"Result: {result.Value}");
                }
            }
        }

        private static string? ReadInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        private static bool IsExit(string? input) => input?.Trim().ToLower() == "q";

        private static Operation GetOperationByString(string operation)
        {
            return operation.Trim() switch
            {
                "+" => Operation.Add,
                "-" => Operation.Subtract,
                "*" => Operation.Multiply,
                "/" => Operation.Divide,
                _ => Operation.None
            };
        }

        private static double? ApplyOperation(double left, double right, Operation operation)
        {
            return operation switch
            {
                Operation.Add => left + right,
                Operation.Subtract => left - right,
                Operation.Multiply => left * right,
                Operation.Divide => DivideWithCheck(left, right),
                _ => null
            };
        }

        private static double? DivideWithCheck(double left, double right)
        {
            if (Math.Abs(right) < double.Epsilon)
            {
                WriteError("Divide by zero!");
                return null;
            }

            return left / right;
        }

        private static void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine(message);
            Console.ResetColor();
        }
    }
}