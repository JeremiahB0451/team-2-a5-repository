using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Player
    {
        public Vector2 basePosition = new Vector2(900, 0);
        //the head and body positions need to have inital values but it doesn't matter what
        public Vector2 headPosition = new Vector2(0, 0);
        public Vector2 bodyPosition = new Vector2(0, 0);
        float radius = 50;
        float height; //from center of base circle to center of head circle
        float fullHeight = 150; //while not ducking
        float duckHeight = 100; //while ducking
        float angle = 0; //0 = upward, positive = clockwise; in degrees for ease of understanding
        static float degree = MathF.PI / 180; //to convert from rad to degrees
        float moveSpeed = 235;
        float tiltSpeed = 50;
        float fallTiltScale = 0.5f;
        bool onGround = true;
        float ground;
        float gravity = 500;
        float vertSpeed = 0;
        float jumpStrength = 345;
        float jumpHoldStrength = 360;
        bool jumping = false;
        public bool gameOver = false;

        // Player sprites and audio
        Texture2D standing;
        Texture2D crouching;
        Sound jump;

        public void Setup(float ground)
        {
            height = fullHeight;
            this.ground = ground;
            basePosition.Y = ground - radius;

            // Load player sprites and audio
            standing = Graphics.LoadTexture("../../../../assets/graphics/standing.png");
            crouching = Graphics.LoadTexture("../../../../assets/graphics/crouching.png");
            jump = Audio.LoadSound("../../../../assets/audio/jump.wav");
        }

        public void Update(Obstacle[] obstacles)
        {
            PlayerInput();
            Logic();
            Collisions(obstacles);
            Render();
        }

        //move the player when buttons are pushed
        void PlayerInput() { 
            //left tilt and move
            if (Input.IsKeyboardKeyDown(KeyboardKey.Left)) {
                angle -= tiltSpeed * Time.DeltaTime;
                basePosition.X -= moveSpeed * Time.DeltaTime;
            }
            //right tilt and move
            if (Input.IsKeyboardKeyDown(KeyboardKey.Right)) {
                angle += tiltSpeed * Time.DeltaTime;
                basePosition.X += moveSpeed * Time.DeltaTime;
            }

            //duck
            if (Input.IsKeyboardKeyDown(KeyboardKey.Down)) height = duckHeight;
            else height = fullHeight; //reset height when not pressing down

            //jump, only when on ground
            if (Input.IsKeyboardKeyPressed(KeyboardKey.Up) && onGround) {
                vertSpeed = jumpStrength;
                jumping = true;
                
                // Play jump sound effect when the player jumps
                Audio.Play(jump);
            }
            //jump higher by holding down the button; keep increasing the velocity, slower than gravity
            if (Input.IsKeyboardKeyDown(KeyboardKey.Up) && jumping) vertSpeed += jumpHoldStrength * Time.DeltaTime;
            //stop when the button is released
            if (Input.IsKeyboardKeyReleased(KeyboardKey.Up)) jumping = false;
        }

        //any other calculations or logic, inluding physics
        void Logic() {
            //constain angle to between -180 and 180
            if (angle > 180) angle -= 360;
            if (angle < -180) angle += 360;

            //keep tilting to 'fall over'
            angle += angle * fallTiltScale * Time.DeltaTime;
            //if this made it upside down, snap the ange to 180
            if (angle > 180 || angle < -180) angle = 180;

            //vertical motion
            if (!onGround) vertSpeed -= gravity * Time.DeltaTime;
            basePosition.Y -= vertSpeed * Time.DeltaTime;

            //stop jumping when peak is reached
            if (vertSpeed <= 0) jumping = false;

            //find the positions for the head and body
            //head
            headPosition.X = basePosition.X + height * MathF.Sin(angle * degree);
            headPosition.Y = basePosition.Y - height * MathF.Cos(angle * degree);
            //body
            bodyPosition.X = basePosition.X + height / 2 * MathF.Sin(angle * degree);
            bodyPosition.Y = basePosition.Y - height / 2 * MathF.Cos(angle * degree);
        }

        //handles collision logic with the ground and obsticles
        void Collisions(Obstacle[] obstacles)
        {
            //stop falling when hitting the ground ground
            if (basePosition.Y + radius >= ground) {
                onGround = true;
                basePosition.Y = ground - radius;
                vertSpeed = 0;
            } else onGround = false;

            //game over when hit left edge of screen
            if (basePosition.X - radius <= 0) {
                gameOver = true;
                return;
            }

            //bound to the right side of the screen
            if (basePosition.X + radius >= Window.Width) {
                float difference = Window.Width - basePosition.X - radius;
                basePosition.X += difference;
                bodyPosition.X += difference;
                headPosition.X += difference;
            }

            //game over when head hits ground
            if (headPosition.Y + radius >= ground) {
                gameOver = true;
                return;
            }

            //game over when hit obsticle
            //check each existing obsticle
            for (int i = 0; i < obstacles.Length; i++) {
                if (obstacles[i] == null) continue;
                //circle to box collision for each hitbox
                //bottom
                if (basePosition.X + radius >= obstacles[i].position.X && basePosition.X - radius <= obstacles[i].position.X + obstacles[i].size.X &&
                    basePosition.Y + radius >= obstacles[i].position.Y && basePosition.Y - radius <= obstacles[i].position.Y + obstacles[i].size.Y) {
                gameOver = true;
                return;
                }
                //body
                if (bodyPosition.X + radius >= obstacles[i].position.X && bodyPosition.X - radius <= obstacles[i].position.X + obstacles[i].size.X &&
                    bodyPosition.Y + radius >= obstacles[i].position.Y && bodyPosition.Y - radius <= obstacles[i].position.Y + obstacles[i].size.Y) {
                gameOver = true;
                return;
                }
                //head
                if (headPosition.X + radius >= obstacles[i].position.X && headPosition.X - radius <= obstacles[i].position.X + obstacles[i].size.X &&
                    headPosition.Y + radius >= obstacles[i].position.Y && headPosition.Y - radius <= obstacles[i].position.Y + obstacles[i].size.Y) {
                gameOver = true;
                return;
                }
            }
        }

        //draw the player
        void Render() {
            //hitboxes
            Draw.SetLineSize(1);
            Draw.SetLineColor(Color.Clear);
            Draw.SetFillColor(Color.Clear);
            Draw.Circle(basePosition, radius); //foot
            Draw.Circle(headPosition, radius); //head
            Draw.Circle(bodyPosition, radius); //body
            Draw.Line(basePosition, headPosition); //connecting line

            // Draw the player's sprites
            Vector2 spritePosition = (basePosition + headPosition) / 2;

            Graphics.Rotation = angle;

            if (Input.IsKeyboardKeyDown(KeyboardKey.Down))
            {
                Graphics.Draw(crouching, spritePosition, new Vector2(crouching.Width / 2, crouching.Height / 2));
            }
            else
            {
                Graphics.Draw(standing, spritePosition, new Vector2(standing.Width / 2, standing.Height / 2));
            }

            Graphics.Rotation = 0;
        }
    }
}
