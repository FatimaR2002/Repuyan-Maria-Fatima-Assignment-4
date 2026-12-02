using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Yellow_Flower
    {
        public Vector2 position;
        public Vector2 velocity;
        public Vector2 radius;
        public Texture2D YFlower;
        public int Size = 100;
        public void Setup()
        {
            //add the velocity to the Button1
            velocity = Random.Direction() * 300;

            //load the texture for the Yellow Flower
            YFlower = Graphics.LoadTexture("Assets/Y_Sun.png");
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
            Graphics.Scale = 0.1f;
            Graphics.Draw(YFlower, position);
        }
    }
}
