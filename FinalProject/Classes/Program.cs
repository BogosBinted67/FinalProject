namespace FinalProject
{
    using System;
    using static System.Diagnostics.Debug;
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            Worker pop = new Worker(Worker.Type.Pop, Worker.Rarity.Legendary);

            
            WriteLine("Type: " + pop.WorkerType);
            WriteLine("Type: " + pop.WorkerRarity);
            WriteLine("Money: "+ pop.MoneyProd);
            WriteLine("Sell: " + pop.SellValue);
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());




        }
    }
}