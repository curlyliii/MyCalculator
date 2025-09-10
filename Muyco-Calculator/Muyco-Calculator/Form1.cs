using System;
using System.Windows.Forms;

namespace Muyco_Calculator
{
    public partial class Form1 : Form
    {
        string currentInput = "";
        private double firstNumber = 0;
        private string operation = "";
        private bool isOperationPerformed = false;

        public Form1()
        {
            InitializeComponent();
        }

        // Convert decimal to simplified fraction
        private string DecimalToFraction(double value, int maxDenominator = 1000)
        {
            if (value % 1 == 0) // already integer
                return value.ToString();

            int sign = Math.Sign(value);
            value = Math.Abs(value);
            int numerator = 1, denominator = 1;
            double bestError = Math.Abs(value - (double)numerator / denominator);

            for (int d = 1; d <= maxDenominator; d++)
            {
                int n = (int)Math.Round(value * d);
                double error = Math.Abs(value - (double)n / d);
                if (error < bestError)
                {
                    numerator = n;
                    denominator = d;
                    bestError = error;
                }
            }

            int gcd = GCD(numerator, denominator);
            numerator /= gcd;
            denominator /= gcd;

            return (sign * numerator) + "/" + denominator;
        }

        // GCD Helper
        private int GCD(int a, int b)
        {
            return b == 0 ? a : GCD(b, a % b);
        }

        // Number button click handler shared by all number buttons
        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (isOperationPerformed)
            {
                textBox1.Text = "";
                isOperationPerformed = false;
            }

            if (button.Text == ".")
            {
                if (!textBox1.Text.Contains("."))
                    textBox1.Text += button.Text;
            }
            else
            {
                if (textBox1.Text == "0")
                    textBox1.Text = button.Text;
                else
                    textBox1.Text += button.Text;
            }
        }


        // Equals button
        private void buttonEquals_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, out double secondNumber))
            {
                MessageBox.Show("Invalid input.");
                return;
            }

            double result = 0;

            switch (operation)
            {
                case "+": result = firstNumber + secondNumber; break;
                case "-": result = firstNumber - secondNumber; break;
                case "*": result = firstNumber * secondNumber; break;
                case "/":
                    if (secondNumber != 0)
                        result = firstNumber / secondNumber;
                    else
                    {
                        MessageBox.Show("Cannot divide by zero!");
                        return;
                    }
                    break;
                default:
                    MessageBox.Show("No operation selected.");
                    return;
            }

            textBox1.Text = result.ToString();
            isOperationPerformed = true;
        }

        //Fraction button
        private void buttonFraction_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double value))
            {
                textBox1.Text = DecimalToFraction(value);
            }
            else
            {
                MessageBox.Show("Invalid number format!");
            }
        }

        //Clear 
        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            firstNumber = 0;
            operation = "";
            currentInput = "";
            isOperationPerformed = false;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void OperationButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (double.TryParse(textBox1.Text, out firstNumber))
            {
                operation = button.Text;
                isOperationPerformed = true;
            }
            else
            {
                MessageBox.Show("Invalid input for operation.");
            }
        }


    }
}
