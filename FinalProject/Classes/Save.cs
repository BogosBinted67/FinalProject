using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject.Classes
{
    public class Save
    {
        public  string FileName1 { get; set; }
        public string FileName2 { get; set; }
        public string FileName3 { get; set; }
        public double SaveMoney { get; set; } = 200; // = revenue
        public  double SaveMultiplier { get; set; }
        public  int SaveRebirth { get; set; }
        public  double SaveRebirthGoal { get; set; }
        public  int SavePlotLimit { get; set; }
        public bool[] SavePlotPurchase { get; set; } = new bool[7];
        public bool SaveCompletedTutorial { get; set; }
        public  List<Worker> SaveWorker { get; set; } = [];  // = to the plot of workers

    }
}
