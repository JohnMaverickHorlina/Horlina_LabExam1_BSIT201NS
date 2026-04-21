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

namespace Horlina_LabExam1_BSIT201NS
{
   
    public partial class Example1 : Form
    {

        string currentInput = "";
        double result = 0;
        string operation = "";
        bool operationPending = false;

        public Example1()
        {
            InitializeComponent();
        }

        private void Example1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }
        private void Evaluate()
        {
            if (currentInput != "")
            {
                double secondNumber = double.Parse(currentInput);

                switch (operation)
                {
                    case "+":
                        result += secondNumber;
                        break;
                    case "-":
                        result -= secondNumber;
                        break;
                    case "*":
                        result *= secondNumber;
                        break;
                    case "/":
                        if (secondNumber != 0)
                            result /= secondNumber;
                        else
                            MessageBox.Show("Cannot divide by zero!");
                        break;
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (currentInput != "")
            {
                if (operationPending)
                {
                    Evaluate();
                }
                else
                {
                    result = double.Parse(currentInput);
                }

                operation = button.Text;
                currentInput = "";
                operationPending = true;
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (currentInput != "")
            {
                if (operationPending)
                {
                    Evaluate();
                }
                else
                {
                    result = double.Parse(currentInput);
                }

                operation = button.Text;
                currentInput = "";
                operationPending = true;
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (currentInput != "")
            {
                if (operationPending)
                {
                    Evaluate();
                }
                else
                {
                    result = double.Parse(currentInput);
                }

                operation = button.Text;
                currentInput = "";
                operationPending = true;
            }
        }
        private void button14_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (currentInput != "")
            {
                if (operationPending)
                {
                    Evaluate();
                }
                else
                {
                    result = double.Parse(currentInput);
                }

                operation = button.Text;
                currentInput = "";
                operationPending = true;
            }
        }
        private void button15_Click(object sender, EventArgs e)
        {
            Evaluate();
            textBox1.Text = result.ToString();
            currentInput = result.ToString();
            operationPending = false;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            currentInput = "";
            result = 0;
            operation = "";
            operationPending = false;
            textBox1.Text = "0";
        }
    }
}
