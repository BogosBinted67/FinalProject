using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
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
            file1TXTBX.Hide();
            file1BUT.Hide();
            file2TXTBX.Hide();
            file2BUT.Hide();
            file3TXTBX.Hide();
            file3BUT.Hide();

        }

        private void label1_Click(object sender, EventArgs e)
        {
            if (fOne == false)
            {
                file1TXTBX.Show();
                file1BUT.Show();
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
                file2TXTBX.Show();
                file2BUT.Show();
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
                file3TXTBX.Show();
                file3BUT.Show();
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
            file1LBL.Text = file1TXTBX.Text;
            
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
            if (!string.IsNullOrEmpty(file1TXTBX.Text))

            {
                file1TXTBX.Hide();
                file1BUT.Hide();
                GameManager.FileName1 = file1TXTBX.Text;
                //set this for file one and vice versa for the others.
                fOne = true;
                GoToForm3();
            }
            else
            {
                errorLBL.Text = "Filename can't be empty!";
            }
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            file2LBL.Text = file2TXTBX.Text;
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
            if (!string.IsNullOrEmpty(file2TXTBX.Text))

            {
                file2TXTBX.Hide();
                file2BUT.Hide();
                GameManager.FileName2 = file1TXTBX.Text;
                fTwo = true;
                GoToForm3();
            }
            else
            {
                errorLBL.Text = "Filename can't be empty!";
            }
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            file3LBL.Text = file3TXTBX.Text;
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
            if (!string.IsNullOrEmpty(file3TXTBX.Text))

            {
                file3TXTBX.Hide();
                file3BUT.Hide();
                GameManager.FileName3 = file1TXTBX.Text;
                fThree = true;
                GoToForm3();
            }
            else
            {
                errorLBL.Text = "Filename can't be empty!";
            }
        }
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        void LoadData()
        {

        }
    }

}
