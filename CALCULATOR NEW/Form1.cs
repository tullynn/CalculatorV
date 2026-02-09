using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CALCULATOR_NEW
{
    public partial class Calculator : Form
    {
        public Calculator()
        {
            InitializeComponent();
        }

        double number1, number2, result;
        string choice;
        List<string> HistoryList = new List<string>();

        private void btn5_Click(object sender, EventArgs e)
        {
            if (textBoxDisplay.Text == "0") textBoxDisplay.Text = "5";
            else textBoxDisplay.Text += "5";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (textBoxDisplay.Text == "0") textBoxDisplay.Text = "8";
            else textBoxDisplay.Text += "8";
        }

        private void eksiLabel_Click(object sender, EventArgs e)
        {
            choice = "-";
            number1 = int.Parse(textBoxDisplay.Text);
            textBoxDisplay.Text = "";

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (textBoxDisplay.Text == "0") textBoxDisplay.Text = "1";
            else textBoxDisplay.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (textBoxDisplay.Text == "0") textBoxDisplay.Text = "2";
            else textBoxDisplay.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (textBoxDisplay.Text == "0") textBoxDisplay.Text = "3";
            else textBoxDisplay.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (textBoxDisplay.Text == "0") textBoxDisplay.Text = "4";
            else textBoxDisplay.Text += "4";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (textBoxDisplay.Text == "0") textBoxDisplay.Text = "6";
            else textBoxDisplay.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (textBoxDisplay.Text == "0") textBoxDisplay.Text = "7";
            else textBoxDisplay.Text += "7";
        }

        private void artiLabel_Click(object sender, EventArgs e)
        {
            choice = "+";
            number1 = int.Parse(textBoxDisplay.Text);
            textBoxDisplay.Text = "";

        }

        private void carpmaLabel_Click(object sender, EventArgs e)
        {
            choice = "x";
            number1 = int.Parse(textBoxDisplay.Text);
            textBoxDisplay.Text = "";

        }

        private void bolmeLabel_Click(object sender, EventArgs e)
        {
            choice = "/";
            number1 = int.Parse(textBoxDisplay.Text);
            textBoxDisplay.Text = "";

        }

        private void esittirLabel_Click(object sender, EventArgs e)
        {
            number2 = int.Parse(textBoxDisplay.Text);

            if (string.IsNullOrEmpty(textBoxDisplay.Text)) return;

            number2 = int.Parse(textBoxDisplay.Text);

            if (choice == "+")
            {
                result = number1 + number2;
            }
            else if (choice == "-")
            {
                result = number1 - number2;
            }
            else if (choice == "x")
            {
                result = number1 * number2;
            }
            else if (choice == "/")
            {
                
                if (number2 != 0) result = number1 / number2;
                else { MessageBox.Show("not divisible by zero"); return; }
            }
            else if (choice == "%")
            {
                result = number1 % number2;
            }

           
            HistoryList.Add(number1.ToString() + " " + choice + " " + number2.ToString() + " = " + result.ToString());

            textBoxDisplay.Text = result.ToString();
        }

        private void silmeLabel_Click(object sender, EventArgs e)
        {
            textBoxDisplay.Text = "";
            number1 = 0;
            number2 = 0;
            result = 0;
            choice = "";
        }

        private void noktaLabel_Click(object sender, EventArgs e)
        {
            if (!textBoxDisplay.Text.Contains(",")) 
            {
                textBoxDisplay.Text = textBoxDisplay.Text + ",";
            }
        }

        private void silLabel_Click(object sender, EventArgs e)
        {
            if (textBoxDisplay.Text.Length > 0)
            {
                textBoxDisplay.Text = textBoxDisplay.Text.Substring(0, textBoxDisplay.Text.Length - 1);
            }
        }

        private void yzdeLabel_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxDisplay.Text))
            {
                double val = double.Parse(textBoxDisplay.Text);
                val = val / 100;
                textBoxDisplay.Text = val.ToString();
            }
        }

        private void artıeksi_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxDisplay.Text))
            {
                double temp = double.Parse(textBoxDisplay.Text);
                temp = temp * -1;
                textBoxDisplay.Text = temp.ToString();
            }
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (textBoxDisplay.Text == "0") textBoxDisplay.Text = "9";
            else textBoxDisplay.Text += "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            textBoxDisplay.Text = textBoxDisplay.Text + btn0.Text;
        }
    }
}
