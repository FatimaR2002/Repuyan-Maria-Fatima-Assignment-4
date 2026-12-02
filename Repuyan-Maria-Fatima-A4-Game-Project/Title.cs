using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Title
    {
        public string TitleScreen = "Cute as a Button";
        public Vector2 position = new Vector2(258, 100);
        Font Seamstress = Text.LoadFont("Assets/Seamstress.otf");
        public void Setup()
        {
            Text.Font = Seamstress;
        }
        public void Update()
        {
            //Draw String "Cute as a Button" as the In-Game Title Screen 
      
            Text.Draw(TitleScreen, position);
        }
    }
}
