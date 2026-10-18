using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.Json;
using System.Security.Policy;
namespace FinalProject
{
    public class GameManager
    {

        public static string FileName1 { get; set; }
        public static string FileName2 { get; set; }
        public static string FileName3 { get; set; }
        public static double SaveMoney { get; set; } // = revenue
        public static double SaveMultiplier { get; set; }
        public static int SaveRebirth { get; set; }
        public static double SaveRebirthGoal { get; set; }
        public static int SavePlotLimit { get; set; }
        public static bool[] SavePlotPurchase { get; set; } = new bool[7];
        public static bool SaveCompletedTutorial { get; set; }
        public static List<Worker> SaveWorker { get; set; } = [];  // = to the plot of workers


        public static bool file1;
        public static bool file2;
        public static bool file3;



    }
}
