using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using System.Drawing.Text;
using System.Reflection.Metadata;
using System.Drawing.Printing;


namespace CarRace
{
    public class MenuState : State
    {
        private List<Component> _components;
        //Varuable to access list that stores buttons
        Player car;

        private Texture2D locked;
        //Locked button texture

        private Texture2D buttonTexture;
        public Texture2D GetTexture
        {
            get { return buttonTexture; }
        }
        //Get to access buttonTexture 

        private SpriteFont buttonFont;
        public SpriteFont GetFont
        {
            get { return buttonFont; }
        }
        //Get to access buttonFont 

        private Button Level1Button;
        //new Game button

      

        private Button Level2Button;
        //Levels button

        private Button quitGameButton;
        //Quit game button 

        private Button HowToPlay;

        ContentManager content;
        //Access content 

        private double InstructionsTimer;

        private double InstructionsDuration = 2f;

        private Texture2D instructions;

        private Texture2D HowToPlay1;

        private bool pressed = false; 

        Game1 game;

          private bool Level1Pressed;
        private MouseState _currentMouse;
        private bool _isHovering;
        private MouseState _previousMouse;


        public MenuState(Game1 game, GraphicsDevice graphicsDevice, ContentManager content, GraphicsDeviceManager graphicsDeviceManager) : base (game, graphicsDevice, content, graphicsDeviceManager)
            //Constructor to initialise Game1, GraphicsDevice, ContentManager, GraphicsDeviceManager
        {

            buttonTexture = _content.Load<Texture2D>("buttonbutton");
            //Load button texture 

            locked = _content.Load<Texture2D>("buttonlocked3");
            //Load locked button texture 

            buttonFont = _content.Load<SpriteFont>("Font85");
            //Load button font

            instructions = _content.Load<Texture2D>("Untitled (5)");

            HowToPlay1 = _content.Load<Texture2D>("How To Play");


            Level1Button = new Button(buttonTexture, buttonFont)
            {
                Position = new Vector2(300, 50),
                Text = "Level 1",
               
            };

           Level1Button.Click += Level1Button_Click;
            //Creating new game button with position, text, button texture and button font 

            if (_game.Level1Won == false)
            {
                Level2Button = new Button(locked, buttonFont)
                {
                    Position = new Vector2(300, 150),
                    Text = "Level 2",
                    IsEnabled = _game.Level1Won
                };
            }
            //Loads the locked button texture if level 1 has not yet been won. 
            else
            {
                Level2Button = new Button(buttonTexture, buttonFont)
                {
                    Position = new Vector2(300, 150),
                    Text = "Level 2",
                    IsEnabled = _game.Level1Won
                };
            }

            

          Level2Button.Click += Level2Button_Click;
            //Creating levels button with position, text, button texture and button font 

            quitGameButton = new Button(buttonTexture, buttonFont)
            {
                Position = new Vector2(300, 250),
                Text = "Quit Game"
            };

            quitGameButton.Click += QuitGameButton_Click;
            //Creating quit game button with position, text, button texture and button font 


            HowToPlay = new Button(instructions, buttonFont)
            {
                Position = new Vector2(750, 10),
                Text = "",
                

            };

            HowToPlay.Click += HowToPlay_Click;

            _components = new List<Component>()
            {
                Level1Button,
                Level2Button,
                quitGameButton,
                HowToPlay,

            };
            //Initialising components list to store buttons 
           
        }

        private void QuitGameButton_Click(object sender, EventArgs e)
        {
            _game.Exit();
        }
        //When quit game is pressed, game shuts off
        private void Level2Button_Click(object sender, EventArgs e)
        {
            if (Level2Button.IsEnabled)
            {
                _game.ChangeState(new Level2(_game, _graphicsDevice, _content, _graphicsDM));
                
            }
        }

        //When level 2 button is clicked, if level 1 has been won, user is taken to level 2
        private void Level1Button_Click(object sender, EventArgs e)
        {
             
            _game.ChangeState(new GameState(_game, _graphicsDevice, _content, _graphicsDM));
            
        }
        //When new game is clicked, user is taken to level 1 

        private void HowToPlay_Click(object sender, EventArgs e)
        {
            _game.ChangeState(new HowToPlay(_game, _graphicsDevice, _content, _graphicsDM));


        }
        public override void Draw(GameTime gameTime, SpriteBatch _spriteBatch)
        {
            _spriteBatch.Begin();

            foreach (var component in _components)
            {
                  component.Draw(gameTime, _spriteBatch);
            }

            _spriteBatch.End();

           
        }
        //Draw method to display buttons with text and font and position

        protected void LoadContent()
        {
            buttonTexture = content.Load<Texture2D>("button2");
            //Load button texture 


            buttonFont = content.Load<SpriteFont>("Font85");
            //Load button font

            
        }
        public override void PostUpdate(GameTime gameTime)
        {
           
        }

        public override void Update(GameTime gameTime)
        {
            foreach (var component in _components)
            {
                component.Update(gameTime);
            }
            //Update method to constantly update 

            Level2Button.IsEnabled = _game.Level1Won;

            HowToPlay.Update(gameTime);

            
                   


         




        }

       
    }
}