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
        float duckHeight = 50; //while ducking
        float angle = 0; //0 = upward, positive = clockwise; in degrees for ease of understanding
        static float degree = MathF.PI / 180; //to convert from rad to degrees
        float moveSpeed = 100;
        float tiltSpeed = 50;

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
            }
            //right tilt and move
            if (Input.IsKeyboardKeyDown(KeyboardKey.Right)) {
                angle += tiltSpeed * Time.DeltaTime;
            }
        }

        //any other calculations or logic, inluding physics
        void Logic() {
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
