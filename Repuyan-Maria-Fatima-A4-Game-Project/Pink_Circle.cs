using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Pink_Circle
    {
        public Vector2 position;
        public Vector2 velocity;
        public Vector2 radius;
        public Texture2D PCircle;
        public int Size = 100;
        public void Setup()
        {
            //add the velocity to the Pink Circle
            velocity = Random.Direction() * 250;

            //load the texture for the Pink Circle
            PCircle = Graphics.LoadTexture("Assets/P_Circle.png");
        }
        public void Update()
        {
            position += velocity * Time.DeltaTime;
            //functions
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
            Graphics.Scale = 0.07f;
            Graphics.Draw(PCircle, position);
        }
    }
}
