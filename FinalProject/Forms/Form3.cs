using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalProject.Forms
{
    public partial class Form3 : Form
    {

        Form1 f1;
        form4 f4;
        public Form3()
        {
            Worker[] fieldWorkers = new Worker[8];
            Worker getStoreWork = new Worker(Worker.Type.Default, Worker.Rarity.Common);
           
            InitializeComponent();
            worker1.Hide();
            worker2.Hide();
            worker3.Hide();
            worker4.Hide();
            worker5.Hide();
            worker6.Hide();
            worker7.Hide();
            worker8.Hide();



        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                if (f1 is null)
                {
                    f1 = new Form1();
                    //f1.FormClosed += f1_FormClosed;
                }

                f1.Show(this);
                this.Hide();
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                Application.Exit();
            }
        }
        void f1_FormClosed(object sender, FormClosedEventArgs e)
        {
            f1 = null;
            Show();
        }
        // land plots
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }
        // end of plots

        private void label8_Click(object sender, EventArgs e)
        {
            if (f4 is null)
            {
                f4 = new form4();
                f4.FormClosed += f4_FormClosed;
            }

            f4.Show(this);
            this.Hide();
        }

        void f4_FormClosed(object sender, FormClosedEventArgs e)
        {
            f4 = null;
            Show();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

    }
}
