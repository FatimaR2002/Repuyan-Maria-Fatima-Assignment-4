using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Chosen_Button
    {
        public Vector2 position = new Vector2(600,200);
        public Vector2 velocity;
        public Vector2 radius;
        public Texture2D Button;
        public int Size = 100;
        public void Setup()
        {
            //load the texture for the Orange Sun
            Button = Graphics.LoadTexture("Assets/O_Sun.png");
        }
        public void Update()
        {
            Render();
        }
        public void Render()
        {
            Graphics.Scale = 0.1f;
            Graphics.Draw(Button, position);
        }
    }
}
