namespace BitwiseCalculator;

public static class ExpressionEvaluator
{
    private static string digits = "1234567890";
    private static bool IsDigit(char c)
    {
        return digits.Contains(c);
    }

    private static List<string> Tokenize(string s)
    {
        List<string> tokens = new();
        int n = s.Length, i = 0;

        while (i < n)
        {
            if (s[i] == ' ') i++;
            else if (IsDigit(s[i]) || s[i] == '.')
            {
                string num = "";
                bool hasDot = false;

                while (i < n && (IsDigit(s[i]) || s[i] == '.'))
                {
                    if (s[i] == '.')
                    {
                        if (hasDot) throw new FormatException("Number has two decimal points.");
                        hasDot = true;
                    }

                    num += s[i++];
                }

                tokens.Add(num);
            }
            else tokens.Add(s[i++].ToString());
        }

        return tokens;
    }

}
