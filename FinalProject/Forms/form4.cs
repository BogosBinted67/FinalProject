using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalProject.Forms
{
 
    public partial class form4 : Form
    {
        public form4()
        {
            this.Controls.Add(WorkerCollection.CreateProfile(Properties.Resources.placeholder));
            InitializeComponent();
        }


        
    }
}
