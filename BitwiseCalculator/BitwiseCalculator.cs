using System.Globalization;

namespace BitwiseCalculator;

public partial class BitwiseCalculator : Form
{
    private const int CellSize = 150;
    private const int Gap = 3;
    private const int Rows = 5;
    private const int Columns = 4;
    private const int HeaderSize = 150;
    private const int FormWidth = CellSize * Columns + Gap * (Columns - 1);
    private const int FormHeight = CellSize * Rows + Gap * (Rows - 1) + HeaderSize;
    private const int MaxLength = 25;
    private const string Neg = "\u207A\u2215\u208B";
    private string[] labels = { "Del", "(", ")", "/",
                                "7", "8", "9", "*",
                                "4", "5", "6", "-",
                                "1", "2", "3", "+",
                                Neg, "0", ".", "=" };
    private DateTime lastClearClick = DateTime.MinValue;
    private Label display = new();
    private static readonly Font BigFont = new Font("Segoe UI", 28);
    private static readonly Font SmallFont = new Font("Segoe UI", 20);
    private static readonly Color BackgroundColor = Color.FromArgb(105, 20, 28);
    private static readonly Color DisplayBackColor = Color.FromArgb(62, 60, 56);
    private static readonly Color DisplayTextColor = Color.FromArgb(220, 214, 205);
    private static readonly Color DigitBackColor = Color.FromArgb(140, 52, 62);
    private static readonly Color DigitTextColor = Color.FromArgb(240, 218, 218);
    private static readonly Color OperatorBackColor = Color.FromArgb(118, 30, 40);
    private static readonly Color OperatorTextColor = Color.FromArgb(240, 218, 218);
    private static readonly Color SpecialBackColor = Color.FromArgb(88, 16, 24);
    private static readonly Color SpecialTextColor = Color.FromArgb(225, 180, 185);
    private static readonly Color EqualsBackColor = Color.FromArgb(118, 30, 40);
    private static readonly Color EqualsTextColor = Color.FromArgb(240, 218, 218);
    private static readonly Color ButtonBorderColor = Color.FromArgb(60, 8, 14);

    public BitwiseCalculator()
    {
        InitializeComponent();
        InitForm();
        InitButtons();
        InitDisplay();
    }

    private void InitForm()
    {
        ClientSize = new Size(FormWidth, FormHeight);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        this.BackColor = BackgroundColor;
        Text = "BitCalculator";
    }

    private void InitDisplay()
    {
        display.AutoSize = false;
        display.Size = new Size(FormWidth, HeaderSize);
        display.Location = new Point(0, 0);
        display.Font = BigFont;
        display.TextAlign = ContentAlignment.BottomRight;
        display.BackColor = DisplayBackColor;
        display.ForeColor = DisplayTextColor;
        display.Padding = new Padding(0, 0, 15, 10);
        display.Text = "0";
        Controls.Add(display);
    }

    private void InitButtons()
    {
        for (int i = 0; i < labels.Length; i++)
        {
            Button b = new Button
            {
                Text = labels[i],
                Font = new Font("Segoe UI", 16),
                Size = new Size(CellSize, CellSize),
                Location = new Point((i % Columns) * (CellSize + Gap), HeaderSize + (i / Columns) * (CellSize + Gap)),
                FlatStyle = FlatStyle.Flat,
                BackColor = GetBackColor(labels[i]),
                ForeColor = GetTextColor(labels[i])
            };
            b.FlatAppearance.BorderColor = ButtonBorderColor;
            Controls.Add(b);
            b.Click += ButtonClick;
        }
    }

    private static Color GetBackColor(string label)
    {
        if (label == "=") return EqualsBackColor;
        if (label == "Del" || label == Neg) return SpecialBackColor;
        if ("+-*/()".Contains(label)) return OperatorBackColor;
        return DigitBackColor;
    }

    private static Color GetTextColor(string label)
    {
        if (label == "=") return EqualsTextColor;
        if (label == "Del" || label == Neg) return SpecialTextColor;
        if ("+-*/()".Contains(label)) return OperatorTextColor;
        return DigitTextColor;
    }

    private void ButtonClick(object? sender, EventArgs e)
    {
        if (display.Text == "Error")
        {
            display.Text = "0";
            return;
        }

        Button b = (Button)sender!;
        switch (b.Text)
        {
            case "Del":
                if (display.Text.Length <= 1)
                {
                    display.Text = "0";
                    break;
                }
                DateTime now = DateTime.Now;
                bool isDoubleClick = (now - lastClearClick).TotalMilliseconds <= SystemInformation.DoubleClickTime;
                lastClearClick = now;
                if (isDoubleClick) display.Text = "0";
                else display.Text = display.Text.Remove(display.Text.Length - 1);
                break;
            case Neg:
                string text = display.Text;
                if (text == "0") break;
                int end = text.Length - 1;
                if (!char.IsDigit(text[end]) && text[end] != '.') break;
                if (text.Length >= 2 && text[end] == '0' && 
                    (!char.IsDigit(text[end - 1]) && text[end - 1] != '.')) break;

                int start = end;
                while (start > 0 && (char.IsDigit(text[start - 1]) || text[start - 1] == '.')) start--;

                bool hasUnaryMinus = start > 0 && text[start - 1] == '-'
                    && (start == 1 || "+-*/(".Contains(text[start - 2]));

                if (hasUnaryMinus) display.Text = text.Remove(start - 1, 1);   
                else if (text.Length < MaxLength) display.Text = text.Insert(start, "-");
                break;
            case "=":
                try 
                {
                    display.Text = ExpressionEvaluator.Evaluate(display.Text).ToString("G15", CultureInfo.InvariantCulture);
                }
                catch
                {
                    display.Text = "Error";
                }
                
                break;
            default:
                if (display.Text.Length >= MaxLength) break;
                if (display.Text == "0" && !".+-*/)".Contains(b.Text))
                {
                    display.Text = b.Text;
                    break;
                }
                display.Text += b.Text;
                break;
        }

        if (display.Text.Length > 18) display.Font = SmallFont;
        else display.Font = BigFont;
    }
}
