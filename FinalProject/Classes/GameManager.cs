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
        
        public static List<Worker> SaveWorker { get; set; } = [];  // = to the plot of workers

    }
}
