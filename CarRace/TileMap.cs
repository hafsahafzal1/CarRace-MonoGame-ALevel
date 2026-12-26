using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;


namespace CarRace
{
    class Tilemap
    {



        private Texture2D[] tileTextures;
        //Creating an array to store tile textures
        private int[,] map;
        //To store the tilemap 
        private int tileWidth;
        //Stores width of tile
        private int tileHeight;
        //Stores height of tile

        public int Width
        {
            get { return tileWidth; }
            set { this.tileWidth = value; }
        }
        //Gets the tileWidth and returns it 
        public int Height
        {
            get { return tileHeight; }
            set { this.tileHeight = value; }
        }
        //Gets the tileHeight and returns it 
        public Tilemap(int[,] map, int tileWidth, int tileHeight, ContentManager content)
        //Constructor to initialise my tilemap with a map, tilewidth, tileheight and allowing it to access the textures from content

        {

            this.map = map;
            this.tileWidth = tileWidth;
            this.tileHeight = tileHeight;
            LoadContent(content);
        }

        private void LoadContent(ContentManager content)
        //Loading my textures into an array 
        {
            tileTextures = new Texture2D[8];
            tileTextures[0] = content.Load<Texture2D>("Water");
            tileTextures[1] = content.Load<Texture2D>("grass (5)");
            tileTextures[2] = content.Load<Texture2D>("grey");
            tileTextures[3] = content.Load<Texture2D>("white");
            tileTextures[4] = content.Load<Texture2D>("sand");
            tileTextures[5] = content.Load<Texture2D>("Rectangle 1 (3)");
            tileTextures[6] = content.Load<Texture2D>("Image (5)");
            tileTextures[7] = content.Load<Texture2D>("C 2 (1)");







            //Stores them
        }

        public void Draw(SpriteBatch spriteBatch)
        //Draw method
        {
            for (int x = 0; x < map.GetLength(0); x++)
            {
                for (int y = 0; y < map.GetLength(1); y++)
                {
                    int textureIndex = map[x, y];
                    Texture2D texture = tileTextures[textureIndex];
                    Vector2 position = new Vector2(x * tileWidth, y * tileHeight);
                    //Ensuring its displayed correctly
                    spriteBatch.Draw(texture, position, Color.White);
                    //Drawing tilemap on the screen


                }
            }
        }
    }


}
