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
            ApplicationConfiguration.Initialize();
            Application.Run(new BitwiseCalculator());
        }
    }
}