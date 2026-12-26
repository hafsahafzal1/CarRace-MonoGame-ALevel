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
    class Enemy
    {
        private Vector2 _position;
        //For enemy position
        public Texture2D _texture;
        //To store enemy texture
        private SpriteEffects _spriteEffects;
        //For sprite effects
        public List<Enemy> enemies = new List<Enemy>();
        //List to store randomly spawned enemies
      

        public Vector2 GetPosition
        {
            get { return _position; }
        }
        //Get used to return position
        private Rectangle rectangle;
        public Rectangle GetRectangle
        {
            get { return rectangle; }
        }
        //Get used to return rectangle 
        

        public Enemy(Texture2D texture, Vector2 startPosition)
            //Constructor to initialize enemy position and speed 
        {


            _position = startPosition;

            _spriteEffects = SpriteEffects.None;

            _texture = texture;

        }

        public void SetTexture(Texture2D texture)
            //Sets enemy texture 
        {
            _texture = texture;
        }


        public void Update(GameTime gameTime)
        {
            rectangle = new Rectangle((int)_position.X, (int)_position.Y, 194, 194);
            //Enemy position and dimension
            _position = new Vector2(_position.X, _position.Y);
            //Enemy position 
   
        }


        public bool IsOffScreen(int screenWidth, Player player)
        {
            return _position.X > player.GetPosition.X + screenWidth / 2 || _position.X < player.GetPosition.X - screenWidth / 2;
        }
        //Enemy is removed from the screen when it reaches the left edge 


        public void Draw(SpriteBatch _spriteBatch)
        {

            _spriteBatch.Draw(_texture, rectangle, Color.White);
            //Draws the enemy 
        }

        public bool CheckCollision(Player car, Enemy e)
        {
            int distanceX = Math.Abs((int)car.GetPosition.X - (int)e._position.X);
            int distanceY = Math.Abs((int)car.GetPosition.Y - (int)e._position.Y);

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


  



       