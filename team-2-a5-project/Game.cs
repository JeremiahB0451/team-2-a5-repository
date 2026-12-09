using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        Texture2D standing;
        Texture2D crouching;
        Texture2D banana;
        public void Setup()
        {
            standing = Graphics.LoadTexture("../../../../assets/graphics/standing.png");
            crouching = Graphics.LoadTexture("../../../../assets/graphics/crouching.png");
            banana = Graphics.LoadTexture("../../../../assets/graphics/banana.png");

            // Window settings
            Window.SetSize(1920, 1080);
            Window.ClearBackground(Color.OffWhite);
        }

        public void Update()
        {
            // Loading sprites
            
            Vector2 position = Vector2.Zero;
            Graphics.Draw(standing, position);
            Graphics.Draw(crouching, position);
            Graphics.Draw(banana, position);
        }
    }

}
