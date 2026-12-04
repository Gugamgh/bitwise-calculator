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
            ApplicationConfiguration.Initialize();
            Application.Run(new BitwiseCalculator());
        }
    }
}