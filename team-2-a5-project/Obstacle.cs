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

        public void Setup(float ground) //needs the y position of the ground
        {
            //start at right edge of screen
            position.X = Window.Width;

            //3 types with different sizes
            switch (type)
            {
                case 0:
                    //bacic ground obsticle
                    size = new Vector2(150, 300);
                    position.Y = ground - size.Y;
                    return;
                case 1:
                    //wide and short obsticle
                    size = new Vector2(300, 150);
                    position.Y = ground - size.Y;
                    return;
                case 2:
                    //floating obsticle to duck under
                    size = new Vector2(200, 600);
                    position.Y = ground - size.Y - 200;
                    return;                      // ^ :the distance from the ground
            }
        }

        public void Update()
        {
            //draw hitbox
            Draw.SetFillColor(Color.Clear);
            Draw.SetLineColor(Color.Black);
            Draw.SetLineSize(1);
            Draw.Rectangle(position, size);
        }
    }
}
