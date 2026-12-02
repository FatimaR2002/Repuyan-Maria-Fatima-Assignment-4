// Include the namespaces (code libraries) you need below.
using MohawkGame2D;
using System;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;

// The namespace your code is in.
namespace MohawkGame2D
{
    public class Game
    {
        //Colours
        public Color MainBody = new Color("F2D48D");
        public Color BG = new Color("AADCE1");
        public Color Border = new Color("F2C65F");
        public Color Screen = new Color("F5F4ED");
        public Color Detail = new Color("F6A93A");
        public Color PlaceHolder1 = new Color("FFB6C1");
        public Color filter = new Color(0, 255, 255, 10);
        public Music BGM;
        public Sound Error;
        public Sound Win;

        /// 
        /// 
        /// 

        //Classes
        BorderFrame BorderFrame = new BorderFrame();
        Heart heart = new Heart();
        Title TS = new Title();
        Orange_Sun SunO = new Orange_Sun();
   


        /// 
        /// 
        /// 

        //Classes for the Non-Clickable Button Arrays 
        Green_Flower_Button[] GFlower = new Green_Flower_Button[6];
        PlaceHolder[] placeholder = new PlaceHolder[6];
        Yellow_Flower[] YFlower = new Yellow_Flower[6];


        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("Cute as a Button");

            //Tracking the placeholder
            for (int i = 0; i < placeholder.Length; i++)
            {
                placeholder[i] = new PlaceHolder();
                placeholder[i].Setup();
                placeholder[i].position.Y = 400;
                placeholder[i].position.X = i * 80;
            }
            //Tracking the Green Flower Buttons
            for (int i = 0; i < GFlower.Length; i++)
            {
                GFlower[i] = new Green_Flower_Button();
                GFlower[i].Setup();
                GFlower[i].position.Y = 480;
                GFlower[i].position.X = i * 100;
            }
            //Tracking the Yellow Flower Buttons
            for (int i = 0; i < YFlower.Length; i++)
            {
                YFlower[i] = new Yellow_Flower();
                YFlower[i].Setup();
                YFlower[i].position.Y = 480;
                YFlower[i].position.X = i * 100;
            }

            //Tracking the Orange Sun
            SunO.Setup();
            SunO.position = new Vector2(300, 300);

            //Load BGM and Sound Effects
            BGM = Audio.LoadMusic("Assets/Dressmaker_BGM.wav");
            Error = Audio.LoadSound("Assets/Wrong.wav");
        }


        public void Update()
        {
            Window.ClearBackground(BG);

            //Draw the Background for the Nintendo 3DS
            Draw.LineSize = 0f;
            Draw.FillColor = MainBody;
            Draw.Rectangle(new Vector2(60, 90), new Vector2(680, 390));
            //Bottom Corners
            Draw.LineSize = 0f;
            Draw.FillColor = MainBody;
            Draw.Rectangle(new Vector2(40, 470), new Vector2(720, 20));
            for (int i = 0; i < 2; i++)
            {
                //X Coordinate; make it move right every 720 pixels 
                int x = i * 720;
                Draw.Circle(new Vector2(40 + x, 480), 10);
            }

            //Side Corners 
            for (int i = 0; i < 2; i++)
            {
                //X Coordinate; make it move every 710
                int x = i * 710;
                Draw.Rectangle(new Vector2(30 + x, 90), new Vector2(30, 390));
            }

            ////Top Corners 
            for (int i = 0; i < 2; i++)
            {
                //x Coordinate; make it move every 680 pixels to the right
                int x = i * 680;
                Draw.Circle(new Vector2(60 + x, 100), 30);
            }

            Draw.LineSize = 0f;
            Draw.FillColor = MainBody;
            Draw.Rectangle(new Vector2(60, 70), new Vector2(680, 30));

            ////Draw the Bottom Body for the Nintendo 3DS     
            Draw.LineSize = 0f;
            Draw.FillColor = MainBody;
            Draw.Rectangle(new Vector2(40, 520), new Vector2(720, 80));
            Draw.LineSize = 0f;
            Draw.FillColor = Border;
            Draw.Capsule(new Vector2(50, 510), new Vector2(750, 510), 20);
            Draw.LineSize = 0f;
            Draw.FillColor = Screen;
            Draw.Rectangle(new Vector2(200, 550), new Vector2(390, 80));
            Draw.LineSize = 0f;
            Draw.FillColor = Border;
            Draw.Capsule(new Vector2(210, 550), new Vector2(590, 550), 10);
            Draw.Capsule(new Vector2(210, 550), new Vector2(210, 600), 10);
            Draw.Capsule(new Vector2(590, 550), new Vector2(590, 600), 10);

            ////Main Screen
            Draw.LineSize = 0f;
            Draw.FillColor = Screen;
            Draw.Quad(new Vector2(150, 150), new Vector2(650, 150), new Vector2(650, 460), new Vector2(150, 460));

            //Details();
            //Draw the indents of the 3DS
            Draw.LineSize = 0f;
            Draw.FillColor = Detail;
            for (int i = 0; i < 2; i++)
            {
                //X coordinate; make it down right every 730 pixels 
                int x = i * 730;
                Draw.Rectangle(new Vector2(30 + x, 320), new Vector2(10, 20));
                Draw.Rectangle(new Vector2(30 + x, 350), new Vector2(10, 70));
            }

            // speakers 
            Draw.LineSize = 0f;
            Draw.FillColor = Detail;
            Draw.Circle(new Vector2(80, 220), 6);
            Draw.Circle(new Vector2(80, 240), 6);
            Draw.Circle(new Vector2(100, 240), 6);
            Draw.Circle(new Vector2(80, 260), 6);
            Draw.Circle(new Vector2(60, 240), 6);
            Draw.Circle(new Vector2(710, 220), 6);
            Draw.Circle(new Vector2(690, 240), 6);
            Draw.Circle(new Vector2(710, 240), 6);
            Draw.Circle(new Vector2(730, 240), 6);
            Draw.Circle(new Vector2(710, 260), 6);

            //Hinges & Circle Details
            Draw.LineSize = 3f;
            Draw.LineColor = Detail;
            Draw.FillColor = Detail;
            Draw.Line(new Vector2(100, 490), new Vector2(100, 530));
            Draw.Line(new Vector2(700, 490), new Vector2(700, 530));
            Draw.Circle(new Vector2(740, 510), 10);
            Draw.LineSize = 0f;
            Draw.FillColor = Border;
            Draw.Circle(new Vector2(740, 510), 8);
            Draw.LineSize = 0f;
            Draw.FillColor = Detail;
            Draw.Circle(new Vector2(400, 100), 20);
            Draw.FillColor = MainBody;
            Draw.Circle(new Vector2(400, 100), 15);
            Draw.FillColor = Detail;
            Draw.Circle(new Vector2(400, 100), 10);
            Draw.Circle(new Vector2(430, 100), 10);
            Draw.FillColor = MainBody;
            Draw.Circle(new Vector2(430, 100), 6);
            Draw.FillColor = Detail;
            Draw.Circle(new Vector2(550, 100), 15);
            Draw.Circle(new Vector2(250, 100), 15);
            Draw.FillColor = MainBody;
            Draw.Circle(new Vector2(550, 100), 10);
            Draw.Circle(new Vector2(250, 100), 10);

            //Draw Border for Lives 
            Draw.LineSize = 2f;
            Draw.LineColor = Detail;
            Draw.FillColor = Border;
            Draw.Rectangle(new Vector2(60, 290), new Vector2(50, 150));

            //Classes Update for BorderFrame, lives and icon
            BorderFrame.Update();
            SunO.Update();
            TS.Update();

            //Functions 
            Arrays();
            LOSE();
            BackgroundMusic();
            SoundEffects();
            Winner();

            //Update Function for "You Lose Screen"
            heart.Update();

        }
        public void BackgroundMusic()
        {
            //Start Playing Music if it is not playing 
            if (Audio.IsPlaying(BGM) == false)
            {
                Audio.Play(BGM);
                Audio.SetVolume(BGM, 0.6f);
            }
        }
        public void Arrays()
        {
            //appear the placeholder on the screen
            for (int i = 0; i < placeholder.Length; i++)
            {
                placeholder[i].Update();

            }

            //appear the Green Flower Buttons on the screen
            for (int i = 0; i < GFlower.Length; i++)
            {
                GFlower[i].Update();
            }

            //appear the Yellow Flower Buttons on the screen
            for (int i = 0; i < YFlower.Length; i++)
            {
                YFlower[i].Update();

            }
        }

        public void LOSE()
        {


            //If player Clicks Anywhere but Orange Sun, Deplete one Life 
            if (Input.IsMouseButtonPressed(MouseButton.Left))
            {
                heart.lives--;
            }

            //If player Clicks Sun, Do not take away a life and add one life to the player
            Vector2 Mouse = Input.GetMousePosition();
            if (Mouse.X > SunO.position.X && Mouse.X < SunO.position.X + SunO.Size)
            {
                if (Mouse.Y > SunO.position.Y && Mouse.Y < SunO.position.Y + SunO.Size)
                {
                    if (Input.IsMouseButtonPressed(MouseButton.Left))
                    {
                        heart.lives++;
                    }
                }
            }
        }
        public void SoundEffects()
        {
            //If player Depletes a live, play the "Error" Sound Effect
            if (heart.lives < -1)
            {
                if (Input.IsMouseButtonPressed(MouseButton.Left))
                {
                    heart.lives = 0;
                    Audio.Play(Error);
                    Audio.SetVolume(Error, 10f);
                }
            }
        }
        public void Winner()
        {
            //if player Clicks the Orange Sun, play the "Win" Sound Effect and change the screen to a green screen 
            Vector2 Mouse = Input.GetMousePosition();
            if (Mouse.X > SunO.position.X && Mouse.X < SunO.position.X + SunO.Size)
                if (Mouse.Y > SunO.position.Y && Mouse.Y < SunO.position.Y + SunO.Size)
                    if (Input.IsMouseButtonPressed(MouseButton.Left))
                    {
                        Audio.Play(Win);
                        Draw.LineSize = 0;
                        Draw.FillColor = Color.Green;
                        Draw.Rectangle(new Vector2(0, 0), new Vector2(800, 600));
                    }



        }

    }
}


