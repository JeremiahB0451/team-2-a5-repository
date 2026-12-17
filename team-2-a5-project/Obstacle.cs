using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Obstacle
    {
        public Vector2 position = new Vector2(0,0); //origin at top left corner
        public Vector2 size;
        int type = Random.Integer(0, 3);

        // Obstacle sprites
        Texture2D groundwall;
        Texture2D spikes;
        Texture2D skywall;

        public void Setup(float ground) //needs the y position of the ground
        {
            // Load obstacle sprites
            groundwall = Graphics.LoadTexture("../../../../assets/graphics/groundwall.png");
            spikes = Graphics.LoadTexture("../../../../assets/graphics/spikes.png");
            skywall = Graphics.LoadTexture("../../../../assets/graphics/skywall.png");

            //start at right edge of screen
            position.X = Window.Width;

            //3 types with different sizes
            switch (type)
            {
                case 0:
                    //bacic ground obsticle (groundwall)
                    size = new Vector2(150, 300);
                    position.Y = ground - size.Y;
                    return;
                case 1:
                    //wide and short obsticle (spikes)
                    size = new Vector2(300, 150);
                    position.Y = ground - size.Y;
                    return;
                case 2:
                    //floating obsticle to duck under (skywall)
                    size = new Vector2(200, 600);
                    position.Y = ground - size.Y - 200;
                    return;                      // ^ :the distance from the ground
            }
        }

        public void Update()
        {
            //draw hitbox
            Draw.SetFillColor(Color.Clear);
            Draw.SetLineColor(Color.Clear);
            Draw.SetLineSize(1);
            Draw.Rectangle(position, size);


            // Draw obstacle sprites
            switch (type)
            {
                case 0:
                    //bacic ground obsticle (groundwall)
                    Graphics.Draw(groundwall, position);
                    break;
                case 1:
                    //wide and short obsticle (spikes)
                    Graphics.Draw(spikes, position);
                    break;
                case 2:
                    //floating obsticle to duck under (skywall)
                    Graphics.Draw(skywall, position);
                    break;
            }
        }
    }
}
