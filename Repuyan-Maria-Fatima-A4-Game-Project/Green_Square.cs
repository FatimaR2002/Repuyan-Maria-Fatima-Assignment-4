using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Green_Square
    {
        public Vector2 position;
        public Vector2 velocity;
        public Vector2 radius;
        public Texture2D GSquare;
        public int Size = 100;
        public void Setup()
        {
            //add the velocity to the Green Square
            velocity = Random.Direction() * 300;
            //load the texture for the Green Square
            GSquare = Graphics.LoadTexture("Assets/G_Square.png");
        }
        public void Update()
        {
            position += velocity * Time.DeltaTime;
            //Functions
            Collisions();
            Render();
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
            Graphics.Scale = 0.060f;
            Graphics.Draw(GSquare, position);
        }

    }
}
