using System;
using System.Collections.Generic;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace MohawkGame2D
{
    public class Heart
    {
        public Color purple = new Color("CBC3E3");
        Font Seamstress = Text.LoadFont("Assets/Seamstress.otf");
        public Vector2 position = new Vector2(300, 100);
        public int lives = 3;
        public void Setup()
        {
            Text.Font = Seamstress;
        }
        public void Update()
        {
            //Draw the 3 lives
            Draw.LineSize = 0f;
            Draw.FillColor = purple;
            for (int i = 0; i < lives; i++)
            {
                //Y Coordinate; make it move down every 20 px
                int y = i * 50;
                Draw.Rectangle(new Vector2(70, 300 + y), new Vector2(30, 30));

            }
            //Functions 
            DepleteLives();
            Sound();
        }
        public void DepleteLives()
        {
            if (lives <= -1)
            {
                //Draw "You Lose"
                Draw.LineSize = 0;
                Draw.FillColor = Color.Red;
                Draw.Rectangle(new Vector2(0, 0), new Vector2(800, 600));
                Text.Font = Seamstress;
                Text.Size = 50;
                Text.Draw("You Lose", position);
            }
        }
        public void Sound()
        {
            if (lives <= 0)
            {
            }


        }
    }
}
