using System.Globalization;

namespace BitwiseCalculator;

public static class ExpressionEvaluator
{
    public static double Evaluate(string expression)
    {
        List<string> tokens = Tokenize(expression);
        Stack<double> operands = new();
        Stack<char> operators = new();

        foreach (string token in tokens)
        {
            if (IsDigit(token[0])) operands.Push(double.Parse(token, CultureInfo.InvariantCulture));
            else if (token == "(") operators.Push('(');
            else if (token == ")")
            {
                while (operators.Count != 0 && operators.Peek() != '(') EvalOne(operands, operators);
                if (operators.Count == 0) throw new FormatException("Missing '('");
                operators.Pop();
            }
            else
            {
                char op = token[0];

                while (operators.Count != 0 &&
                       PrecedenceOf(operators.Peek()) >= PrecedenceOf(op))
                {
                    EvalOne(operands, operators);
                }

                operators.Push(op);
            }    
        }

        while (operators.Count != 0)
        {
            if (operators.Peek() == '(') throw new FormatException("Missing ')'");
            EvalOne(operands, operators);
        }

        return operands.Peek();
    }

    private static bool IsDigit(char c) => "1234567890".Contains(c);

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

    private static void EvalOne(Stack<double> operands, Stack<char> operators)
    {
        char op = operators.Pop();
        double rhs = operands.Pop();
        double lhs = operands.Pop();

        if (op == '+') operands.Push(BitwiseDouble.Add(lhs, rhs));
        else if (op == '-') operands.Push(BitwiseDouble.Subtract(lhs, rhs));
        else if (op == '*') operands.Push(BitwiseDouble.Multiply(lhs, rhs));
        else if (op == '/') operands.Push(BitwiseDouble.Divide(lhs, rhs));
        else throw new FormatException($"Unknown operator: {op}");
    }

    private static int PrecedenceOf(char op)
    {
        if (op == '(') return 0;
        else if (op == '+' || op == '-') return 1;
        else if (op == '*' || op == '/') return 2;
        else throw new FormatException($"Unknown operator: {op}");
    }
}
