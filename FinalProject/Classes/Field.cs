using System;
using static System.Drawing.Image;
using System.Windows.Forms;
using FinalProject;
using System.Diagnostics;
public class Field
{
	static double price1 = 20000.0;
    static double price2 = 40000.0;
    static double price3 = 60000.0;
    static double price4 = 80000.0;
    static double price5 = 100000.0;
    static double price6 = 120000.0;
    static double price7 = 140000.0;
    double[] plotPrice = { price1 , price2, price3, price4, price5, price6, price7 };

	public double[] PlotPrice
    {
        get { return plotPrice; }
    }

    public static void Swap( ref List<Worker> plot, int currentWorker, int targetWorker)
    {
        //(plot[currentWorker], plot[TargetWorker]) = (plot[currentWorker], plot[TargetWorker]);
        Debug.WriteLine("Plot List: "+ plot.Count);
        plot.RemoveAt(currentWorker);
        plot.RemoveAt(targetWorker);
        Worker curentSwapWorker = new Worker(plot[currentWorker].WorkerType, plot[currentWorker].WorkerRarity);
        Worker targetSwapWorker = new Worker(plot[targetWorker].WorkerType, plot[targetWorker].WorkerRarity);
        plot.Insert(targetWorker, curentSwapWorker);
        plot.Insert(currentWorker,targetSwapWorker);
    }


}
