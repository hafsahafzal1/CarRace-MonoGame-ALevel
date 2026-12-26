using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;


namespace CarRace
{ 
    class PowerUps

    {
        private Vector2 position;
        //PowerUp position

        private Texture2D boostexture;

        public Texture2D boostTexture
        {
            get { return boostexture; }
        }
        //To access boostexture 

        private Rectangle boostrect;
        //Initialising rectangle of power up

      

        public PowerUps (Vector2 pos, Texture2D text)
        //Constructor used to initialise position and texture of the PowerUp
        {
            position = pos;

            boostexture = text;

            boostrect = new Rectangle((int)pos.X, (int)pos.Y, 64, 64); 
        }

        public bool OffScreen(int screenWidth, Player player)
        {
            return position.X > player.GetPosition.X + screenWidth / 2 || position.X < player.GetPosition.X - screenWidth / 2;
        }
        //Boolean method used to determine whether the power up is off screen or not so it can get removed. Calculated based on player position 
        public void Draw(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Draw(boostexture, boostrect, Color.White);
            //Draws the powerup 
        }

        public bool TouchedPowerUp(Player car, PowerUps p)
        {
            int distanceX = Math.Abs((int)car.GetPosition.X - (int)p.position.X);
            int distanceY = Math.Abs((int)car.GetPosition.Y - (int)p.position.Y);

            if (distanceX < 50 && distanceY < 50)
            {
                return true;
            }
            else
            {
                return false;
            }

            //Calculates the distances between enemy and player position. If they are within a 50 pixel range, collision occurs
            //Enemy removed from screen 
        }

    }
}
