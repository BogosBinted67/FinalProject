using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using static System.Windows.Forms.Design.AxImporter;

namespace FinalProject.Forms
{
    public partial class Form3 : Form
    {

        Form1 f1;
        form4 f4;
        int click = 0;
        int sCountdown = 10;//180
        int shopReset = 180; // timer will increment every second
        int saveTime = 5;
        int saveTick = 0;
        int plotCount = 0;
        double revenue = 0;
        int rebirth = 0;
        public double multiplier = 1.0;
        bool completedTutorial = false;
        bool[] plotPurchase = new bool[7];
        bool[] shopPurchased = new bool[6];

        List<Worker> fieldWorkers = new List<Worker>();
        List<Worker> shopWorkers = new List<Worker>();
        
        public Form3()
        {


            InitializeComponent();
            HideWorker();
            CloseShop();
            for (int i = 0; i < 8; i++)
            {
               Worker worker = new Worker(Worker.Type.Default, Worker.Rarity.Common);
               fieldWorkers.Add(worker);
            }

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
            shopTimer.Stop();
            revGen.Stop();
            this.Hide();
        }

        void f4_FormClosed(object sender, FormClosedEventArgs e)
        {
            f4 = null;
            Show();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            shopTimer.Start();
            revGen.Start();

            //set values when the file is loaded in.
        }

        private void shopEnter_Click(object sender, EventArgs e)
        {

            click++;
            Debug.WriteLine("Shop Clicked: " + click);

            if (click == 1)
            {
                OpenShop();
            }
            else if (click > 1)
            {
                CloseShop();
                click = 0;
            }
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
            if (plotPurchase[0] == true)
            {
                worker2.Show();
            }
            if (plotPurchase[1] == true)
            {
                worker3.Show();
            }
            if (plotPurchase[2] == true)
            {
                worker4.Show();
            }
            if (plotPurchase[3] == true)
            {
                worker5.Show();
            }
            if (plotPurchase[4] == true)
            {
                worker6.Show();
            }
            if (plotPurchase[5] == true)
            {
                worker7.Show();
            }
            if (plotPurchase[6] == true)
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
        void HideStatus()
        {
            status1.Hide();
            status2.Hide();
            status3.Hide();
            status4.Hide();
            status5.Hide();
            status6.Hide();
            status7.Hide();
        }
        void DisplayStatus()
        {
            if (plotPurchase[0] == false)
            {
                status1.Show();
            }
            if (plotPurchase[1] == false)
            {
                status2.Show();
            }
            if (plotPurchase[2] == false)
            {
                status3.Show();
            }
            if (plotPurchase[3] == false)
            {
                status4.Show();
            }
            if (plotPurchase[4] == false)
            {
                status5.Show();
            }
            if (plotPurchase[5] == false)
            {
                status6.Show();
            }
            if (plotPurchase[6] == false)
            {
                status7.Show();
            }

        }
        void HidePrice()
        {
            workerPrice1.Hide();
            workerPrice2.Hide();
            workerPrice3.Hide();
            workerPrice4.Hide();
            workerPrice5.Hide();
            workerPrice6.Hide();
        }
        void DisplayPrice()
        {
            workerPrice1.Show();
            workerPrice2.Show();
            workerPrice3.Show();
            workerPrice4.Show();
            workerPrice5.Show();
            workerPrice6.Show();
        }


        void OpenShop()
        {
            DisplayShop();
            HidePlot();
            HideWorker();
            HideStatus();
            DisplayPrice();
        }
        void CloseShop()
        {
            HideShop();
            DisplayPlot();
            DisplayWorker();
            DisplayStatus();
            HidePrice();
        }

        private void shopTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan t = TimeSpan.FromSeconds(sCountdown);
            sCountdown--;
            timerLBL.Text = $"Timer: {t.ToString(@"mm\:ss")}";
            if (sCountdown <= 0)
            {
                Debug.WriteLine("Shop reset!");
                ShopReset();
                sCountdown = 10;//shopReset;
            }
        }

        private void revGen_Tick(object sender, EventArgs e)
        {
            
        }

        private void saveTimer_Tick(object sender, EventArgs e)
        {
            saveTick++;
            if (saveTick == saveTime)
            {
                // save the amount of money generated
                // save what workers are in plots
                // save any powerups you have 
                // save rebirth
                
            }

        }

        void SaveData(int fileID)
        {
            string filePath = Path.Combine(Application.StartupPath, $"file{fileID}.json");
            //string json = JsonSerializer.Serialize(SaveMoney., options);
            //File.WriteAllText(filepath,)
        }

        private void shopMenu1_Click(object sender, EventArgs e)
        {
            shopPurchased[0] = true;
            completedTutorial = true;

        }

        private void shopMenu2_Click(object sender, EventArgs e)
        {
            shopPurchased[1] = true;

        }

        private void shopMenu3_Click(object sender, EventArgs e)
        {
            shopPurchased[2] = true;
        }

        private void shopMenu4_Click(object sender, EventArgs e)
        {
            shopPurchased[3] = true;
        }

        private void shopMenu5_Click(object sender, EventArgs e)
        {
            shopPurchased[4] = true;
        }

        private void shopMenu6_Click(object sender, EventArgs e)
        {
            shopPurchased[5] = true;
            
        }
        void ShopReset()
        {
            if (shopWorkers.Count == 6)
            {
                shopWorkers.Clear();
            }
            for (int i = 0; i < 6; i++)
            {
                Worker shopWorker = new Worker(Worker.Type.Default, Worker.Rarity.Common);
                Shop.RandomizeWorker(shopWorker);
                shopWorkers.Add(shopWorker);
            }
            shopMenu1.Image = shopWorkers[0].WorkerSprite;
            workerPrice1.Text = shopWorkers[0].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            shopMenu2.Image = shopWorkers[1].WorkerSprite;
            workerPrice2.Text = shopWorkers[1].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            shopMenu3.Image = shopWorkers[2].WorkerSprite;
            workerPrice3.Text = shopWorkers[2].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            shopMenu4.Image = shopWorkers[3].WorkerSprite;
            workerPrice4.Text = shopWorkers[3].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            shopMenu5.Image = shopWorkers[4].WorkerSprite;
            workerPrice5.Text = shopWorkers[4].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            shopMenu6.Image = shopWorkers[5].WorkerSprite;
            workerPrice6.Text = shopWorkers[5].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
        }
    }
}








