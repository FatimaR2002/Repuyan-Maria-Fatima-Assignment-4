// Include the namespaces (code libraries) you need below.
using MohawkGame2D;
using System;
using System.ComponentModel;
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

        //Sounds and Graphics
        public Music BGM;
        public Sound Error;
        public Sound Win;
        public Texture2D SunIcon;

        //int and bools and Vector2s
        public int timer = 0;
        bool hasMoved = false;
        bool showObject = true;
        public Vector2 Iposition = new Vector2(670, 70);

        //Classes
        BorderFrame BorderFrame = new BorderFrame();
        Heart heart = new Heart();
        TitleScreen TS = new TitleScreen();
        Orange_Sun SunO = new Orange_Sun();
        YouWin youwin = new YouWin();

        //Classes for the Non-Clickable Button Arrays 
        Green_Flower[] GFlower = new Green_Flower[7];
        Yellow_Sun[] YSun = new Yellow_Sun[5];
        Purple_Flower[] PFlower = new Purple_Flower[4];
        Blue_Square[] BSquare = new Blue_Square[5];
        Green_Square[] GSquare = new Green_Square[5];
        Red_Circle_Button[] RCircle = new Red_Circle_Button[4];
        Pink_Circle[] PCircle = new Pink_Circle[4];
        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("Cute as a Button");

            //Tracking the Green Flower Buttons
            for (int i = 0; i < GFlower.Length; i++)
            {
                GFlower[i] = new Green_Flower();
                GFlower[i].Setup();
                GFlower[i].position.Y = 480;
                GFlower[i].position.X = i * 100;
            }

            //Tracking the Yellow Sun Buttons
            for (int i = 0; i < YSun.Length; i++)
            {
                YSun[i] = new Yellow_Sun();
                YSun[i].Setup();
                YSun[i].position.Y = 480;
                YSun[i].position.X = i * 100;
            }

            //Tracking the Purple Flower Buttons
            for (int i = 0; i < PFlower.Length; i++)
            {
                PFlower[i] = new Purple_Flower();
                PFlower[i].Setup();
                PFlower[i].position.Y = 480;
                PFlower[i].position.X = i * 100;
            }

            //Tracking the Blue Square Buttons
            for (int i = 0; i < BSquare.Length; i++)
            {
                BSquare[i] = new Blue_Square();
                BSquare[i].Setup();
                BSquare[i].position.Y = 480;
                BSquare[i].position.X = i * 100;
            }

            //Tracking the Green Square Buttons
            for (int i = 0; i < GSquare.Length; i++)
            {
                GSquare[i] = new Green_Square();
                GSquare[i].Setup();
                GSquare[i].position.Y = 480;
                GSquare[i].position.X = i * 100;
            }

            //Tracking the Orange Sun Button
            SunO.Setup();
            SunO.position = new Vector2(300, 300);

            //Tracking the Red Circle Buttons
            for (int i = 0; i < RCircle.Length; i++)
            {
                RCircle[i] = new Red_Circle_Button();
                RCircle[i].Setup();
                RCircle[i].position.Y = 480;
                RCircle[i].position.X = i * 100;
            }

            //Tracking the Pink Circle Buttons
            for (int i = 0; i < PCircle.Length; i++)
            {
                PCircle[i] = new Pink_Circle();
                PCircle[i].Setup();
                PCircle[i].position.Y = 480;
                PCircle[i].position.X = i * 100;
            }

            //Tracking the Title Screen
            TS.Setup();
            TS.position = new Vector2(128, 180);
            TS.scale = 0.3f;

            //Tracking the youwin
            youwin.Setup();
            youwin.position = new Vector2(900, 0);
            youwin.scale = 0.3f;

            //Load Assets
            BGM = Audio.LoadMusic("Assets/BGM2.wav");
            Error = Audio.LoadSound("Assets/Wrong.wav");
            Win = Audio.LoadSound("Assets/Win.wav");
            SunIcon = Graphics.LoadTexture("Assets/Icon.png");
        }
        public void Update()
        {
            Window.ClearBackground(BG);

            //Functions and Classes
            Nintendo();
            BorderFrame.Update();
            SunO.Update();

            Arrays();
            LOSE();
            BackgroundMusic();
            SoundEffects();
            TS.Update();
            TitleAsset();

            heart.Update();
            Winner();
            youwin.Update();
            ShowIcon();
        }
        public void Nintendo()
        {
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
        }
        public void BackgroundMusic()
        {
            //Start Playing Music if it is not playing 
            if (Audio.IsPlaying(BGM) == false)
            {
                Audio.Play(BGM);
                Audio.SetVolume(BGM, 0.9f);
            }
        }
        public void Arrays()
        {
            //appear the Green Flower Buttons on the screen
            for (int i = 0; i < GFlower.Length; i++)
            {
                GFlower[i].Update();
            }

            //appear the Yellow Sun Buttons on the screen
            for (int i = 0; i < YSun.Length; i++)
            {
                YSun[i].Update();

            }

            //appear the Purple Flower Buttons on the screen
            for (int i = 0; i < PFlower.Length; i++)
            {
                PFlower[i].Update();
            }

            //appear the Blue Square Buttons on the screen
            for (int i = 0; i < BSquare.Length; i++)
            {
                BSquare[i].Update();
            }

            //appear the Green Square Buttons on the screen
            for (int i = 0; i < GSquare.Length; i++)
            {
                GSquare[i].Update();
            }

            //appear the Red Circle Buttons on the screen
            for (int i = 0; i < RCircle.Length; i++)
            {
                RCircle[i].Update();
            }

            //appear the Pink Circle Buttons on the screen
            for (int i = 0; i < PCircle.Length; i++)
            {
                PCircle[i].Update();
            }
        }
        public void TitleAsset()
        {
            //Tracking the Timer for the Title Screen to move down after 3 seconds
            timer++;
            if (timer >= 110 && hasMoved == false)
            {
                TS.scale = 0.1f;
                TS.position = new Vector2(900, 15);
                hasMoved = true;
            }
        }
        public void LOSE()
        {
            //If player Clicks Anywhere but Orange Sun, Deplete one Life 
            if (Input.IsMouseButtonPressed(MouseButton.Left))
            {
                heart.lives--;
                Draw.LineSize = 0f;
            }

            //If player Clicks Sun, Do not take away a life 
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
            //play the "error" sound effect when the player loses a life and the "error" sound effect will not play if the player has no more lives left
            if (Input.IsMouseButtonPressed(MouseButton.Left))
            {
                if (heart.lives > -2)
                {
                    Audio.Play(Error);
                    Audio.SetVolume(Error, 9f);
                }
            }

            //play the "Win" sound effect when the player clicks the Orange Sun
            Vector2 Mouse = Input.GetMousePosition();
            if (Mouse.X > SunO.position.X && Mouse.X < SunO.position.X + SunO.Size)
            {
                if (Mouse.Y > SunO.position.Y && Mouse.Y < SunO.position.Y + SunO.Size)
                {
                    if (Input.IsMouseButtonPressed(MouseButton.Left))
                    {
                        Audio.Stop(Error);
                        Audio.Play(Win);
                        Audio.SetVolume(Win, 5f);
                        youwin.Update();
                    }
                }
            }
        }
        public void Winner()
        {
            //If player finds "Orange Sun", show the you win screen
            Vector2 Mouse = Input.GetMousePosition();
            if (Mouse.X > SunO.position.X && Mouse.X < SunO.position.X + SunO.Size)
            {
                if (Mouse.Y > SunO.position.Y && Mouse.Y < SunO.position.Y + SunO.Size)
                {
                    if (Input.IsMouseButtonPressed(MouseButton.Left))
                    {
                        if (showObject == true)
                        {
                            youwin.scale = 0.6f;
                            youwin.position = new Vector2(-100f, -30f);
                            showObject = true;
                            Audio.Stop(BGM);
                        }
                        else
                        {
                            showObject = false;
                        }
                    }
                }
            }
        }
        public void ShowIcon()
        {
            //Display Orange Sun on the top right of the screen 
            Graphics.Scale = 0.1f;
            Graphics.Draw(SunIcon, Iposition);
        }
    }
}





