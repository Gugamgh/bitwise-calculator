namespace BitwiseCalculator
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            System.Diagnostics.Debug.WriteLine($"6 * -5 = {BitwiseInt.Multiply(6, -5)} (expected -30)");
            System.Diagnostics.Debug.WriteLine($"-13 % 3 = {BitwiseInt.Remainder(-13, 3)} (expected -1)");
            System.Diagnostics.Debug.WriteLine($"27 / 3 = {BitwiseInt.Divide(27, 3)} (expected 9)");
            System.Diagnostics.Debug.WriteLine($"1.1 * 2.7 = {BitwiseDouble.Multiply(1.1, 2.7)} (expected {1.1 * 2.7})");
            System.Diagnostics.Debug.WriteLine($"3.3 / 1.1 = {BitwiseDouble.Divide(3.3, 1.1)} (expected {3.3 / 1.1})");
            System.Diagnostics.Debug.WriteLine($"0.1 + 0.2 = {BitwiseDouble.Add(0.1, 0.2)} (expected {0.1 + 0.2})");
            System.Diagnostics.Debug.WriteLine($"0.735 - 0.0003 = {BitwiseDouble.Subtract(0.735, 0.0003)} (expected {0.735 - 0.0003})");
            System.Diagnostics.Debug.WriteLine($"0.5 + -0.5 = {BitwiseDouble.Add(0.5, -0.5)} (expected {0.5 + -0.5})");
            System.Diagnostics.Debug.WriteLine(new string('-', 50));
            System.Diagnostics.Debug.WriteLine($" 3+5 / 2  = {ExpressionEvaluator.Evaluate(" 3+5 / 2 ")} (expected {3 + 5.0 / 2})");
            System.Diagnostics.Debug.WriteLine($"2 + 3 * 4 = {ExpressionEvaluator.Evaluate("2 + 3 * 4")} (expected {2 + 3 * 4})");
            System.Diagnostics.Debug.WriteLine($"8 - 2 - 1 = {ExpressionEvaluator.Evaluate("8 - 2 - 1")} (expected {8 - 2 - 1})");
            System.Diagnostics.Debug.WriteLine($"2 * (3 + 4) = {ExpressionEvaluator.Evaluate("2 * (3 + 4)")} (expected {2 * (3 + 4)})");
            System.Diagnostics.Debug.WriteLine($"(2 + 3) * (4 - 1) = {ExpressionEvaluator.Evaluate("(2 + 3) * (4 - 1)")} (expected {(2 + 3) * (4 - 1)})");
            System.Diagnostics.Debug.WriteLine($"((1 + 2)) = {ExpressionEvaluator.Evaluate("((1 + 2))")} (expected {((1 + 2))})");
            System.Diagnostics.Debug.WriteLine($"10 / (4 - 2) * 3 = {ExpressionEvaluator.Evaluate("10 / (4 - 2) * 3")} (expected {10.0 / (4 - 2) * 3})");
            System.Diagnostics.Debug.WriteLine($"1.5 * 4 = {ExpressionEvaluator.Evaluate("1.5 * 4")} (expected {1.5 * 4})");
            System.Diagnostics.Debug.WriteLine($"0.1 + 0.2 = {ExpressionEvaluator.Evaluate("0.1 + 0.2")} (expected {0.1 + 0.2})");
            System.Diagnostics.Debug.WriteLine($"7 / 2 = {ExpressionEvaluator.Evaluate("7 / 2")} (expected {7.0 / 2})");
            System.Diagnostics.Debug.WriteLine($"5 / 0 = {ExpressionEvaluator.Evaluate("5 / 0")} (expected {5.0 / 0})");
            System.Diagnostics.Debug.WriteLine(new string('-', 50));

            // These can throw, so they go through TryEvaluate instead of crashing the app on startup.
            TryEvaluate(".5 * 4", $"{.5 * 4}");
            TryEvaluate("-3 + 5", $"{-3 + 5}");
            TryEvaluate("2 + 3)", "error");
            TryEvaluate("(2 + 3", "error");
            TryEvaluate("2 3", "error");
            TryEvaluate("2 +", "error");
            TryEvaluate("", "error");

            static void TryEvaluate(string expression, string expected)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"{expression} = {ExpressionEvaluator.Evaluate(expression)} (expected {expected})");
                }
                catch (Exception e)
                {
                    System.Diagnostics.Debug.WriteLine($"{expression} = {e.GetType().Name}: {e.Message} (expected {expected})");
                }
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new BitwiseCalculator());
        }
    }
}