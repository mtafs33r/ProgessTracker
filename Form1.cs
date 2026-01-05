using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace GPA_Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            int marks;
            int credithours = Convert.ToInt32(comboBox1.Text);
            bool flag = int.TryParse(textBox3.Text, out marks);
            if (flag == true) { 
                if(credithours == 1)
                {
                    if(marks >= 16 && marks <= 20)
                    {
                        textBox1.Text = "4.0";
                        textBox2.Text = "A";
                    }
                    else if(marks == 15)
                    {
                        textBox1.Text = "3.7";
                        textBox2.Text = "B";
                    }
                    else if(marks == 14) {
                        textBox1.Text = "3.3";
                        textBox2.Text = "B";
                    }
                    else if(marks == 13) 
                    {
                        textBox1.Text = "3.0";
                        textBox2.Text = "B";
                    }
                    else if (marks == 12)
                    {
                        textBox1.Text = "2.70";
                        textBox2.Text = "C";
                    }
                    else if (marks == 11)
                    {
                        textBox1.Text = "2.30";
                        textBox2.Text = "C";
                    }
                    else if (marks == 10)
                    {
                        textBox1.Text = "2.0";
                        textBox2.Text = "C";
                    }
                    else if (marks == 9)
                    {
                        textBox1.Text = "1.50";
                        textBox2.Text = "D";
                    }
                    else if (marks == 8)
                    {
                        textBox1.Text = "1.0";
                        textBox2.Text = "D";
                    }
                    else
                    {
                        textBox1.Text = "0.0";
                        textBox2.Text = "F";
                    }
                }
                else if(credithours == 2)
                {

                }
                else if (credithours == 3)
                {

                }
                else if (credithours == 4)
                {

                }
                else if (credithours == 5)
                {

                }
            }
        }
    }
}
