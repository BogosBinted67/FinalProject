using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalProject.Forms
{
    public partial class Form2 : Form
    {

        Form3 f3;
        bool fOne = false;
        bool fTwo = false;
        bool fThree = false;
        public Form2()
        {
            InitializeComponent();
            textBox1.Hide();
            button1.Hide();
            textBox2.Hide();
            button2.Hide();
            textBox3.Hide();
            button3.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            if (fOne == false)
            {
                textBox1.Show();
                button1.Show();
            }
            else
            {
                GoToForm3();
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {
            if (fTwo == false)
            {
                textBox2.Show();
                button2.Show();
            }
            else
            {
                GoToForm3();
            }

        }

        private void label3_Click(object sender, EventArgs e)
        {
            if (fThree == false)
            {
                textBox3.Show();
                button3.Show();
            }
            else
            {
                GoToForm3();
            }

        }
        void GoToForm3()
        {
            if (f3 is null)
            {
                f3 = new Form3();
                f3.FormClosed += f3_FormClosed;
            }

            f3.Show(this);
            this.Hide();
        }

        void f3_FormClosed(object sender, FormClosedEventArgs e)
        {
            f3 = null;
            Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                button1_Click(this, new EventArgs());
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))

            {
                textBox1.Hide();
                button1.Hide();
                fOne = true;
                GoToForm3();
            }
            else
            {
                label4.Text = "Filename can't be empty!";
            }
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            label2.Text = textBox2.Text;
        }
        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                button2_Click(this, new EventArgs());
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox2.Text))

            {
                textBox2.Hide();
                button2.Hide();
                fTwo = true;
                GoToForm3();
            }
            else
            {
                label4.Text = "Filename can't be empty!";
            }
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            label3.Text = textBox3.Text;
        }
        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                button3_Click(this, new EventArgs());
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox3.Text))

            {
                textBox3.Hide();
                button3.Hide();
                fThree = true;
                GoToForm3();
            }
            else
            {
                label4.Text = "Filename can't be empty!";
            }
        }

        
    }

}
