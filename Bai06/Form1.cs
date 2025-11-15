using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai06
{
    public partial class FormCalculator : System.Windows.Forms.Form
    {
        private static bool InvalidExpression = false;
        private static bool InvalidExpressionFirstDisplay = false;
        private const string InvalidTextDisplay = "Invalid!";
        private double Memory = 0;
        public FormCalculator()
        {
            InitializeComponent();
        }

        private static string SetError()
        {
            InvalidExpressionFirstDisplay = true;
            return InvalidTextDisplay;
        }

        private static bool IsOperator(char c)
        {
            return (c == '+' || c == '-' || c == '*' || c == '/');
        }
        public static string Solve(string s)
        {
            if (s == InvalidTextDisplay || s == "") return "";
            var nums = new List<double>();
            var ops = new List<char>();

            for (int i = 0; i < s.Length;)
            {
                bool isNegativeNumber = (s[i] == '-') && (i == 0 || IsOperator(s[i - 1]));
                if (char.IsDigit(s[i]) || s[i] == '.' || isNegativeNumber)
                {
                    int start = i++;
                    while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.')) i++;
                    string numStr = s.Substring(start, i - start);

                    int decimalCount = 0;
                    foreach (char c in numStr)
                        if (c == '.') decimalCount++;

                    if (decimalCount > 1) return SetError();

                    if (decimalCount == 1)
                    {
                        if (numStr == ".") return SetError();

                        bool hasDigitBefore = numStr[0] != '.' && char.IsDigit(numStr[0]);
                        bool hasDigitAfter = numStr[numStr.Length - 1] != '.' && char.IsDigit(numStr[numStr.Length - 1]);

                        if (!hasDigitBefore && !hasDigitAfter) return SetError();
                    }
                    if (!double.TryParse(numStr, out double numToAdd))
                        return SetError();
                    else
                        nums.Add(numToAdd);
                }
                else if (IsOperator(s[i]))
                {
                    ops.Add(s[i++]);
                }
                else
                {
                    i++;
                }
            }

            int j = 0;
            while (j < ops.Count)
            {
                if (ops[j] == '*' || ops[j] == '/')
                {
                    if (j + 1 >= nums.Count) return SetError();

                    double result = (ops[j] == '*' ? nums[j] * nums[j + 1] : nums[j] / nums[j + 1]);
                    nums[j] = result;
                    nums.RemoveAt(j + 1);
                    ops.RemoveAt(j);
                }
                else
                {
                    j++;
                }
            }

            double r = nums[0];
            for (int i = 0; i < ops.Count; i++)
            {
                if (i + 1 >= nums.Count) return SetError();
                r = (ops[i] == '+' ? r + nums[i + 1] : r - nums[i + 1]);
            }
            return r.ToString();
        }

        private void buttonC_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Clear();
            Memory = 0;
        }

        private void buttonCE_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Clear();
        }

        private void buttonBackspace_Click(object sender, EventArgs e)
        {
            if (!(textBoxDisplayAnswer.Text == ""))
            {
                textBoxDisplayAnswer.Text = textBoxDisplayAnswer.Text.Remove(textBoxDisplayAnswer.Text.Length - 1, 1);
            }
        }

        private void textBoxDisplayAnswer_TextChanged(object sender, EventArgs e)
        {
            if (textBoxDisplayAnswer.Text != "" && textBoxDisplayAnswer.Text[0] == '0') 
            {
                textBoxDisplayAnswer.Text = textBoxDisplayAnswer.Text.Remove(0, 1);
            }

            if (InvalidExpressionFirstDisplay)
            {
                InvalidExpression = true;
                InvalidExpressionFirstDisplay = false;
                return;
            }

            if (InvalidExpression)
            {
                textBoxDisplayAnswer.Text = "";
                InvalidExpression = false;
            }
        }

        private void buttonZero_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "0";
        }

        private void buttonOne_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "1";
        }

        private void buttonTwo_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "2";
        }

        private void buttonThree_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "3";
        }

        private void buttonFour_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "4";
        }

        private void buttonFive_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "5";
        }

        private void buttonSix_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "6";
        }

        private void buttonSeven_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "7";
        }

        private void buttonEight_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "8";
        }

        private void buttonNine_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "9";
        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "+";
        }

        private void buttonDifference_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "-";
        }

        private void buttonMultiply_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "*";
        }

        private void buttonDivide_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += "/";
        }

        private void buttonDot_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text += ".";
        }

        private void buttonAnswer_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text = Solve(textBoxDisplayAnswer.Text);
        }

        private void buttonSqrt_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(Solve(textBoxDisplayAnswer.Text), out double result) || result < 0)
                textBoxDisplayAnswer.Text = SetError();
            else
                textBoxDisplayAnswer.Text = Math.Sqrt(result).ToString();
        }

        private void buttonChangePolar_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(Solve(textBoxDisplayAnswer.Text), out double result))
                textBoxDisplayAnswer.Text = SetError();
            else
                textBoxDisplayAnswer.Text = (-result).ToString();
        }

        private void buttonOneDivideBy_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(Solve(textBoxDisplayAnswer.Text), out double result))
                textBoxDisplayAnswer.Text = SetError();
            else
                textBoxDisplayAnswer.Text = (1 / result).ToString();
        }

        private void buttonPercent_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(Solve(textBoxDisplayAnswer.Text), out double result))
                textBoxDisplayAnswer.Text = SetError();
            else
                textBoxDisplayAnswer.Text = (result / 100).ToString();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxDisplayAnswer.Text);
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string CopiedText = Clipboard.GetText();

            foreach (char c in CopiedText.ToCharArray())
            {
                if (!IsOperator(c) && !Char.IsDigit(c))
                {
                    textBoxDisplayAnswer.Text = SetError();
                    return;
                }
            }

            textBoxDisplayAnswer.Text = CopiedText;
        }

        private void viewHelpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("https://support.microsoft.com/en-us/windows");
        }

        private void buttonMS_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(Solve(textBoxDisplayAnswer.Text), out double result))
                Memory = 0;
            else
                Memory = result;
        }

        private void buttonMR_Click(object sender, EventArgs e)
        {
            textBoxDisplayAnswer.Text = Memory.ToString();
        }

        private void buttonMC_Click(object sender, EventArgs e)
        {
            Memory = 0;
        }

        private void buttonMPlus_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(Solve(textBoxDisplayAnswer.Text), out double result))
                Memory = 0;
            else
                Memory += result;
        }
    }
}
