using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.Eventing.Reader;
using SharpDX.DirectWrite;
using Microsoft.Xna.Framework.Content;


namespace CarRace
{

    class Player 
    {
       
        public Texture2D texture;
        //Texture which represents the player's sprite

        private SpriteEffects _spriteEffects;
        //For sprite effects

        public Vector2 GetPosition
        {
            get { return _position; }
        }
        private Vector2 _position;
        //Gets and returns player position

        private Rectangle rectangle;
        public Rectangle GetRectangle
        {
            get { return rectangle; }
        }
        //Gets rectangle

        private int health = 120;
        //For player health 
        public int GetHealth
        {
            get { return health; }
            set { health = value; }
        }
        //Get to access and setting it

        private bool healthboost;
        //For healthboost powerup

        public bool HealthBoost
        {
            get { return healthboost; }
            set { healthboost = value; }
        }
        //Get and set to retrieve and set healthboost value to true/false 

        private bool resistanceboost;
        public bool ResistanceBoost
        {
            get { return resistanceboost; }
            set { resistanceboost = value; }
        }

        //Get to retrieve resistanceboost value 

        private double resistanceboostlength;
        //For the duration that this powerup lasts 

        private int damagetaken = 20;
        //Used for enemy and player collision to decrease health
        public int Damagetaken
        {
            get { return damagetaken;}
            set { damagetaken = value;}
        }

        //Get used to access it 
        //Setting it
    
        public State currentState
        {
            get { return _currentState; }
            set { _currentState = value; }
        }

        public int Level { get; private set; }
        public float Speed { get; private set; }

        Level2 Level2;

        public State _currentState;
        public GameState GameState;
        public State level2;

        public int CoinCount { get; set; } = 0;
        //Stores the coins accessed by player. Set to 0

        private bool coin;
        //Method to check if coin has been collided with 
        public bool Coin
        {
            get { return coin; }
            set { coin = value; }
        }
        //Get set to return true false and set value 


        private string errorMessage = "";
        //For invalid key entered 
        private double errorMessageTimer = 0;
        //To display error message for certain duration 

        public Player(Texture2D newTexture, Rectangle rectangle, int OnjHealth)
        //Constructor used to initialise the Player with a texture, rectangle and health
        {
            texture = newTexture;
            
            rectangle = new Rectangle();

            _position = new Vector2(340, 153);
            //Initialising the starting position of the player 

            _spriteEffects = SpriteEffects.None;
            //Ensuring no sprite effects applied

        }

        public void Draw(SpriteBatch _spriteBatch)
        //Draw method to draw the player sprite on the screen
        {
            _spriteBatch.Draw(texture, _position, null, Color.White, 0f, Vector2.Zero, 1f, _spriteEffects, 0f);
        }

        public void StationaryDraw(SpriteBatch _spriteBatch, SpriteFont f, ContentManager Content)
        {
            _spriteBatch.Draw(Content.Load<Texture2D>("coin"), new Rectangle(730, 17, 24, 24), Color.White);

         
            {
                _spriteBatch.DrawString(f, CoinCount.ToString(), new Vector2(760, 20), Color.Black);
                //Draws coin count

                _spriteBatch.DrawString(f, health.ToString(), new Vector2(57, 20), Color.Black);
                // Draws health

                if (!string.IsNullOrEmpty(errorMessage))
                {
                    _spriteBatch.DrawString(f, errorMessage, new Vector2(300, 20), Color.Red);
                }
                //Draws error message if invalid key entered 
            }
        }
        

        public void Update(GameTime gameTime)
        //Update method to handle user input 
        {
            

            var keyboardState = Keyboard.GetState();
            //Getting the key entered by the user 

            if (_position.Y < -45)
            {
                _position.Y = -45;
            }

            if (_position.Y > 149)
            {
                _position.Y = 149;
            }
            //For player boundaries, player can't go off the road. 

            if (keyboardState.IsKeyDown(Keys.Down))
            {
                _position.Y += 3f;
               
            }
            //If the user enters the "Down" key, the player position moves down 

            else if (keyboardState.IsKeyDown(Keys.Up))
            {
                _position.Y -= 3f;
            }
            //If the user enters "Up" key, the player position moves up

            Keys[] pressedKeys = keyboardState.GetPressedKeys();
            bool validKeyPressed = false;
            foreach (Keys key in pressedKeys)
            {
                if (key == Keys.Up || key == Keys.Down)
                {
                    validKeyPressed = true;
                    break;
                }
            }

            //Checks if user has pressed up or down

            if (!validKeyPressed && pressedKeys.Length > 0)
            {
                errorMessage = "Error, invalid key pressed";
                errorMessageTimer = 3.0;
            }

            if (errorMessageTimer > 0)
            {
                errorMessageTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            }
            else
            {
                errorMessage = "";
            }
            //If invalid key entered, displays error message 

            _position.X += 2f;
            //Player moves at constant velocity horizontally with a speed of 2f

            if (healthboost == true)
            {
                health = 120;
                healthboost = false;
            }
            //If player collides with healthboost powerup, health is reset back to 120

            if (coin == true)
            {
                CoinCount = CoinCount ++ ;
            }
            else
            {

            }
            //if the player collides with a coin, coin count incremented by one

            
            if (resistanceboost == true)
            {
                resistanceboostlength += gameTime.ElapsedGameTime.TotalSeconds;

                if (resistanceboostlength < 5)
                {
                    damagetaken = 10;
                }
                else
                {
                    damagetaken = 20;
                    resistanceboost = false;
                    resistanceboostlength = 0;
                }
                //If resistanceboost powerup collides with player, health is decreased by 10 for 5 seconds instead of 20

               
               
            }


        }

       
    }

}





