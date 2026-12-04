namespace BitwiseCalculator;

public static class BitwiseInt
{
    /*
     * 1. XOR adds the bits without carrying; AND finds where a carry happens.
     * 2. The carries are shifted left one place and added in on the next pass.
     * 3. Repeats until there are no carries left.
     */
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

    // Two's complement: flips every bit (~x) and adds 1.
    public static long Negate(long x) => Add(~x, 1);

    // a − b is the same as a + (−b), so it negates b and adds.
    public static long Subtract(long a, long b) => Add(a, Negate(b));

    /*
     * 1. Remembers the result's sign and makes both numbers positive.
     * 2. For every 1 bit in b, adds a copy of a shifted to that bit's position.
     * 3. Each pass doubles a and moves b to its next bit, until b is 0.
     * 4. Puts the sign back on the result.
     */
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

    /*
     * 1. The result is negative when exactly one of a and b is negative.
     * 2. ExecDivision does the long division; the quotient gets that sign.
     */
    public static long Divide(long a, long b)
    {
        bool isNegative = (a < 0) ^ (b < 0);
        ExecDivision(a, b, out long res, out _);
        return isNegative ? Negate(res) : res;
    }

    /*
     * 1. The remainder takes the sign of a (same as C#'s %).
     * 2. ExecDivision does the long division; the remainder gets that sign.
     */
    public static long Remainder(long a, long b)
    {
        bool is_aNegative = a < 0;
        ExecDivision(a, b, out _, out long r);
        return is_aNegative ? Negate(r) : r;
    }

    /*
     * 1. Throws on division by zero and makes both numbers positive.
     * 2. Walks the bits of a from high to low, bringing each one down into r.
     * 3. If b fits into r, subtracts it and sets the same bit in res.
     * 4. At the end, res is the quotient and r is the remainder.
     */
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
