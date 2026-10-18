using FinalProject.Classes;
using FinalProject.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalProject.Forms
{

    public partial class Form4 : Form, IFormLoading
    {
        Form3 f3;
        int page = Math.Clamp(1, 1, 5);
        int[] book = { 1, 2, 3, 4, 5 };
        Worker[] collection = new Worker[35];
        public Form4()
        {
            InitializeComponent();
            Book(1);
            for (int i = 0; i < 6; i++)
            {
                collection[i] = new Worker((Worker.Type)i, (Worker.Rarity)i);
            }
            for (int i = 7; i < 13; i++)
            {
                collection[i] = new Worker((Worker.Type)i, (Worker.Rarity)i);
            }
            for (int i = 14; i < 20; i++)
            {
                collection[i] = new Worker((Worker.Type)i, (Worker.Rarity)i);
            }
            for (int i = 21; i < 27; i++)
            {
                collection[i] = new Worker((Worker.Type)i, (Worker.Rarity)i);
            }
            for (int i = 28; i < 34; i++)
            {
                collection[i] = new Worker((Worker.Type)i, (Worker.Rarity)i);
            }
        }

        private void form4_Load(object sender, EventArgs e)
        {
            Book(1);
        }

        private void prevBut_Click(object sender, EventArgs e)
        {
            page--;
            Book(page);
            Debug.WriteLine("Book: " + page);


        }

        private void nextBut_Click(object sender, EventArgs e)
        {
            page++;
            Book(page);
        }
        void Book(int index)
        {
            if (index == book[0])
            {
                profile1.Image = Resources.common_default;
                profile2.Image = Resources.common_propeller;
                profile3.Image = Resources.common_farmer;
                profile4.Image = Resources.common_racer;
                profile5.Image = Resources.common_pop;
                profile6.Image = Resources.common_spy;
                profile7.Image = Resources.common_king;
                rarityLBL.Text = "COMMON";

            }
            else if (index == book[1])
            {
                profile1.Image = Resources.uncommon_default;
                profile2.Image = Resources.uncommon_propeller;
                profile3.Image = Resources.uncommon_farmer;
                profile4.Image = Resources.uncommon_racer;
                profile5.Image = Resources.uncommon_pop;
                profile6.Image = Resources.uncommon_spy;
                profile7.Image = Resources.uncommon_king;
                rarityLBL.Text = "UNCOMMON";
            }
            else if (index == book[2])
            {
                profile1.Image = Resources.rare_default;
                profile2.Image = Resources.rare_propeller;
                profile3.Image = Resources.rare_farmer;
                profile4.Image = Resources.rare_racer;
                profile5.Image = Resources.rare_pop;
                profile6.Image = Resources.rare_spy;
                profile7.Image = Resources.rare_king;
                rarityLBL.Text = "RARE";
            }
            else if (index == book[3])
            {
                profile1.Image = Resources.epic_default;
                profile2.Image = Resources.epic_propeller;
                profile3.Image = Resources.epic_farmer;
                profile4.Image = Resources.epic_racer;
                profile5.Image = Resources.epic_pop;
                profile6.Image = Resources.epic_spy;
                profile7.Image = Resources.epic_king;
                rarityLBL.Text = "EPIC";
            }
            else if (index == book[4])
            {
                profile1.Image = Resources.legendary_default;
                profile2.Image = Resources.legendary_propeller;
                profile3.Image = Resources.legendary_farmer;
                profile4.Image = Resources.legendary_racer;
                profile5.Image = Resources.legendary_pop;
                profile6.Image = Resources.legendary_spy;
                profile7.Image = Resources.legendary_king;
                rarityLBL.Text = "LEGENDARY";
            }

            void SetImage(int pro1, int pro2, int pro3, int pro4, int pro5, int pro6, int pro7)
            {
                profile1.Image = collection[pro1].WorkerSprite;
                profile2.Image = collection[pro2].WorkerSprite;
                profile3.Image = collection[pro3].WorkerSprite;
                profile4.Image = collection[pro4].WorkerSprite;
                profile5.Image = collection[pro5].WorkerSprite;
                profile6.Image = collection[pro6].WorkerSprite;
                profile7.Image = collection[pro7].WorkerSprite;
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            GoToForm(f3);
        }

        public void GoToForm(Form form)
        {
            if (form is null)
            {
                form = new Form3();
                form.FormClosed += FormClosed;
            }

            form.Show(this);
            this.Hide();
        }

   
        public void FormClosed(object sender, FormClosedEventArgs e)
        {
            f3 = null;
            Show();
        }
    }
}
