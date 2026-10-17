using FinalProject.Properties;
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
        int sCountdown = 5;
        int shopReset = 180; // timer will increment every second
        int saveTime = 5;
        int saveTick = 0;
        int revTick = 0;
        int plotCount = 0;
        double revenue = 5000000;
        int rebirth = 0;
        public double multiplier = 1.0;
        bool completedTutorial = false;
        int tutFlag = 0;
        bool[] plotPurchase = new bool[7];
        bool[] shopPurchased = new bool[6];

        bool[] plotOccupancy = new bool[8];

        List<Worker> fieldWorkers = new List<Worker>();
        List<Worker> shopWorkers = new List<Worker>();
        new Field field = new Field();
        int plotLimit = 1;

        public Form3()
        {


            InitializeComponent();
            errorLBL.Text = string.Empty;
            HideWorker();
            CloseShop();
            TutorialStartup();
            status1.Text = field.PlotPrice[0].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            status2.Text = field.PlotPrice[1].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            status3.Text = field.PlotPrice[2].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            status4.Text = field.PlotPrice[3].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            status5.Text = field.PlotPrice[4].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            status6.Text = field.PlotPrice[5].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            status7.Text = field.PlotPrice[6].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            for (int i = 0; i < shopPurchased.Length; i++)
            {
                shopPurchased[i] = false;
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
            if (completedTutorial == true)
            {
                shopTimer.Start();
            }

            revGen.Start();
            Debug.WriteLine("revGen Start!");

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
            if (completedTutorial == true)
            {
                worker1.Show();
            }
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
            if (completedTutorial == true)
            {
                sCountdown--;
                timerLBL.Text = $"Timer: {t.ToString(@"mm\:ss")}";
                if (sCountdown <= 0)
                {
                    Debug.WriteLine("Shop reset!");
                    ShopReset();
                    sCountdown = shopReset;//shopReset;
                }
            }

        }

        private void revGen_Tick(object sender, EventArgs e)
        {
            revTick++;
            double workerRev = 0;
            if (fieldWorkers.Count > 0)
            {
                foreach (Worker worker in fieldWorkers)
                {
                    workerRev += worker.MoneyProd;
                }
            }
            if (revTick >= 1)
            {
                revenue += (workerRev * multiplier);

                DisplayRevenue(ref revenue);
                revenueLBL.Refresh();
                revTick = 0;
            }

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

            CheckBalance(ref revenue);
            if (completedTutorial == false)
            {

                completedTutorial = true;
                shopWorkers.Clear();
                shopTimer.Start();
            }
            if (shopPurchased[0] == true)
            {
                workerPrice1.Text = "SOLD";
            }


        }

        private void shopMenu2_Click(object sender, EventArgs e)
        {
            if (completedTutorial == true)
            {
                CheckBalance(ref revenue);
                if (shopPurchased[1] == true)
                {
                    workerPrice2.Text = "SOLD";
                }

            }

        }

        private void shopMenu3_Click(object sender, EventArgs e)
        {
            if (completedTutorial == true)
            {
                CheckBalance(ref revenue);
                if (shopPurchased[2] == true)
                {
                    workerPrice3.Text = "SOLD";
                }

            }

        }

        private void shopMenu4_Click(object sender, EventArgs e)
        {
            if (completedTutorial == true)
            {
                CheckBalance(ref revenue);
                if (shopPurchased[3] == true)
                {
                    workerPrice4.Text = "SOLD";
                }

            }

        }

        private void shopMenu5_Click(object sender, EventArgs e)
        {
            if (completedTutorial == true)
            {
                CheckBalance(ref revenue);
                if (shopPurchased[4] == true)
                {
                    workerPrice5.Text = "SOLD";
                }

            }

        }

        private void shopMenu6_Click(object sender, EventArgs e)
        {
            if (completedTutorial == true)
            {
                CheckBalance(ref revenue);
                if (shopPurchased[5] == true)
                {
                    workerPrice6.Text = "SOLD";
                }

            }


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
                shopPurchased[i] = false;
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
            errorLBL.Text = string.Empty;
        }
        void DisplayRevenue(ref double rev)
        {
            revenueLBL.Text = rev.ToString("C", CultureInfo.GetCultureInfo("en-US"));
        }

        void CheckBalance(ref double balance)
        {
            if (shopWorkers != null)
            {

                if (shopPurchased[0] == false && balance >= shopWorkers[0].Cost)
                {
                    shopPurchased[0] = true;
                    Worker worker = new Worker(shopWorkers[0].WorkerType, shopWorkers[0].WorkerRarity); // when purchased the error is being thrown from index because it is fieldWorker.count. Previously it was just the worker
                    fieldWorkers.Add(worker);
                    Debug.WriteLine("Workers: " + fieldWorkers.Count);
                    errorLBL.Text = string.Empty;
                    balance -= shopWorkers[0].Cost;
                    UpdateField(fieldWorkers.Count,  worker);
                    Debug.WriteLine(balance);

                }
                else if (shopPurchased[0] == true)
                {
                    errorLBL.Text = "Worker already Purchased";
                    return;
                }
                else
                {
                    errorLBL.Text = "Insufficient Funds";
                }
                if (completedTutorial == true)
                {
                    if (shopPurchased[1] == false && balance >= shopWorkers[1].Cost)
                    {
                        shopPurchased[1] = true;
                        Worker worker = new Worker(shopWorkers[1].WorkerType, shopWorkers[1].WorkerRarity); // when purchased the error is being thrown from index because it is fieldWorker.count. Previously it was just the worker
                        fieldWorkers.Add(worker);
                        Debug.WriteLine("Workers: " + fieldWorkers.Count);
                        errorLBL.Text = string.Empty;
                        balance -= shopWorkers[1].Cost;
                        UpdateField(fieldWorkers.Count, worker);
                        Debug.WriteLine(balance);
                        return;
                    }
                    else if (shopPurchased[1] == true)
                    {
                        errorLBL.Text = "Worker already Purchased";
                        return;
                    }
                    else
                    {
                        errorLBL.Text = "Insufficient Funds";
                    }

                    if (shopPurchased[2] == false && balance >= shopWorkers[2].Cost)
                    {
                        shopPurchased[2] = true;
                        Worker worker = new Worker(shopWorkers[2].WorkerType, shopWorkers[2].WorkerRarity); // when purchased the error is being thrown from index because it is fieldWorker.count. Previously it was just the worker
                        fieldWorkers.Add(worker);
                        Debug.WriteLine("Workers: " + fieldWorkers.Count);
                        errorLBL.Text = string.Empty;
                        balance -= shopWorkers[2].Cost;
                        UpdateField(fieldWorkers.Count, worker);
                        Debug.WriteLine(balance);
                        return;
                    }
                    else if (shopPurchased[2] == true)
                    {
                        errorLBL.Text = "Worker already Purchased";
                        return;
                    }
                    else
                    {
                        errorLBL.Text = "Insufficient Funds";
                    }
                    if (shopPurchased[3] == false && balance >= shopWorkers[3].Cost)
                    {
                        shopPurchased[3] = true;
                        Worker worker = new Worker(shopWorkers[3].WorkerType, shopWorkers[3].WorkerRarity); // when purchased the error is being thrown from index because it is fieldWorker.count. Previously it was just the worker
                        fieldWorkers.Add(worker);
                        Debug.WriteLine("Workers: " + fieldWorkers.Count);
                        errorLBL.Text = string.Empty;
                        balance -= shopWorkers[3].Cost;
                        UpdateField(fieldWorkers.Count, worker);
                        Debug.WriteLine(balance);
                        return;
                    }
                    else if (shopPurchased[3] == true)
                    {
                        errorLBL.Text = "Worker already Purchased";
                        return;
                    }
                    else
                    {
                        errorLBL.Text = "Insufficient Funds";
                    }
                    if (shopPurchased[4] == false && balance >= shopWorkers[4].Cost)
                    {
                        shopPurchased[4] = true;
                        Worker worker = new Worker(shopWorkers[4].WorkerType, shopWorkers[4].WorkerRarity); // when purchased the error is being thrown from index because it is fieldWorker.count. Previously it was just the worker
                        fieldWorkers.Add(worker);
                        Debug.WriteLine("Workers: " + fieldWorkers.Count);
                        errorLBL.Text = string.Empty;
                        balance -= shopWorkers[4].Cost;
                        UpdateField(fieldWorkers.Count, worker);
                        Debug.WriteLine(balance);
                        return;
                    }
                    else if (shopPurchased[4] == true)
                    {
                        errorLBL.Text = "Worker already Purchased";
                        return;
                    }
                    else
                    {
                        errorLBL.Text = "Insufficient Funds";
                    }
                    if (shopPurchased[5] == false && balance >= shopWorkers[5].Cost)
                    {
                        shopPurchased[5] = true;
                        Worker worker = new Worker(shopWorkers[5].WorkerType, shopWorkers[5].WorkerRarity); // when purchased the error is being thrown from index because it is fieldWorker.count. Previously it was just the worker
                        fieldWorkers.Add(worker);
                        Debug.WriteLine("Workers: " + fieldWorkers.Count);
                        errorLBL.Text = string.Empty;
                        balance -= shopWorkers[5].Cost;
                        UpdateField(fieldWorkers.Count, worker);
                        Debug.WriteLine(balance);
                        return;
                    }
                    else if (shopPurchased[5] == true)
                    {
                        errorLBL.Text = "Worker already Purchased";
                        return;
                    }
                    else
                    {
                        errorLBL.Text = "Insufficient Funds";
                    }
                }


            }
            else if (fieldWorkers.Count >= plotLimit)
            {
                errorLBL.Text = "Full Capacity";
            }

        }
        void TutorialStartup()
        {
            Worker shopWorker = new Worker(Worker.Type.Default, Worker.Rarity.Common);
            shopWorkers.Add(shopWorker);

            shopMenu1.Image = shopWorkers[0].WorkerSprite;
            workerPrice1.Text = shopWorkers[0].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            shopMenu2.Image = null;
            workerPrice2.Text = "SOLD";
            shopMenu3.Image = null;
            workerPrice3.Text = "SOLD";
            shopMenu4.Image = null;
            workerPrice4.Text = "SOLD";
            shopMenu5.Image = null;
            workerPrice5.Text = "SOLD";
            shopMenu6.Image = null;
            workerPrice6.Text = "SOLD";

        }

        void UpdateField(int index, Worker getWorker)
        {
            if (index == 0)
            {
                worker1.Image = getWorker.WorkerSprite;
            }
            else if (index == 1)
            {
                worker2.Image = getWorker.WorkerSprite;
            }
            else if (index == 2)
            {
                worker3.Image = getWorker.WorkerSprite;
            }
            else if (index == 3)
            {
                worker4.Image = getWorker.WorkerSprite;
            }
            else if (index == 4)
            {
                worker5.Image = getWorker.WorkerSprite;
            }
            else if (index == 5)
            {
                worker6.Image = getWorker.WorkerSprite;
            }
            else if (index == 6)
            {
                worker7.Image = getWorker.WorkerSprite;
            }
            else if (index == 7)
            {
                worker8.Image = getWorker.WorkerSprite;
            }
        }

        private void status1_Click(object sender, EventArgs e)
        {
            if (revenue >= field.PlotPrice[0])
            {
                plotPurchase[0] = true;
                DisplayWorker();
                revenue -= field.PlotPrice[0];
                status1.Hide();
                plotLimit++;
            }
            else
            {
                errorLBL.Text = "Insufficient Funds";
            }

        }

        private void status2_Click(object sender, EventArgs e)
        {
            if (revenue >= field.PlotPrice[1])
            {
                plotPurchase[1] = true;
                DisplayWorker();
                revenue -= field.PlotPrice[1];
                status2.Hide();
                plotLimit++;
            }
            else
            {
                errorLBL.Text = "Insufficient Funds";
            }

        }

        private void status3_Click(object sender, EventArgs e)
        {
            if (revenue >= field.PlotPrice[2])
            {
                plotPurchase[2] = true;
                DisplayWorker();
                revenue -= field.PlotPrice[2];
                status3.Hide();
                plotLimit++;
            }
            else
            {
                errorLBL.Text = "Insufficient Funds";
            }
        }

        private void status4_Click(object sender, EventArgs e)
        {
            if (revenue >= field.PlotPrice[3])
            {
                plotPurchase[3] = true;
                DisplayWorker();
                revenue -= field.PlotPrice[3];
                status4.Hide();
                plotLimit++;
            }
            else
            {
                errorLBL.Text = "Insufficient Funds";
            }
        }

        private void status5_Click(object sender, EventArgs e)
        {
            if (revenue >= field.PlotPrice[4])
            {
                plotPurchase[4] = true;
                DisplayWorker();
                revenue -= field.PlotPrice[4];
                status5.Hide();
                plotLimit++;
            }
            else
            {
                errorLBL.Text = "Insufficient Funds";
            }
        }

        private void status6_Click(object sender, EventArgs e)
        {
            if (revenue >= field.PlotPrice[5])
            {
                plotPurchase[5] = true;
                DisplayWorker();
                revenue -= field.PlotPrice[5];
                status6.Hide();
                plotLimit++;
            }
            else
            {
                errorLBL.Text = "Insufficient Funds";
            }
        }

        private void status7_Click(object sender, EventArgs e)
        {
            if (revenue >= field.PlotPrice[6])
            {
                plotPurchase[6] = true;
                DisplayWorker();
                revenue -= field.PlotPrice[6];
                status7.Hide();
                plotLimit++;
            }
            else
            {
                errorLBL.Text = "Insufficient Funds";
            }
        }

    }
}








