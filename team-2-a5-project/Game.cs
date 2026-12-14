namespace MohawkGame2D;

public class Game
{
    private Background background = new Background();

    public void Setup()
    {
        Window.SetSize(1920, 1080);
    }

    public void Update()
    {
        Window.ClearBackground(Color.Blue);
        background.DrawCloud();
    }
}
