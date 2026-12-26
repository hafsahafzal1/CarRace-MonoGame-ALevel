using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;

namespace CarRace
{
    public class Button : Component
    {
        private MouseState _currentMouse;
        private bool _isHovering;
        private MouseState _previousMouse;
        //Mouse state variables

        private Texture2D _texture;
        public Texture2D GetTexture
        {
            get { return _texture; }
        }
        //Get for button texture 

        private SpriteFont _font;
        public SpriteFont GetFont
        {
            get { return _font; }
        }
        //Get for font for button

        public event EventHandler Click;
        public bool Clicked { get; private set; }
        public Color PenColour { get; set; }
        public Vector2 Position { get; set; }

        public Rectangle Rectangle
        {
            get
            {
                return new Rectangle((int)Position.X, (int)Position.Y, _texture.Width, _texture.Height);
            }

        }
        //Get to return rectangle 
        public string Text { get; set; }
        //Get set for button text

        public bool IsEnabled { get; set; } = true;
        //Method to check if Level2 button is enabled

        public bool pressed = false;


        private Texture2D HowToPlay1;


        public Button(Texture2D texture, SpriteFont font)
            //Constructor to initalise button texture and font 
        {
            _texture = texture;
            _font = font;
            PenColour = Color.Black;
        }

        public override void Draw(GameTime gameTime, SpriteBatch _spriteBatch)
        {
            var colour = Color.White;

            if (_isHovering)
            colour = Color.Gray;

            _spriteBatch.Draw(_texture, Rectangle, colour);

            if (!string.IsNullOrEmpty(Text))
            {
                var x = (Rectangle.X + (Rectangle.Width / 2)) - (_font.MeasureString(Text).X / 2);
                var y = (Rectangle.Y + (Rectangle.Height / 2)) - (_font.MeasureString(Text).Y / 2);
                
                _spriteBatch.DrawString(_font, Text, new Vector2(x, y), PenColour);
               
                
            }

        }
        //Draw method to draw buttons

        public override void Update(GameTime gameTime)
        {
            _previousMouse = _currentMouse;
            _currentMouse = Mouse.GetState();
            //Gets mouse state 

            var mouseRectangle = new Rectangle(_currentMouse.X, _currentMouse.Y, 1, 1);

            _isHovering = false;

            if (mouseRectangle.Intersects(Rectangle))
            {
                _isHovering = true;
                //If mouse is over button, hovering which makes it grey 

                if (_currentMouse.LeftButton == ButtonState.Released && _previousMouse.LeftButton == ButtonState.Pressed)
                {
                    Click?.Invoke(this, new EventArgs());
                   
                }
            }

        }

        public void OnClick()
        {
            if (IsEnabled)
            {
                if (_currentMouse.LeftButton == ButtonState.Released && _previousMouse.LeftButton == ButtonState.Pressed)
                {
                    Click?.Invoke(this, new EventArgs());

                }

            }
        }
        //Method to allow level2 button to be clicked if is enabled = true(if level 1 has been won)
        
    }

}
