using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalProject.Forms
{

    public partial class Form4 : Form
    {
        int page = 0;
        int[] book = new int[5];
        public Form4()
        {
            this.Controls.Add(WorkerCollection.CreateProfile(Properties.Resources.placeholder));
            InitializeComponent();
        }
        
        private void form4_Load(object sender, EventArgs e)
        {

        }

        private void prevBut_Click(object sender, EventArgs e)
        {
            page--;
        }

        private void nextBut_Click(object sender, EventArgs e)
        {
            page++;
        }
    }
}
