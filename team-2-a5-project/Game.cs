// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{

    public class Game
    {
        Player player = new Player();
        public void Setup()
        {
            Window.SetSize(1920, 1080);
            player.Setup();
        }

        public void Update()
        {
            Window.ClearBackground(Color.White);
            player.Update();
        }
    }

}
