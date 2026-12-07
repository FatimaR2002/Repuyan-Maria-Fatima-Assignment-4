using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class FindThisIcon
    {
        public Vector2 radius;
        public Texture2D Icon;
        public int Size = 100;
        public Vector2 position = new Vector2(660, 70);
        public void Setup()
        {
            Icon = Graphics.LoadTexture("Assets/Icon.png");
        }
        public void Update()
        {
            //Draw Graphic "Icon" as the The visual to show which button to find
            Graphics.Scale = 0.1f;
            Graphics.Draw(Icon, position);
        }
    }
}
