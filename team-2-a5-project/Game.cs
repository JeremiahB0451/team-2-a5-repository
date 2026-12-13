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
        Window.ClearBackground(Color.Blue);
        background.DrawCloud();
    }
}
