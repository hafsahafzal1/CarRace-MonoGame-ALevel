using System;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CarRace
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        public State _currentState { get; private set; }
        private State _nextState;
        public bool Level1Won { get; set; } = false;
        //Boolean to check whether player has won level 1 or not 

        
   
        public void ChangeState(State state)
            //Constructor to initialise state and method for changing state
        {
            _currentState = state;
          


        }
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            //To access content 
            IsMouseVisible = true;
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 400;
            //Setting width and height for game 
            _graphics.ApplyChanges();
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _currentState = new MenuState(this, _graphics.GraphicsDevice, Content, _graphics);

        }
        //Load content method which allows the first screen the user sees to be the MenuState Screem

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                Exit();
            }

            if (_nextState != null)
            {
                _currentState = _nextState;
                _nextState = null;
            }



            _currentState.Update(gameTime);
            _currentState.PostUpdate(gameTime);
        }
        //Update method to manage states 

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.SkyBlue);

            _currentState.Draw(gameTime, _spriteBatch);

            base.Draw(gameTime);
        }
        //Draw method for drawing states 
    }
}
