using System;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;
using System.Text;

using MohawkGame2D;
using System.Drawing;

namespace MohawkGame2D
{
    public class PlaceHolder
    {
        public Color Pink = new Color("F8C8DC");
        public Vector2 position;
        public float radius;
        public Vector2 velocity;
        public Vector2 size;
        public int Size = 100;

        public void Setup()
        {
            velocity = Random.Direction() * 100;
        }

        public void Update()
        {
            position += velocity * Time.DeltaTime;
            //Functions 
            Render();
            Collisions();
        }
        public void Collisions()
        {
            //left and right edge 
            if (position.X < 150)
            {
                velocity.X *= -1;
                position.X = 150;
            }
            if (position.X > 650 - Size)
            {
                velocity.X *= -1;
                position.X = 650 - Size;
            }
            //up and down edge 
            if (position.Y < 150)
            {
                velocity.Y *= -1;
                position.Y = 150;
            }
            if (position.Y > 450 - Size)
            {
                velocity.Y *= -1;
                position.Y = 450 - Size;
            }
        }
        public void Render()
        {
            Draw.LineSize = 0f;
            Draw.FillColor = Pink;
            Draw.Rectangle(position, new Vector2(50,50));
        }           
    }
}

