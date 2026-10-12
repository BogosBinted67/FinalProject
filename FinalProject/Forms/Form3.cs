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
            HideWorker();
            HideShop();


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

        private void shopEnter_Click(object sender, EventArgs e)
        {
            DisplayShop();
            HidePlot();
            HideWorker();
        }


        void DisplayShop()
        {
            shopMenu1.Show();
            shopMenu2.Show();
            shopMenu2.Show();
            shopMenu3.Show();
            shopMenu4.Show();
            shopMenu5.Show();
            shopMenu6.Show();
        }
        void HideShop()
        {
            shopMenu1.Hide();
            shopMenu2.Hide();
            shopMenu3.Hide();
            shopMenu4.Hide();
            shopMenu5.Hide();
            shopMenu6.Hide();
        }
        void HideWorker()
        {
            worker1.Hide();
            worker2.Hide();
            worker3.Hide();
            worker4.Hide();
            worker5.Hide();
            worker6.Hide();
            worker7.Hide();
            worker8.Hide();
        }
        void DisplayWorker()
        {
            worker1.Show();
            worker2.Show();
            worker3.Show();
            worker4.Show();
            worker5.Show();
            worker6.Show();
            worker7.Show();
            worker8.Show();
        }
        void DisplayPlot()
        {
            plot1.Show();
            plot2.Show();
            plot3.Show();
            plot4.Show();
            plot5.Show();
            plot6.Show();
            plot7.Show();
            plot8.Show();
        }
        void HidePlot()
        {
            plot1.Hide();
            plot2.Hide();
            plot3.Hide();
            plot4.Hide();
            plot5.Hide();
            plot6.Hide();
            plot7.Hide();
            plot8.Hide();
        }
        //to do hide labels but only if they haven't been purchased.
    }
}
