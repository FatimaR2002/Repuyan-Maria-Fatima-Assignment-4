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
        public float scale = 0.3f;
        public Texture2D win;
        public void Setup()
        {
            win = Graphics.LoadTexture("Assets/Winner.png");
        }
        public void Update()
        {
            Graphics.Scale = scale;
            Graphics.Draw(win, position);
        }

    }

}
