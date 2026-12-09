// Include the namespaces (code libraries) you need below.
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
        public void Setup()
        {
            Window.SetSize(1920, 1080);
            player.Setup();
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
        }
    }

}
