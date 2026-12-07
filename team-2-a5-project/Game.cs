using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        public void Setup()
        {
            // Retrieve game directory
            string currentDirectory = System.IO.Directory.GetCurrentDirectory();
            Console.WriteLine(currentDirectory);

            // Window settings
            Window.SetSize(1920, 1080);
            Window.ClearBackground(Color.OffWhite);
        }

        public void Update()
        {
            // Loading sprites
            Texture2D standing = Graphics.LoadTexture("../../../../assets/graphics/standing.png");
            Texture2D crouching = Graphics.LoadTexture("../../../../assets/graphics/crouching.png");
            Texture2D banana = Graphics.LoadTexture("../../../../assets/graphics/banana.png");
            Vector2 position = Vector2.Zero;
            Graphics.Draw(standing, position);
            Graphics.Draw(crouching, position);
            Graphics.Draw(banana, position);
        }
    }

}
