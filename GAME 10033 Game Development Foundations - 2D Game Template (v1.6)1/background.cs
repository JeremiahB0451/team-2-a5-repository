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

        Draw.Circle(cloudX, 80, 35);
        Draw.Circle(cloudX + 20, 65, 40);
        Draw.Circle(cloudX + 40, 80, 35);

        Draw.Circle(secondCloudX, 130, 35);
        Draw.Circle(secondCloudX + 20, 115, 40);
        Draw.Circle(secondCloudX + 40, 130, 35);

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
        }
    }
}