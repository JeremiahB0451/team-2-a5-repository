using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        Player player = new Player();
        Obstacle[] obsticles = new Obstacle[10];
        float ground = 800; //y position of the ground
        float spawntimer = 3;
        Texture2D standing;
        Texture2D crouching;
        Texture2D banana;
        public void Setup()
        {
            player.Setup();
            standing = Graphics.LoadTexture("../../../../assets/graphics/standing.png");
            crouching = Graphics.LoadTexture("../../../../assets/graphics/crouching.png");
            banana = Graphics.LoadTexture("../../../../assets/graphics/banana.png");

            // Window settings
            Window.SetSize(1920, 1080);
            Window.ClearBackground(Color.OffWhite);
        }

        public void Update()
        {
            Window.ClearBackground(Color.White);
            player.Update();
            //spawn new obsticle every few seconds
            spawntimer -= Time.DeltaTime;
            if (spawntimer <= 0) {
                spawntimer = 3;
                //create a new obsticle at the fisrt avalable posotion in the array
                for (int i = 0; i < obsticles.Length; i++) {
                    if (obsticles[i] != null) continue;
                    obsticles[i] = new Obstacle();
                    obsticles[i].Setup(ground);
                    return;
                }
            }

            //draw all existing obsticles
            for (int i = 0; i < obsticles.Length; i++) {
                    if (obsticles[i] == null) continue;
                    obsticles[i].Update();
            }
            // Loading sprites
            
            Vector2 position = Vector2.Zero;
            Graphics.Draw(standing, position);
            Graphics.Draw(crouching, position);
            Graphics.Draw(banana, position);
        }
    }

}
