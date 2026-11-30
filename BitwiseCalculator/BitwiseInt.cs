namespace BitwiseCalculator;

public static class BitwiseInt
{
    public static long Add(long a, long b)
    {
        while (b != 0)
        {
            long carry = a & b;
            a ^= b;
            b = carry << 1;
        }

        return a;
    }

    public static long Negate(long x) => Add(~x, 1);

    public static long Subtract(long a, long b) => Add(a, Negate(b));

    public static long Multiply(long a, long b)
    {
        long res = 0;
        bool isNegative = (a < 0) ^ (b < 0);

        if (a < 0) a = Negate(a);
        if (b < 0) b = Negate(b);

        while (b != 0)
        {
            if ((b & 1) == 1) res = Add(res, a);

            a <<= 1;
            b >>= 1;
        }

        return isNegative ? Negate(res) : res;
    }

    public static long Divide(long a, long b)
    {
        bool isNegative = (a < 0) ^ (b < 0);
        ExecDivision(a, b, out long res, out _);
        return isNegative ? Negate(res) : res;
    }

    public static long Remainder(long a, long b)
    {
        bool is_aNegative = a < 0;
        ExecDivision(a, b, out _, out long r);
        return is_aNegative ? Negate(r) : r;
    }

    private static void ExecDivision(long a, long b, out long res, out long r)
    {
        if (b == 0) throw new DivideByZeroException();
        if (a < 0) a = Negate(a);
        if (b < 0) b = Negate(b);
        res = 0; r = 0;

        for (long mask = 1L << 62; mask != 0; mask >>= 1)
        {
            r <<= 1;
            if ((a & mask) != 0) r |= 1;

            if (r >= b)
            {
                r = Subtract(r, b);
                res |= mask;
            }
        }
    }
}
