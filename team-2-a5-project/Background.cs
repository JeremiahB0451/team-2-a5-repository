namespace MohawkGame2D;

public class Background
{
    private int cloudX = 40;
    private int secondCloudX = 250;

    public void DrawCloud()
    {
        Color previousFill = Draw.FillColor;
        float previousLineSize = Draw.LineSize;

        Draw.FillColor = Color.White;
        Draw.LineSize = 0;
        Draw.LineSize = 0;

        // Draw the grass
        Draw.FillColor = Color.Green;
        Draw.Rectangle(0, Window.Height - 60, Window.Width, 60);

        // Sin in the topright corner
        Draw.FillColor = Color.Yellow;
        Draw.Circle(Window.Width - 100, 100, 60);

        // Set the color for the clouds
        Draw.FillColor = Color.White;

        Draw.Circle(cloudX , 160, 70);
        Draw.Circle(cloudX + 40, 130, 80);
        Draw.Circle(cloudX + 80, 160, 70);

        Draw.Circle(secondCloudX, 260, 70);
        Draw.Circle(secondCloudX + 40, 230, 80);
        Draw.Circle(secondCloudX + 80, 260, 70);

        Draw.FillColor = previousFill;
        Draw.LineSize = previousLineSize;

        cloudX += 3;
        secondCloudX += 3;

        if (cloudX - 20 >= Window.Width)
        {
            cloudX = -70;
        }

        if (secondCloudX - 20 >= Window.Width)
        {
            secondCloudX = -70;


            Draw.LineSize = 0;

            // Sun
            Draw.FillColor = Color.Yellow;
            Draw.Circle(Window.Width - 100, 75, 35);
        }
    }
}