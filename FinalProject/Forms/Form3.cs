using FinalProject.Classes;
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
    public partial class Form3 : Form, IFormLoading
    {

        Form1 f1;
        Form4 f4;
        bool goTO4 = false;
        int shopClick = 0;
        int wClick1 = 0;
        int wClick2 = 0;
        int wClick3 = 0;
        int wClick4 = 0;
        int wClick5 = 0;
        int wClick6 = 0;
        int wClick7 = 0;
        int wClick8 = 0;
        int sCountdown = 5;
        int shopReset = 180; // timer will increment every second
        int saveTime = 5;
        int saveTick = 0;
        int revTick = 0;
        int errorTick = 0;
        int errorReset = 10;
        int plotLimit = 1; // save
        double revenue = 5000000; // save
        int rebirth = 0; // save
        double rGoal = 100; //1000000000;
        public double multiplier = 1.0; // save
        bool completedTutorial = false; //save
        bool[] plotPurchase = new bool[7]; //save
        bool[] shopPurchased = new bool[6];

        List<Worker> fieldWorkers = new List<Worker>(); // save
        List<Worker> shopWorkers = new List<Worker>();
        Field field = new Field();

        #region SWAP_FUNCTION
        int currentWorker = 0;
        int targetWorker = 0;
        bool swap = false;
        bool targetWorkerSet = false;
        #endregion
        public Form3()
        {
            InitializeComponent();

        }

        Save saveGame = new Save();

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                GoToForm(f1);
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                Application.Exit();
            }
        }
        public void GoToForm(Form form)
        {
            if (form is null)
            {
                if (goTO4 == true)
                {
                    form = new Form4();
                }
                else
                {
                    form = new Form1();
                }

                form.FormClosed += FormClosed;
            }

            form.Show(this);
            this.Hide();
        }
        public void FormClosed(object sender, FormClosedEventArgs e)
        {

            if (goTO4 == true)
            {
                f4 = null;
                goTO4 = false;
            }
            else
            {
                f1 = null;
            }
            Show();
        }


        private void label8_Click(object sender, EventArgs e)
        {
            goTO4 = true;
            GoToForm(f4);
            shopTimer.Stop();
            revGen.Stop();
        }


        private void Form3_Load(object sender, EventArgs e)
        {
            GameManager.SaveWorker = new List<Worker>(fieldWorkers);
            GameManager.SaveMoney = revenue;
            GameManager.SavePlotLimit = plotLimit;
            GameManager.SaveRebirth = rebirth;
            GameManager.SaveRebirthGoal = rGoal;
            GameManager.SaveMultiplier = multiplier;
            GameManager.SaveCompletedTutorial = completedTutorial;
            for (int i = 0; i < plotPurchase.Length; i++)
            {
                GameManager.SavePlotPurchase[i] = plotPurchase[i];
            }


            RunTimeSet();

            saveTimer.Start();
            errorLBL.Text = string.Empty;
            HideWorker();
            CloseShop();
            TutorialStartup();
            DisplayPlotPrice();
            ResetPurchase();
            HideWorkerOptions();
            DisplayWorker();
            DisplayRebirth();
            if (completedTutorial == true)
            {
                shopTimer.Start();
                notification.Hide();
            }
            revGen.Start();


            //set values when the file is loaded in.


            //Debug.WriteLine("revGen Start!");

        }
        private void saveTimer_Tick(object sender, EventArgs e)
        {
            saveTick++;
            if (saveTick >= saveTime)
            {
                RunTimeSave();
                FileSave();
                saveTick = 0;
            }

        }
        void RunTimeSet()
        {
            fieldWorkers = GameManager.SaveWorker;
            LoadWorkerSprite(fieldWorkers);
            revenue = GameManager.SaveMoney;
            plotLimit = GameManager.SavePlotLimit;
            rebirth = GameManager.SaveRebirth;
            rGoal = GameManager.SaveRebirthGoal;
            multiplier = GameManager.SaveMultiplier;
            completedTutorial = GameManager.SaveCompletedTutorial;
            for (int i = 0; i < plotPurchase.Length; i++)
            {

                plotPurchase[i] = GameManager.SavePlotPurchase[i];

            }

        }
        void RunTimeSave()
        {
            GameManager.SaveWorker = new List<Worker>(fieldWorkers);
            GameManager.SaveMoney = revenue;
            GameManager.SavePlotLimit = plotLimit;
            GameManager.SaveRebirth = rebirth;
            GameManager.SaveRebirthGoal = rGoal;
            GameManager.SaveMultiplier = multiplier;
            GameManager.SaveCompletedTutorial = completedTutorial;
            for (int i = 0; i < plotPurchase.Length; i++)
            {
                GameManager.SavePlotPurchase[i] = plotPurchase[i];
            }
        }
        void FileSave()
        {
            saveGame.SaveWorker = new List<Worker>(fieldWorkers);
            saveGame.SaveMoney = revenue;
            saveGame.SavePlotLimit = plotLimit;
            saveGame.SaveRebirth = rebirth;
            saveGame.SaveRebirthGoal = rGoal;
            saveGame.SaveMultiplier = multiplier;
            saveGame.SaveCompletedTutorial = completedTutorial;
            for (int i = 0; i < plotPurchase.Length; i++)
            {
                saveGame.SavePlotPurchase[i] = plotPurchase[i];
            }
            if (GameManager.file1 == true)
            {
                SaveData(1);
            }
            else if (GameManager.file2 == true)
            {
                SaveData(2);
            }
            else if (GameManager.file3 == true)
            {
                SaveData(3);
            }



        }
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        void SaveData(int fileID)
        {


            string fileName = $"file{fileID}.json";
            string filePath = Path.Combine(Application.StartupPath, fileName);


            string jsonString = JsonSerializer.Serialize(saveGame, options);
            File.WriteAllText(filePath, jsonString);
        }
        private void shopEnter_Click(object sender, EventArgs e)
        {

            shopClick++;
            Debug.WriteLine("Shop Clicked: " + shopClick);

            if (shopClick == 1)
            {
                OpenShop();
            }
            else if (shopClick > 1)
            {
                CloseShop();
                shopClick = 0;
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
        void DisplayPlotPrice()
        {
            status1.Text = field.PlotPrice[0].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            status2.Text = field.PlotPrice[1].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            status3.Text = field.PlotPrice[2].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            status4.Text = field.PlotPrice[3].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            status5.Text = field.PlotPrice[4].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            status6.Text = field.PlotPrice[5].ToString("C", CultureInfo.GetCultureInfo("en-US"));
            status7.Text = field.PlotPrice[6].ToString("C", CultureInfo.GetCultureInfo("en-US"));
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
        void DisplayPrice()
        {
            workerPrice1.Show();
            workerPrice2.Show();
            workerPrice3.Show();
            workerPrice4.Show();
            workerPrice5.Show();
            workerPrice6.Show();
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
        void OpenShop()
        {
            DisplayShop();
            HidePlot();
            HideWorker();
            HideStatus();
            DisplayPrice();
            HideWorkerOptions();
            HideRebirth();
        }
        void CloseShop()
        {
            HideShop();
            DisplayPlot();
            DisplayWorker();
            DisplayStatus();
            HidePrice();
            DisplayRebirth();
        }
        void HideWorkerOptions()
        {
            swapLBL1.Hide();
            sellLBL1.Hide();
            swapLBL2.Hide();
            sellLBL2.Hide();
            swapLBL3.Hide();
            sellLBL3.Hide();
            swapLBL4.Hide();
            sellLBL4.Hide();
            swapLBL5.Hide();
            sellLBL5.Hide();
            swapLBL6.Hide();
            sellLBL6.Hide();
            swapLBL7.Hide();
            sellLBL7.Hide();
            swapLBL8.Hide();
            sellLBL8.Hide();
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
                completedTutorial = true;
                sCountdown = shopReset;//shopReset;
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
                RebirthAvailable();
                revTick = 0;
            }

        }



        private void shopMenu1_Click(object sender, EventArgs e)
        {
            int totalWorkers = fieldWorkers.Count;
            CheckBalance(ref revenue, ref totalWorkers, 0);
            if (completedTutorial == false)
            {
                shopWorkers.Clear();
                shopTimer.Start();
            }
            if (shopPurchased[0] == true)
            {
                workerPrice1.Text = "SOLD";
                workerPrice1.ForeColor = Color.Red;
            }


        }

        private void shopMenu2_Click(object sender, EventArgs e)
        {
            int totalWorkers = fieldWorkers.Count;
            if (completedTutorial == true)
            {
                CheckBalance(ref revenue, ref totalWorkers, 1);
                if (shopPurchased[1] == true)
                {
                    workerPrice2.Text = "SOLD";
                    workerPrice2.ForeColor = Color.Red;
                }

            }

        }

        private void shopMenu3_Click(object sender, EventArgs e)
        {
            int totalWorkers = fieldWorkers.Count;
            if (completedTutorial == true)
            {
                CheckBalance(ref revenue, ref totalWorkers, 2);
                if (shopPurchased[2] == true)
                {
                    workerPrice3.Text = "SOLD";
                    workerPrice3.ForeColor = Color.Red;
                }

            }

        }

        private void shopMenu4_Click(object sender, EventArgs e)
        {
            int totalWorkers = fieldWorkers.Count;
            if (completedTutorial == true)
            {
                CheckBalance(ref revenue, ref totalWorkers, 3);
                if (shopPurchased[3] == true)
                {
                    workerPrice4.Text = "SOLD";
                    workerPrice4.ForeColor = Color.Red;
                }

            }

        }

        private void shopMenu5_Click(object sender, EventArgs e)
        {
            int totalWorkers = fieldWorkers.Count;
            if (completedTutorial == true)
            {
                CheckBalance(ref revenue, ref totalWorkers, 4);
                if (shopPurchased[4] == true)
                {
                    workerPrice5.Text = "SOLD";
                    workerPrice5.ForeColor = Color.Red;
                }

            }

        }

        private void shopMenu6_Click(object sender, EventArgs e)
        {
            int totalWorkers = fieldWorkers.Count;
            if (completedTutorial == true)
            {
                CheckBalance(ref revenue, ref totalWorkers, 5);
                if (shopPurchased[5] == true)
                {
                    workerPrice6.Text = "SOLD";
                    workerPrice6.ForeColor = Color.Red;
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

            }
            ResetPurchase();
            notification.Hide();
            shopMenu1.Image = shopWorkers[0].WorkerSprite;
            workerPrice1.Text = shopWorkers[0].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            workerPrice1.ForeColor = Color.Black;

            shopMenu2.Image = shopWorkers[1].WorkerSprite;
            workerPrice2.Text = shopWorkers[1].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            workerPrice2.ForeColor = Color.Black;

            shopMenu3.Image = shopWorkers[2].WorkerSprite;
            workerPrice3.Text = shopWorkers[2].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            workerPrice3.ForeColor = Color.Black;

            shopMenu4.Image = shopWorkers[3].WorkerSprite;
            workerPrice4.Text = shopWorkers[3].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            workerPrice4.ForeColor = Color.Black;

            shopMenu5.Image = shopWorkers[4].WorkerSprite;
            workerPrice5.Text = shopWorkers[4].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            workerPrice5.ForeColor = Color.Black;

            shopMenu6.Image = shopWorkers[5].WorkerSprite;
            workerPrice6.Text = shopWorkers[5].Cost.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            workerPrice6.ForeColor = Color.Black;
        }
        void DisplayRevenue(ref double rev)
        {

            if (multiplier > 1)
            {
                revenueLBL.Text = rev.ToString("C", CultureInfo.GetCultureInfo("en-US")) + " x" + multiplier.ToString("F1");
            }
            else
            {
                revenueLBL.Text = rev.ToString("C", CultureInfo.GetCultureInfo("en-US"));
            }
        }
        void DisplayRebirth()
        {
            rebirthLabel.Show();
            rebirthLabel.Text = $"Rebirth: " + rGoal.ToString("C", CultureInfo.GetCultureInfo("en-US"));
        }
        void HideRebirth()
        {
            rebirthLabel.Hide();
        }
        void RebirthAvailable()
        {
            if (revenue >= rebirth)
            {
                rebirthLabel.ForeColor = Color.Green;
            }
        }

        void CheckBalance(ref double balance, ref int workerIndex, int shopIndex)
        {
            if (shopWorkers != null)
            {
                //worker index will update everytime a worker gets purchased and gets added to the worker list.
                // the workers in the shop will always be a fix size
                if (shopPurchased[shopIndex] == false) // worker purchased is 6 but it keeps going over
                {
                    if (balance >= shopWorkers[shopIndex].Cost)
                    {
                        if (workerIndex + 1 <= plotLimit) // worker index starts at 0
                        {
                            shopPurchased[shopIndex] = true;
                            Debug.WriteLine("ShopIndex: " + shopPurchased[shopIndex]);
                            Worker worker = new Worker(shopWorkers[shopIndex].WorkerType, shopWorkers[shopIndex].WorkerRarity); // when purchased the error is being thrown from index because it is fieldWorker.count. Previously it was just the worker
                            fieldWorkers.Add(worker);
                            int work = workerIndex + 1;
                            Debug.WriteLine("Workers: " + work);
                            balance -= shopWorkers[shopIndex].Cost;
                            SetWorkerSprite(workerIndex, worker);
                            Debug.WriteLine(balance);
                        }
                        else
                        {
                            DisplayError("Full Capacity");
                        }

                    }
                    else
                    {
                        DisplayError("Insufficient Funds");
                    }

                }
                else
                {
                    DisplayError("Worker already\nPurchased");
                }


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
            workerPrice2.ForeColor = Color.Red;

            shopMenu3.Image = null;
            workerPrice3.Text = "SOLD";
            workerPrice3.ForeColor = Color.Red;

            shopMenu4.Image = null;
            workerPrice4.Text = "SOLD";
            workerPrice4.ForeColor = Color.Red;

            shopMenu5.Image = null;
            workerPrice5.Text = "SOLD";
            workerPrice5.ForeColor = Color.Red;

            shopMenu6.Image = null;
            workerPrice6.Text = "SOLD";
            workerPrice6.ForeColor = Color.Red;

        }
        void SetWorkerSprite(int index, Worker getWorker)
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
        void LoadWorkerSprite(List<Worker> getWorker)
        {
            for (int i = 0; i < getWorker.Count; i++)
            {
                if (i == 0)
                {
                    worker1.Image = getWorker[i].WorkerSprite;
                }
                else if (i == 1)
                {
                    worker2.Image = getWorker[i].WorkerSprite;
                }
                else if (i == 2)
                {
                    worker3.Image = getWorker[i].WorkerSprite;
                }
                else if (i == 3)
                {
                    worker4.Image = getWorker[i].WorkerSprite;
                }
                else if (i == 4)
                {
                    worker5.Image = getWorker[i].WorkerSprite;
                }
                else if (i == 5)
                {
                    worker6.Image = getWorker[i].WorkerSprite;
                }
                else if (i == 6)
                {
                    worker7.Image = getWorker[i].WorkerSprite;
                }
                else if (i == 7)
                {
                    worker8.Image = getWorker[i].WorkerSprite;
                }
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
                DisplayError("Insufficient Funds");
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
                DisplayError("Insufficient Funds");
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
                DisplayError("Insufficient Funds");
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
                DisplayError("Insufficient Funds");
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
                DisplayError("Insufficient Funds");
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
                DisplayError("Insufficient Funds");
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

                DisplayError("Insufficient Funds");
            }
        }

        void ResetPurchase()
        {
            for (int i = 0; i < shopPurchased.Length; i++)
            {
                shopPurchased[i] = false;
            }
        }

        private void errorDecay_Tick(object sender, EventArgs e)
        {
            errorTick++;
            if (errorTick >= errorReset)
            {
                errorLBL.Text = string.Empty;
                errorTick = 0;
                errorDecay.Stop();
            }
        }
        void DisplayError(string message)
        {
            errorLBL.Text = message;
            errorLBL.ForeColor = Color.Red;
            errorDecay.Start();
        }

        private void worker1_Click(object sender, EventArgs e)
        {
            if (swap == false)
            {
                Debug.WriteLine("Options 1 open");
                wClick1++;
                if (wClick1 == 1)
                {
                    //swapLBL1.Show();
                    //sellLBL1.Show();
                }
                else if (wClick1 > 1)
                {
                    swapLBL1.Hide();
                    sellLBL1.Hide();
                    wClick1 = 0;
                }
            }
            else
            {
                targetWorker = 0;
                targetWorkerSet = true;


            }


        }

        private void worker2_Click(object sender, EventArgs e)
        {
            if (swap == false)
            {
                wClick2++;
                if (wClick2 == 1)
                {
                    //swapLBL2.Show();
                    // sellLBL2.Show();
                }
                else if (wClick2 > 1)
                {
                    swapLBL2.Hide();
                    sellLBL2.Hide();
                    wClick2 = 0;
                }
            }
            else
            {
                targetWorker = 1;
                Debug.WriteLine("Target Set!");
                Field.Swap(ref fieldWorkers, 0, 1);
                Debug.WriteLine("Swapped!");
                Debug.WriteLine($"{fieldWorkers[0].WorkerType} {fieldWorkers[0].WorkerRarity},{fieldWorkers[1].WorkerType}  {fieldWorkers[1].WorkerRarity}");
                HideWorkerOptions();
                swap = false;
            }

        }

        private void worker3_Click(object sender, EventArgs e)
        {
            if (swap == false)
            {
                wClick3++;
                if (wClick3 == 1)
                {
                    //swapLBL3.Show();
                    //sellLBL3.Show();
                }
                else if (wClick3 > 1)
                {
                    swapLBL3.Hide();
                    sellLBL3.Hide();
                    wClick3 = 0;
                }
            }
            else
            {
                targetWorker = 2;
                targetWorkerSet = true;
            }

        }

        private void worker4_Click(object sender, EventArgs e)
        {
            if (swap == false)
            {
                wClick4++;
                if (wClick4 == 1)
                {
                    //swapLBL4.Show();
                    //sellLBL4.Show();
                }
                else if (wClick4 > 1)
                {
                    swapLBL4.Hide();
                    sellLBL4.Hide();
                    wClick4 = 0;
                }
            }
            else
            {
                targetWorker = 3;
                targetWorkerSet = true;
            }

        }

        private void worker5_Click(object sender, EventArgs e)
        {
            if (swap == false)
            {
                wClick5++;
                if (wClick5 == 1)
                {
                    //swapLBL5.Show();
                    //sellLBL5.Show();
                }
                else if (wClick5 > 1)
                {
                    // swapLBL5.Hide();
                    sellLBL5.Hide();
                    wClick5 = 0;
                }
            }
            else
            {
                targetWorker = 4;
                targetWorkerSet = true;
            }

        }

        private void worker6_Click(object sender, EventArgs e)
        {
            if (swap == false)
            {
                wClick6++;
                if (wClick6 == 1)
                {
                    // swapLBL6.Show();
                    //sellLBL6.Show();
                    targetWorker = 5;
                }
                else if (wClick6 > 1)
                {
                    swapLBL6.Hide();
                    sellLBL6.Hide();
                    wClick6 = 0;
                }
            }
            else
            {
                targetWorker = 5;
                targetWorkerSet = true;
            }

        }

        private void worker7_Click(object sender, EventArgs e)
        {
            wClick7++;
            if (swap == false)
            {
                if (wClick7 == 1)
                {
                    //swapLBL7.Show();
                    //sellLBL7.Show();
                    targetWorker = 6;
                }
                else if (wClick7 > 1)
                {
                    swapLBL7.Hide();
                    sellLBL7.Hide();
                    wClick7 = 0;
                }
            }
            else
            {
                targetWorker = 6;
                targetWorkerSet = true;
            }

        }

        private void worker8_Click(object sender, EventArgs e)
        {
            wClick8++;
            if (swap == false)
            {
                if (wClick8 == 1)
                {
                    //swapLBL8.Show();
                    //sellLBL8.Show();
                    targetWorker = 7;
                }
                else if (wClick8 > 1)
                {
                    swapLBL8.Hide();
                    sellLBL8.Hide();
                    wClick8 = 0;
                }
            }
            else
            {
                targetWorker = 7;
                targetWorkerSet = true;
            }

        }

        private void swapLBL1_Click(object sender, EventArgs e)
        {
            currentWorker = 0;
            swap = true;
            Debug.WriteLine("Swap Worker count: " + fieldWorkers.Count);

        }

        private void swapLBL2_Click(object sender, EventArgs e)
        {
            currentWorker = 1;
            swap = true;
            if (targetWorkerSet == true)
            {
                Field.Swap(ref fieldWorkers, currentWorker, targetWorker);
            }
        }

        private void swapLBL3_Click(object sender, EventArgs e)
        {
            currentWorker = 2;
            swap = true;
            if (targetWorkerSet == true)
            {
                Field.Swap(ref fieldWorkers, currentWorker, targetWorker);
            }
        }

        private void swapLBL4_Click(object sender, EventArgs e)
        {
            currentWorker = 3;
            swap = true;
            if (targetWorkerSet == true)
            {
                Field.Swap(ref fieldWorkers, currentWorker, targetWorker);
            }
        }

        private void swapLBL5_Click(object sender, EventArgs e)
        {
            currentWorker = 4;
            swap = true;
            if (targetWorkerSet == true)
            {
                Field.Swap(ref fieldWorkers, currentWorker, targetWorker);
            }
        }

        private void swapLBL6_Click(object sender, EventArgs e)
        {
            currentWorker = 5;
            swap = true;
            if (targetWorkerSet == true)
            {
                Field.Swap(ref fieldWorkers, currentWorker, targetWorker);
            }
        }

        private void swapLBL7_Click(object sender, EventArgs e)
        {
            currentWorker = 6;
            swap = true;
            if (targetWorkerSet == true)
            {
                Field.Swap(ref fieldWorkers, currentWorker, targetWorker);
            }
        }

        private void swapLBL8_Click(object sender, EventArgs e)
        {
            currentWorker = 7;
            swap = true;
            if (targetWorkerSet == true)
            {
                Field.Swap(ref fieldWorkers, currentWorker, targetWorker);
            }
        }

        private void sellLBL1_Click(object sender, EventArgs e)
        {
            if (fieldWorkers.Count != 0)
            {
                fieldWorkers.RemoveAt(0);
                revenue += fieldWorkers[0].SellValue;
                worker1.Image = null;
            }

        }

        private void sellLBL2_Click(object sender, EventArgs e)
        {
            if (fieldWorkers.Count != 0)
            {
                fieldWorkers.RemoveAt(1);
                revenue += fieldWorkers[1].SellValue;
                worker2.Image = null;
            }
        }

        private void sellLBL3_Click(object sender, EventArgs e)
        {
            if (fieldWorkers.Count != 0)
            {
                fieldWorkers.RemoveAt(2);
                revenue += fieldWorkers[2].SellValue;
                worker3.Image = null;
            }
        }

        private void sellLBL4_Click(object sender, EventArgs e)
        {
            if (fieldWorkers.Count != 0)
            {
                fieldWorkers.RemoveAt(3);
                revenue += fieldWorkers[3].SellValue;
                worker4.Image = null;
            }
        }

        private void sellLBL5_Click(object sender, EventArgs e)
        {
            if (fieldWorkers.Count != 0)
            {
                fieldWorkers.RemoveAt(4);
                revenue += fieldWorkers[4].SellValue;
                worker5.Image = null;
            }
        }

        private void sellLBL6_Click(object sender, EventArgs e)
        {
            if (fieldWorkers.Count != 0)
            {
                fieldWorkers.RemoveAt(5);
                revenue += fieldWorkers[5].SellValue;
                worker6.Image = null;
            }
        }

        private void sellLBL7_Click(object sender, EventArgs e)
        {
            if (fieldWorkers.Count != 0)
            {
                fieldWorkers.RemoveAt(6);
                revenue += fieldWorkers[6].SellValue;
                worker7.Image = null;
            }
        }

        private void sellLBL8_Click(object sender, EventArgs e)
        {
            if (fieldWorkers.Count != 0)
            {
                fieldWorkers.RemoveAt(7);
                revenue += fieldWorkers[7].SellValue;
                worker8.Image = null;
            }
        }

        private void rebirthLabel_Click(object sender, EventArgs e)
        {
            if (revenue >= rebirth)
            {
                fieldWorkers.Clear();
                Worker rebirthWorker = new Worker(Worker.Type.Default, Worker.Rarity.Common);
                worker1.Image = rebirthWorker.WorkerSprite;
                fieldWorkers.Add(rebirthWorker);
                Debug.WriteLine("RebirthWorker: " + fieldWorkers.Count);
                worker2.Image = null;
                worker3.Image = null;
                worker4.Image = null;
                worker5.Image = null;
                worker6.Image = null;
                worker7.Image = null;
                worker8.Image = null;
                rebirthLabel.ForeColor = Color.Black;
                rebirth++;
                rGoal = (rGoal * rebirth) * 1.2;
                double rMult = rGoal * 0.2;
                multiplier += rMult;
                revenue = 0;
                DisplayRebirth();

            }
        }
    }
}








