namespace BitwiseCalculator;

public static class BitwiseDouble
{
    private const ulong ExponentMask = 0x7FF0000000000000;
    private const ulong MantissaMask = 0x000FFFFFFFFFFFFF;

    public static double Add(double a, double b)
    {
        throw new NotImplementedException();
    }

    public static double Subtract(double a, double b) => Add(a, Negate(b));

    public static double Multiply(double a, double b)
    {
        long ea, eb;
        ulong sa, sb, ma, mb;
        Unpack(a, out sa, out ea, out ma);
        Unpack(b, out sb, out eb, out mb);

        throw new NotFiniteNumberException();
    }

    public static double Divide(double a, double b)
    {
        throw new NotImplementedException();
    }

    public static double Negate(double x)
    {
        ulong sign, mantissa; long exponent;
        Unpack(x, out sign, out exponent, out mantissa);
        sign ^= 1;
        double ans = Pack(sign, exponent, mantissa);

        return ans;
    }

    private static void Unpack(double x, out ulong sign, out long exponent, out ulong mantissa)
    {
        ulong bits = BitConverter.DoubleToUInt64Bits(x);

        sign = bits >> 63;
        exponent = (long)((bits >> 52) & 0x7FF);
        mantissa = bits & MantissaMask;

        if (exponent != 0) mantissa |= 1UL << 52;
        else exponent = 1;
    }

    private static double Pack(ulong sign, long exponent, ulong mantissa)
    {
        if ((mantissa & (1UL << 52)) == 0) exponent = 0;

        ulong bits = (sign << 63)
                   | ((ulong)exponent << 52)
                   | (mantissa & MantissaMask);

        return BitConverter.UInt64BitsToDouble(bits);
    }

    // Moves the mantissa so its leading 1 sits at bit 55.
    // Bits 54–3 are the 52 normal mantissa bits; bits 2–0 are the 3 extra
    // bits for rounding (guard, round, sticky).
    // Every shift is balanced by an exponent change, so the VALUE never changes;
    // only the way it's written changes.
    private static void Normalize(ref long exponent, ref ulong mantissa)
    {
        // Zero has no leading 1, so there's nothing to move.
        // Without this check, the second loop below would run forever.
        if (mantissa == 0) return;

        // CASE 1: too big. The leading 1 is above bit 55.
        // (Happens after Multiply, or after Add when the sum carries over.)
        // Shifting right halves the mantissa, and exponent + 1 doubles it back.
        while (mantissa >= (1UL << 56))
        {
            // Bit 0 is about to fall off the right edge. Save it first.
            ulong lostBit = mantissa & 1;

            mantissa >>= 1;

            // Sticky bit: if a 1 fell off, put a 1 back into bit 0.
            // We don't need to know exactly WHAT fell off,
            // only that SOMETHING non-zero did. Round needs that for ties.
            mantissa |= lostBit;

            exponent = BitwiseInt.Add(exponent, 1);
        }

        // CASE 2: too small. The leading 1 is below bit 55.
        // (Happens after subtracting two close numbers, or after Divide.)
        // Shifting left doubles the mantissa, and exponent − 1 halves it back.
        // Nothing falls off when shifting left, so no sticky bit is needed here.
        while ((mantissa & (1UL << 55)) == 0)
        {
            mantissa <<= 1;
            exponent = BitwiseInt.Subtract(exponent, 1);
        }
    }

    private static void Round(ref long exponent, ref ulong mantissa)
    {
        ulong lastThreeBits = mantissa & 0b111;
        mantissa >>= 3;

        bool roundUp = lastThreeBits > 0b100
            || (lastThreeBits == 0b100 && (mantissa & 1) == 1);

        if (roundUp)
        {
            mantissa = (ulong)BitwiseInt.Add((long)mantissa, 1);

            if ((mantissa & (1UL << 53)) != 0)
            {
                mantissa >>= 1;
                exponent = BitwiseInt.Add(exponent, 1);
            }
        }
    }

    private static bool IsNaN(double x)
    {
        ulong bits = BitConverter.DoubleToUInt64Bits(x);
        return (bits & ExponentMask) == ExponentMask && (bits & MantissaMask) != 0;
    }

    private static bool IsInfinity(double x)
    {
        ulong bits = BitConverter.DoubleToUInt64Bits(x);
        return (bits & ExponentMask) == ExponentMask && (bits & MantissaMask) == 0;
    }

    private static bool IsZero(double x)
    {
        ulong bits = BitConverter.DoubleToUInt64Bits(x);
        return (bits & (ExponentMask | MantissaMask)) == 0;
    }
}
