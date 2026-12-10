namespace MohawkGame2D;

public class Game
{
    private Background background = new Background();

    public void Setup()
    {
        Window.SetSize(800, 800);
       
    }   

    public void Update()
    {
        Window.ClearBackground(135, 206, 235);
        background.DrawCloud();

        // Draw the level and player below this line.
    }
}