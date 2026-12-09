using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Player
    {
        public Vector2 basePosition = new Vector2(300, 700);
        //the head and body positions need to have inital values but it doesn't matter what
        public Vector2 headPosition = new Vector2(0, 0);
        public Vector2 bodyPosition = new Vector2(0, 0);
        float radius = 50;
        float height; //from center of base circle to center of head circle
        float fullHeight = 150; //while not ducking
        float duckHeight = 100; //while ducking
        float angle = 0; //0 = upward, positive = clockwise; in degrees for ease of understanding
        static float degree = MathF.PI / 180; //to convert from rad to degrees
        float moveSpeed = 200;
        float tiltSpeed = 50;
        float fallTiltScale = 0.5f;
        bool onGround = true;
        float gravity = 500;
        float vertSpeed = 0;
        float jumpStrength = 300;
        float jumpHoldStrength = 300;
        bool jumping = false;

        public void Setup()
        {
            height = fullHeight;
        }

        public void Update()
        {
            PlayerInput();
            Logic();
            //Colisions();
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
                onGround = false;
                jumping = true;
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

        //draw the player
        void Render() {
            //hitboxes
            Draw.SetLineSize(1);
            Draw.SetLineColor(Color.Black);
            Draw.SetFillColor(Color.Clear);
            Draw.Circle(basePosition, radius); //foot
            Draw.Circle(headPosition, radius); //head
            Draw.Circle(bodyPosition, radius); //body
            Draw.Line(basePosition, headPosition); //connecting line
        }
    }
}
