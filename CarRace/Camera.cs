using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CarRace
{
    class Camera
    {
        public Matrix Transform;
        //Matrix which creates translation
        private Vector2 pos;
        //Camera position
        public Vector2 Position
        {
            get { return pos; }
        }
        //returns player position
        public Matrix transform
        {
            get { return Transform; }
        }
        //returns transform
        public void TrackPlayer(Player car, GraphicsDeviceManager _graphics)
        {
            var position = Matrix.CreateTranslation(
                -car.GetPosition.X - (car.GetRectangle.Width / 2),
                -car.GetPosition.Y - (car.GetRectangle.Height / 2),
                0);

            //Method to track the player 

            var offset = Matrix.CreateTranslation(new Vector3(_graphics.PreferredBackBufferWidth / 2, _graphics.PreferredBackBufferHeight / 2, 0));

            Transform = position * offset;
            //Creates translation

        }
    }
}