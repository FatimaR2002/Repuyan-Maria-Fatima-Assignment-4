using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class TitleScreen
    {
        public Vector2 radius;
        public Texture2D Title;
        public float scale = 0.3f;
        public Vector2 position;

        public void Setup()
        {
            Title = Graphics.LoadTexture("Assets/Title.png");
        }
        public void Update()
        {
            //Draw Graphic "Cute as a Button" as the In-Game Title Screen 
            Graphics.Scale = scale;
            Graphics.Draw(Title, position);
        }
    }
}
