using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        Player player = new Player();
        Obstacle[] obsticles = new Obstacle[10];
        float ground = 800; //y position of the ground
        float scrollSpeed = 20;
        float spawnTimer = 3; //value here is starting value
        float spawnRate = 20; //time between spawns
        Texture2D standing;
        Texture2D crouching;
        Texture2D banana;
        public void Setup()
        {
            player.Setup(ground);
            standing = Graphics.LoadTexture("../../../../assets/graphics/standing.png");
            crouching = Graphics.LoadTexture("../../../../assets/graphics/crouching.png");
            banana = Graphics.LoadTexture("../../../../assets/graphics/banana.png");

            // Window settings
            Window.SetSize(1920, 1080);
        }

        public void Update()
        {
            Window.ClearBackground(Color.White);

            //spawn new obsticle every few seconds
            spawnTimer -= Time.DeltaTime;
            if (spawnTimer <= 0) {
                spawnTimer = spawnRate;
                //create a new obsticle at the fisrt avalable posotion in the array
                for (int i = 0; i < obsticles.Length; i++) {
                    if (obsticles[i] != null) continue;
                    obsticles[i] = new Obstacle();
                    obsticles[i].Setup(ground);
                    return;
                }
            }

            //update all existing obsticles
            for (int i = 0; i < obsticles.Length; i++) {
                if (obsticles[i] == null) continue;
                obsticles[i].position.X -= scrollSpeed * Time.DeltaTime;
                obsticles[i].Update();
                //delete any obsticles that are offscreen
                if (obsticles[i].position.X < -obsticles[i].size.X) obsticles[i] = null; //ignore the error; this is how you delete objects
            }

            player.basePosition.X -= scrollSpeed * Time.DeltaTime;
            player.Update(obsticles);

            //placeholder visual for ground
            Draw.SetLineColor(Color.Black);
            Draw.SetLineSize(1);
            Draw.Line(0, ground, Window.Width, ground);
        }
    }

}
