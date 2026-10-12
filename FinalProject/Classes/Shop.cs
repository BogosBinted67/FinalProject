using FinalProject;
using System;
using System.Windows.Forms;
using static System.Drawing.Image;

public class Shop
{

	
	// TODO: Fix the shop grid its displaying only 4 items vertically.
	public static Control[] DrawShop(Image workerimage)
	{
        int size = 6;
        
	    PictureBox[] shopGrid = new PictureBox[size]; 

        for (int x = 0; x < 3; x++)
        {
            shopGrid[x] = new PictureBox();
            shopGrid[x].Image = workerimage;
            shopGrid[x].Location = new Point(200, 200 + (x * 100)) ;
            for (int y = 3; y < 6; y++)
            {
                shopGrid[y] = new PictureBox();
                shopGrid[y].Image = workerimage;
                shopGrid[y].Location = new Point(200, -200 + (y * 100)) ;
            }
        }

        return shopGrid;
    }
    public static void PurchaseWorker(Worker purchasedWorker, Worker getPurchaseWorker)
    {

    }
}
