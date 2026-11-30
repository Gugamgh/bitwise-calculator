namespace BitwiseCalculator;

public static class BitwiseDouble
{
    public static double Add(double a, double b)
    {
        throw new NotImplementedException();
    }

    public static double Subtract(double a, double b)
    {
        throw new NotImplementedException();
    }

    public static double Multiply(double a, double b)
    {
        throw new NotImplementedException();
    }

    public static double Divide(double a, double b)
    {
        throw new NotImplementedException();
    }

    public static double Negate(double x)
    {
        throw new NotImplementedException();
    }

    private static void Unpack(double x, out ulong sign, out long exponent, out ulong mantissa)
    {
        throw new NotImplementedException();
    }

    private static double Pack(ulong sign, long exponent, ulong mantissa)
    {
        throw new NotImplementedException();
    }

    private static void Normalize(ref long exponent, ref ulong mantissa)
    {
        throw new NotImplementedException();
    }

    private static void Round(ref long exponent, ref ulong mantissa)
    {
        throw new NotImplementedException();
    }

    private static bool IsNaN(double x)
    {
        throw new NotImplementedException();
    }

    private static bool IsInfinity(double x)
    {
        throw new NotImplementedException();
    }

    private static bool IsZero(double x)
    {
        throw new NotImplementedException();
    }
}
