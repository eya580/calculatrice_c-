/*
 namespace WinFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button02_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
*/
using System.Globalization;

namespace WinFormsApp
{
    public partial class Form1 : Form
    {
        private double currentValue = 0;
        private string currentOperation = "";
        private bool isNewNumber = true;

        public Form1()
        {
            InitializeComponent();
            textBox.Text = "0"; // Initialize display
        }

        // Digit buttons (0-9)
        private void button0_Click_1(object sender, EventArgs e) => AppendDigit("0");
        private void button1_Click_1(object sender, EventArgs e) => AppendDigit("1");
        private void button2_Click(object sender, EventArgs e) => AppendDigit("2");
        private void button3_Click_1(object sender, EventArgs e) => AppendDigit("3");
        private void button4_Click_1(object sender, EventArgs e) => AppendDigit("4");
        private void button5_Click_1(object sender, EventArgs e) => AppendDigit("5");
        private void button6_Click_1(object sender, EventArgs e) => AppendDigit("6");
        private void button7_Click(object sender, EventArgs e) => AppendDigit("7");
        private void button8_Click_1(object sender, EventArgs e) => AppendDigit("8");
        private void button9_Click_1(object sender, EventArgs e) => AppendDigit("9");

        // Decimal point (insert culture-specific decimal separator)
        private void button00_Click_1(object sender, EventArgs e)
        {
            var sep = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            if (isNewNumber || textBox.Text == "Error")
            {
                textBox.Text = "0" + sep;
                isNewNumber = false;
            }
            else if (!textBox.Text.Contains(sep))
            {
                textBox.Text += sep;
            }
        }

        // Operation buttons
        private void button02_Click(object sender, EventArgs e) => OperationButton_Click("+"); // +
        private void button03_Click_1(object sender, EventArgs e) => OperationButton_Click("-"); // -
        private void button04_Click_1(object sender, EventArgs e) => OperationButton_Click("/"); // /
        private void button05_Click_1(object sender, EventArgs e) => OperationButton_Click("*"); // *

        // Equals button
        private void button01_Click_1(object sender, EventArgs e)
        {
            Calculate();
            currentOperation = "";
            isNewNumber = true;
        }

        // Clear (C) button
        private void button07_Click_1(object sender, EventArgs e)
        {
            textBox.Text = "0";
            currentValue = 0;
            currentOperation = "";
            isNewNumber = true;
        }

        // Clear Entry (CE) button
        private void button06_Click_1(object sender, EventArgs e)
        {
            textBox.Text = "0";
            isNewNumber = true;
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            // Optional: Add validation if needed
        }

        private void AppendDigit(string digit)
        {
            if (isNewNumber || textBox.Text == "Error")
            {
                textBox.Text = digit;
                isNewNumber = false;
            }
            else
            {
                textBox.Text += digit;
            }
        }

        private void OperationButton_Click(string operation)
        {
            if (!isNewNumber && !string.IsNullOrEmpty(currentOperation))
            {
                Calculate();
            }
            else
            {
                if (!double.TryParse(textBox.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out currentValue))
                {
                    textBox.Text = "Error";
                    ResetState();
                    return;
                }
            }

            currentOperation = operation;
            isNewNumber = true;
        }

        private void Calculate()
        {
            if (string.IsNullOrEmpty(currentOperation))
                return;

            if (!double.TryParse(textBox.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out double newValue))
            {
                textBox.Text = "Error";
                ResetState();
                return;
            }

            switch (currentOperation)
            {
                case "+":
                    currentValue += newValue;
                    break;
                case "-":
                    currentValue -= newValue;
                    break;
                case "*":
                    currentValue *= newValue;
                    break;
                case "/":
                    if (newValue != 0)
                        currentValue /= newValue;
                    else
                    {
                        textBox.Text = "Error";
                        ResetState();
                        return;
                    }
                    break;
            }

            textBox.Text = currentValue.ToString(CultureInfo.CurrentCulture);
            isNewNumber = true;
        }

        private void ResetState()
        {
            currentValue = 0;
            currentOperation = "";
            isNewNumber = true;
        }
    }
}
