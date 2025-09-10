using System.Data;

namespace CalculatorVillarazo
{
    public partial class Form1 : Form
    {
        string input = "";
        double result = 0;
        string operation = "";
        bool isOperationPending = false;
        bool justCalculated = false;
        string completeExpression = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox3.Text = "";
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            if (justCalculated)
            {
                input = "";
                result = 0;
                operation = "";
                isOperationPending = false;
                justCalculated = false;
                completeExpression = "";
                textBox3.Text = "";
            }

            Button button = (Button)sender;
            input += button.Text;
            textBox2.Text = input;

            UpdateCompleteExpression();
        }

        private void Dot_Click(object sender, EventArgs e)
        {
            if (justCalculated)
            {
                input = "";
                result = 0;
                operation = "";
                isOperationPending = false;
                justCalculated = false;
                completeExpression = "";
                textBox3.Text = "";
            }

            Button button = (Button)sender;

            if (!input.Contains("."))
            {
                input += button.Text;
                textBox2.Text = input;

                UpdateCompleteExpression();
            }
        }

        private void UpdateCompleteExpression()
        {
            if (string.IsNullOrEmpty(completeExpression))
            {
                if (!string.IsNullOrEmpty(input))
                {
                    textBox3.Text = input;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(input))
                {
                    textBox3.Text = completeExpression + input;
                }
                else
                {
                    textBox3.Text = completeExpression;
                }
            }
        }

        private void Calculate()
        {
            if (isOperationPending && !string.IsNullOrEmpty(input) && input != "-")
            {
                double secondNumber = double.Parse(input);

                string finalExpression = completeExpression + input + " =";
                textBox3.Text = finalExpression;

                switch (operation)
                {
                    case "+":
                        result += secondNumber;
                        break;
                    case "-":
                        result -= secondNumber;
                        break;
                    case "x":
                        result *= secondNumber;
                        break;
                    case "÷":
                        if (secondNumber != 0)
                            result /= secondNumber;
                        else
                        {
                            textBox2.Text = "Error";
                            input = "";
                            result = 0;
                            operation = "";
                            isOperationPending = false;
                            justCalculated = false;
                            completeExpression = "";
                            textBox3.Text = "";
                            return;
                        }
                        break;
                }

                textBox2.Text = result.ToString();
                input = result.ToString();
                isOperationPending = false;
                justCalculated = true;
            }
        }

        private void OperationButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string newOperation = button.Text;

            if (justCalculated)
            {
                completeExpression = result.ToString() + " " + newOperation + " ";
                textBox3.Text = completeExpression;
                operation = newOperation;
                isOperationPending = true;
                input = "";
                justCalculated = false;
                return;
            }

            if (string.IsNullOrEmpty(input))
            {
                if (newOperation == "-" && string.IsNullOrEmpty(operation))
                {
                    input = "-";
                    textBox2.Text = input;
                    if (string.IsNullOrEmpty(completeExpression))
                    {
                        textBox3.Text = input;
                    }
                    else
                    {
                        textBox3.Text = completeExpression + input;
                    }
                }
                else if (!string.IsNullOrEmpty(completeExpression))
                {
                    completeExpression = completeExpression.Substring(0, completeExpression.Length - 3) + newOperation + " ";
                    operation = newOperation;
                    textBox3.Text = completeExpression;
                }
                return;
            }

            if (isOperationPending)
            {
                Calculate();
                if (textBox2.Text == "Error") return;

                completeExpression = result.ToString() + " " + newOperation + " ";
                operation = newOperation;
                isOperationPending = true;
                input = "";
                justCalculated = false;
            }
            else
            {
                if (input != "-")
                {
                    if (string.IsNullOrEmpty(completeExpression))
                    {
                        result = double.Parse(input);
                        completeExpression = input + " " + newOperation + " ";
                    }
                    else
                    {
                        result = double.Parse(input);
                        completeExpression += input + " " + newOperation + " ";
                    }

                    operation = newOperation;
                    isOperationPending = true;
                    input = "";
                    textBox3.Text = completeExpression;
                }
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            input = "";
            result = 0;
            operation = "";
            isOperationPending = false;
            justCalculated = false;
            completeExpression = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }

        private void Equals_Click(object sender, EventArgs e)
        {
            Calculate();
        }

        private void Backspace_Click(object sender, EventArgs e)
        {
            if (justCalculated)
            {
                return;
            }

            if (!string.IsNullOrEmpty(input))
            {
                input = input.Substring(0, input.Length - 1);
                textBox2.Text = input;
                UpdateCompleteExpression();

                if (string.IsNullOrEmpty(input) && isOperationPending)
                {
                    if (completeExpression.Length >= 3)
                    {
                        completeExpression = completeExpression.Substring(0, completeExpression.Length - 3);
                        textBox3.Text = completeExpression;
                    }
                }
            }
        }

        private void Number1_Click(object sender, EventArgs e) => NumberButton_Click(sender, e);
        private void Number2_Click(object sender, EventArgs e) => NumberButton_Click(sender, e);
        private void Number3_Click(object sender, EventArgs e) => NumberButton_Click(sender, e);
        private void Number4_Click(object sender, EventArgs e) => NumberButton_Click(sender, e);
        private void Number5_Click(object sender, EventArgs e) => NumberButton_Click(sender, e);
        private void Number6_Click(object sender, EventArgs e) => NumberButton_Click(sender, e);
        private void Number7_Click(object sender, EventArgs e) => NumberButton_Click(sender, e);
        private void Number8_Click(object sender, EventArgs e) => NumberButton_Click(sender, e);
        private void Number9_Click(object sender, EventArgs e) => NumberButton_Click(sender, e);
        private void Number0_Click(object sender, EventArgs e) => NumberButton_Click(sender, e);

        private void button4_Click(object sender, EventArgs e) => OperationButton_Click(sender, e);
        private void button5_Click(object sender, EventArgs e) => OperationButton_Click(sender, e);
        private void button9_Click(object sender, EventArgs e) => OperationButton_Click(sender, e);
        private void button13_Click(object sender, EventArgs e) => OperationButton_Click(sender, e);
    }
}