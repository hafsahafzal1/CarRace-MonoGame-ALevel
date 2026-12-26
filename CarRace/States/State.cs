using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRace
{
    public abstract class State
    {
        protected ContentManager _content;
        //To access content
        protected GraphicsDevice _graphicsDevice;
        //To access graphics
        protected Game1 _game;
        //To access Game1 
        protected GraphicsDeviceManager _graphicsDM;
        //player variable



        public abstract void Draw(GameTime gameTime, SpriteBatch _spriteBatch);

        public abstract void PostUpdate(GameTime gameTime);

        public State(Game1 game, GraphicsDevice graphicsDevice, ContentManager content, GraphicsDeviceManager graphicsDeviceManager)
        //Constructor to initialise Game1, GraphicsDevice, ContentManager, GraphicsDeviceManager
        {
            _graphicsDevice = graphicsDevice;
            _content = content;
            _graphicsDM = graphicsDeviceManager;
            _game = game;
        }



        public abstract void Update(GameTime gameTime);


       
    }
}