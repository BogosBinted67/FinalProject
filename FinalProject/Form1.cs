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
    using FinalProject.Classes;

    public partial class Form1 : Form, IFormLoading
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
   
            GoToForm(f2);
        }
        private void button2_Click(object sender, EventArgs e)
        {
   
            GoToForm(f2);
        }
    
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public void GoToForm(Form form)
        {
            if (form is null)
            {
                form = new Form2();
                form.FormClosed += FormClosed;
            }

            form.Show(this);
            this.Hide();
        }
        public void FormClosed(object sender, FormClosedEventArgs e)
        {
            f2 = null;
            Show();
        }
    }

        

    
}
