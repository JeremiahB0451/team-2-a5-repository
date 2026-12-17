using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        Player player = new Player();
        private Background background = new Background();
        Obstacle[] obsticles = new Obstacle[20];
        float ground = 800; //y position of the ground
        float scrollSpeed = 120;
        float spawnTimer = 3; //value here is starting value
        float spawnRate = 21; //time between spawns
        float score = 0; //time survived
        float highscore = 0;
        bool gameOver = false;

        // Grass texture
        Texture2D grass;
        float grassX = 0;

        // Audio for game over and music
        Sound fail;
        Music music;

        // Font
        Font yameno;

        public void Setup()
        {
            player.Setup(ground);

            // Window settings
            Window.SetSize(1920, 1080);

            // Load grass texture
            grass = Graphics.LoadTexture("../../../../assets/graphics/grass.png");

            // Load audio and play music
            fail = Audio.LoadSound("../../../../assets/audio/fail.wav");
            music = Audio.LoadMusic("../../../../assets/audio/music.mp3");
            Audio.Play(music);

            // Load custom font and make all text this font by default
            yameno = Text.LoadFont("../../../../assets/fonts/yameno.otf");
            Text.Font = yameno;
        }

        public void Update()
        {
            Window.ClearBackground(Color.Blue);
            background.DrawCloud();

            //spawn new obsticle every few seconds
            if (!gameOver)
            { //stop spawning obsticles when gameOver
                spawnTimer -= Time.DeltaTime;
                if (spawnTimer <= 0)
                {
                    spawnTimer = spawnRate;
                    //create a new obsticle at the fisrt avalable posotion in the array
                    for (int i = 0; i < obsticles.Length; i++)
                    {
                        if (obsticles[i] != null) continue;
                        obsticles[i] = new Obstacle();
                        obsticles[i].Setup(ground);
                        return;
                    }
                }
            }

            //update all existing obsticles
            for (int i = 0; i < obsticles.Length; i++)
            {
                if (obsticles[i] == null) continue;
                obsticles[i].position.X -= scrollSpeed * Time.DeltaTime;
                obsticles[i].Update();
                //delete any obsticles that are offscreen
                if (obsticles[i].position.X < -obsticles[i].size.X) obsticles[i] = null; //ignore the error; this is how you delete objects
            }

            if (!gameOver)
            { //stop drawing the player when gameOver
                player.basePosition.X -= scrollSpeed * Time.DeltaTime;
                player.Update(obsticles);
                if (player.gameOver)
                {
                    gameOver = true;
                    scrollSpeed = 0;
                    if (score > highscore) highscore = score;

                    // Stop music and play game over jingle when gameOver
                    Audio.Play(fail);
                    Audio.Stop(music);

                    //if you want to put an effect here (like an explosion or death animation):
                    //create a new variable as a timer
                    //start drawing the effect at the player position
                    //start decreacing the timer every frame ([timerName] -= Time.DeltaTime)
                    //when the timer hits 0, stop drawing it.
                    //optionally, make 'Reset' set the timer to 0.
                    //if you want it to not be timed, just keep drawing it until 'Reset'
                }
            }

            // Draw the ground
            Draw.SetLineColor(Color.Black);
            Draw.SetLineSize(1);
            Draw.Line(0, ground, Window.Width, ground);

            // Make ground texture scroll with the rest of the game
            {
                grassX -= scrollSpeed * Time.DeltaTime;

                // Reset texture position once it has scrolled off-screen
                if (grassX <= -grass.Width)
                {
                    grassX += grass.Width;
                }
                // Draw the texture twice next to each other to make scrolling look seamless
                Graphics.Draw(grass, new Vector2(grassX, ground));
                Graphics.Draw(grass, new Vector2(grassX + grass.Width, ground));
            }

            if (!gameOver)
            {
                score += Time.DeltaTime;
                Text.Size = 50;
                Text.Color = Color.Cyan;
                Text.Draw($"Time Survived: {MathF.Floor(score)}s", 10, 10);
            }

            //draw the game over screen when gameOver
            if (gameOver)
            {
                Text.Size = 100;
                Text.Color = Color.Cyan;
                Text.Draw("GAME OVER", 700, 200);
                Text.Size = 50;
                Text.Draw($" Time Survived: {MathF.Floor(score)}s\n\n\n" +
                    $"Longest Survived: {MathF.Floor(highscore)}s\n\n\n" +
                    $"Press Space to Reset", 700, 400); //Note: highscore will not persist after game closed
            }

            //reset when spacebar pressed
            //currently: resets the game even when not gameOver
            //to change this: add "&& gameOver" to the if statment
            if (Input.IsKeyboardKeyPressed(KeyboardKey.Space)) Reset();
        }

        //resets the game
        void Reset()
        {
            //reset variables
            gameOver = false;
            scrollSpeed = 120;
            spawnTimer = 3;
            score = 0;
            //reset the player
            player = new Player();
            player.Setup(ground);
            //clear obscicles
            for (int i = 0; i < obsticles.Length; i++) obsticles[i] = null;

            // Restart music
            Audio.Play(music);
        }
    }

}
