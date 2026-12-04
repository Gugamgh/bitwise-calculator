using System.Reflection.Metadata.Ecma335;

namespace BitwiseCalculator;

public static class BitwiseDouble
{
    private const ulong ExponentMask = 0x7FF0000000000000;
    private const ulong MantissaMask = 0x000FFFFFFFFFFFFF;

    /*
     * 1. Unpacks both doubles and shifts the mantissas left 3 to make room
     *    for the rounding bits (guard, round, sticky) / GRS.
     * 2. Swaps so a has the bigger magnitude; a's sign becomes the result's sign.
     * 3. Shifts mb right by the exponent difference so both use ea,
     *    keeping a sticky bit for anything that falls off.
     * 4. Adds the mantissas if the signs match, otherwise subtracts them
     *    (an exact cancellation like x − x returns +0).
     * 5. Normalizes, rounds and packs the result back into a double.
     */
    public static double Add(double a, double b)
    {
        long ea, eb;
        ulong sa, sb, ma, mb;
        Unpack(a, out sa, out ea, out ma);
        Unpack(b, out sb, out eb, out mb);

        ma <<= 3; mb <<= 3;
        if (eb > ea || ((eb == ea) & mb > ma))
        {
            (a, b) = (b, a);
            (sa, sb) = (sb, sa);
            (ea, eb) = (eb, ea);
            (ma, mb) = (mb, ma);
        }

        ulong sign = sa;
        long exponent = ea;
        long d = BitwiseInt.Subtract(ea, eb);

        if (d >= 56) mb = (ulong)((mb != 0) ? 1 : 0);
        else
        {
            ulong shifted = mb >> (int)d;
            if ((shifted << (int)d) != mb) shifted |= 1;
            mb = shifted;
        }

        ulong mantissa = 0;
        if (sa == sb) mantissa = (ulong)BitwiseInt.Add((long)ma, (long)mb);
        else
        {
            mantissa = (ulong)BitwiseInt.Subtract((long)ma, (long)mb);
            if (mantissa == 0) return 0.0;
        }

        Normalize(ref exponent, ref mantissa);
        Round(ref exponent, ref mantissa);
        return Pack(sign, exponent, mantissa);
    }

    // a − b is the same as a + (−b), so it negates b and adds.
    public static double Subtract(double a, double b) => Add(a, Negate(b));

    /*
     * 1. Unpacks both doubles; the result's sign is sa XOR sb.
     * 2. Adds the exponents and removes one bias (1022 matches where
     *    the loop leaves the leading 1).
     * 3. Multiplies the mantissas with shift-and-add, shifting the result right
     *    each pass (keeping a sticky bit) so it always fits in 64 bits.
     * 4. Normalizes, rounds and packs the result back into a double.
     */
    public static double Multiply(double a, double b)
    {
        long ea, eb;
        ulong sa, sb, ma, mb;
        Unpack(a, out sa, out ea, out ma);
        Unpack(b, out sb, out eb, out mb);

        ulong sign = sa ^ sb;
        long exponent = BitwiseInt.Subtract(BitwiseInt.Add(ea, eb), 1022);

        ulong mantissa = 0;
        ulong a3 = ma << 3;  
        
        // 53 passes: one for each bit of mb (bit 52 is the hidden 1).
        for (ulong i = 1UL << 52; i != 0; i >>= 1)
        {
            // If the current bit of mb is 1, add a3 into the result.
            if ((mb & 1) != 0) mantissa = (ulong)BitwiseInt.Add((long)mantissa, (long)a3);

            // Shift the result right, keeping the sticky bit
            // (same trick as in Normalize).
            ulong lostBit = mantissa & 1;
            mantissa >>= 1;
            mantissa |= lostBit;

            // Move to the next bit of mb.
            mb >>= 1;
        }

        Normalize(ref exponent, ref mantissa);
        Round(ref exponent, ref mantissa);
        return Pack(sign, exponent, mantissa);
    }

    /*
     * 1. Unpacks both doubles; the result's sign is sa XOR sb.
     * 2. Subtracts the exponents and adds the bias back (1022 matches
     *    where the loop puts the first quotient bit).
     * 3. Long-divides ma by mb for 57 quotient bits: subtracts mb when it fits,
     *    then shifts r left (brings down a 0).
     * 4. Sets the sticky bit if a remainder is left over.
     * 5. Normalizes, rounds and packs the result back into a double.
     */
    public static double Divide(double a, double b)
    {
        if (b == 0) throw new DivideByZeroException();
        long ea, eb;
        ulong sa, sb, ma, mb;
        Unpack(a, out sa, out ea, out ma);
        Unpack(b, out sb, out eb, out mb);

        ulong sign = sa ^ sb;
        long exponent = BitwiseInt.Add(BitwiseInt.Subtract(ea, eb), 1022);

        ulong mantissa = 0;
        ulong r = ma;

        for (ulong mask = 1UL << 56; mask != 0; mask >>= 1)
        {
            if (r >= mb)
            {
                r = (ulong)BitwiseInt.Subtract((long)r, (long)mb);
                mantissa |= mask;
            }

            r <<= 1;   // bring down a 0 for the next bit
        }

        if (r != 0) mantissa |= 1;

        Normalize(ref exponent, ref mantissa);
        Round(ref exponent, ref mantissa);
        return Pack(sign, exponent, mantissa);
    }

    // Unpacks x, flips the sign and packs it back together.
    public static double Negate(double x)
    {
        ulong sign, mantissa; long exponent;
        Unpack(x, out sign, out exponent, out mantissa);
        sign ^= 1;
        double ans = Pack(sign, exponent, mantissa);

        return ans;
    }

    /*
     * 1. Reads the raw 64 bits and splits them into sign, exponent and mantissa.
     * 2. Normal numbers get the hidden 1 back at bit 52; zero and subnormals
     *    get exponent 1 instead (same scale, but no hidden 1).
     */
    private static void Unpack(double x, out ulong sign, out long exponent, out ulong mantissa)
    {
        ulong bits = BitConverter.DoubleToUInt64Bits(x);

        sign = bits >> 63;
        exponent = (long)((bits >> 52) & 0x7FF);
        mantissa = bits & MantissaMask;

        if (exponent != 0) mantissa |= 1UL << 52;
        else exponent = 1;
    }

    /*
     * 1. No hidden 1 at bit 52 means zero or subnormal, so the exponent field is 0.
     * 2. Shifts the sign and exponent into place, drops the hidden 1
     *    and joins the three fields into one double.
     */
    private static double Pack(ulong sign, long exponent, ulong mantissa)
    {
        if ((mantissa & (1UL << 52)) == 0) exponent = 0;

        ulong bits = (sign << 63)
                   | ((ulong)exponent << 52)
                   | (mantissa & MantissaMask);

        return BitConverter.UInt64BitsToDouble(bits);
    }

    /*
     * 1. Zero has no leading 1, so it returns right away.
     * 2. Too big: shifts right (keeping a sticky bit) and adds 1 to the exponent.
     * 3. Too small: shifts left and subtracts 1 from the exponent.
     * 4. Stops with the leading 1 at bit 55; bits 2–0 are guard, round, sticky.
     */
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

    /*
     * 1. Saves the 3 extra bits (guard, round, sticky) and shifts them off.
     * 2. Rounds up if they're more than half, or exactly half and the last bit is 1
     *    (round to nearest, ties to even).
     * 3. If rounding up carried into bit 53, shifts right and adds 1 to the exponent.
     */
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

    // NaN: all exponent bits are 1 and the mantissa isn't 0.
    private static bool IsNaN(double x)
    {
        ulong bits = BitConverter.DoubleToUInt64Bits(x);
        return (bits & ExponentMask) == ExponentMask && (bits & MantissaMask) != 0;
    }

    // Infinity: all exponent bits are 1 and the mantissa is 0.
    private static bool IsInfinity(double x)
    {
        ulong bits = BitConverter.DoubleToUInt64Bits(x);
        return (bits & ExponentMask) == ExponentMask && (bits & MantissaMask) == 0;
    }

    // Zero: every bit except the sign is 0, so +0 and −0 both count.
    private static bool IsZero(double x)
    {
        ulong bits = BitConverter.DoubleToUInt64Bits(x);
        return (bits & (ExponentMask | MantissaMask)) == 0;
    }
}
