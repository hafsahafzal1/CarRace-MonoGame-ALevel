using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System.Security.Cryptography.X509Certificates;

namespace CarRace
{
    public class HowToPlay : State
    {

        private Texture2D HowToPlay1;
        private double elapsedTime = 0;

        public HowToPlay(Game1 game, GraphicsDevice graphicsDevice, ContentManager content, GraphicsDeviceManager graphicsDeviceManager) : base(game, graphicsDevice, content, graphicsDeviceManager)
        {
            Initialize();
            LoadContent();
        }
        protected void Initialize()
        {
           
        }
        protected void LoadContent()
        {

            HowToPlay1 = _content.Load<Texture2D>("How To Play");

        }



        public override void Draw(GameTime gameTime, SpriteBatch _spriteBatch)
        {
            _spriteBatch.Begin();

            _spriteBatch.Draw(HowToPlay1, new Rectangle(0, 0, 800, 400), Color.White);

            _spriteBatch.End();
           
        }




        public override void PostUpdate(GameTime gameTime)
        {

        }



        public override void Update(GameTime gameTime)
        {
            elapsedTime += gameTime.ElapsedGameTime.TotalSeconds;

            if (elapsedTime >= 5)
            {
                _game.ChangeState(new MenuState(_game, _graphicsDM.GraphicsDevice, _content, _graphicsDM));
            }

        }

      }
   }







