namespace FinalProject
{
    using FinalProject.Forms;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Text;
    using System.Windows.Forms;
    using System.Diagnostics;

    public partial class Form1 : Form
    {
        Form2 f2;
        public Form1()
        {


            //Worker pop = new Worker(Worker.Type.Pop, Worker.Rarity.Epic);
            InitializeComponent();
            //this.Controls.Add(WorkerCollection.CreateProfile(pop.WorkerSprite));
            //Debug.WriteLine("Type: " + pop.WorkerType);
            //Debug.WriteLine("Type: " + pop.WorkerRarity);
            //Debug.WriteLine("Money: " + pop.MoneyProd);
           // Debug.WriteLine("Sell: " + pop.SellValue);
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (f2 is null)
            {
                f2 = new Form2();
                f2.FormClosed += f2_FormClosed;
            }

            f2.Show(this);
            this.Hide();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (f2 is null)
            {
                f2 = new Form2();
                f2.FormClosed += f2_FormClosed;
            }

            f2.Show(this);
            this.Hide();
        }
        void f2_FormClosed(object sender, FormClosedEventArgs e)
        {
            f2 = null;
            Show();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
