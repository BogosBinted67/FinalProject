using System;
using System.Drawing.Image;
using System.Windows.Forms;
public class WorkerCollection
{
	int size = 35;
	int[] collection = new int[size];

	Image workerImage; 



	public static void CreateProfile(Image workerimage)
	{
		PictureBox profile = new PictureBox();

		profile.Image = workerimage;
		profile.Location = (200,200);
	}


}
