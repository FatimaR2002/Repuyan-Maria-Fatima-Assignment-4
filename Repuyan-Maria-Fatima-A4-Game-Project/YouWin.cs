using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class YouWin
    {
        public Vector2 position;
        public Vector2 radius;
        public Vector2 velocity;
        public int Size = 100;
        public Texture2D Winner;
        public void Setup()
        {
            Winner = Graphics.LoadTexture("Assets/YouWin.png");
        }
        public void Update()
        {
            Graphics.Draw(Winner, position);
        }
    }

}
