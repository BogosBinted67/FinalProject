using System;
using static System.Drawing.Image;
using System.Windows.Forms;

public class WorkerCollection()
{
	
	public static Control CreateProfile(Image workerimage)
	{
		PictureBox profile = new PictureBox();

		profile.Image = workerimage;
		profile.Location = new Point(200, 200);
		return profile;
	}
}
