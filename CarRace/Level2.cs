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
    class Level2 : State 
    {
       

        private Game1 game;

        Camera camera;
        //To call camera class 

        ContentManager Content;
        //To access content 

        List<Enemy> enemies = new List<Enemy>();
        //Create list to store enemies 


        private List<PowerUps> powerups = new List<PowerUps>();
        //List to store powerups 

        private List<Texture2D> PowerUpTextures;
        //List for powerup textures

        private double powerupspawntimer;
        //Spawn timer for power ups 

        private double powerinterval = 7f;
        //PowerUps ups will spawn at an interval of 7 seconds 

        private int maxPowerUps = 1;
        //Max number of powerups that can spawn at once 

        private Texture2D temp;
        //Healthbar texture 

        private Rectangle healthbarect;
        //Healthbar rectangle

        private List<Texture2D> _enemyTextures;
        //Store enemy texture 

        private int maxEnemies = 5;
        //Maximum enemies able to spawn on the screen at once 

        private float spawnTimer;
        //Enemy spawn timings

        private float SpawnInterval;
        //Random enemy spawn intervals

        private Texture2D gameOver;
        //For game ocer texture 

        private double gameOverTimer = 0;
        //Timer to see how long game over screen has been displayed 

        private const double GameOverDuration = 1.5;
        //Set the duration of game over screen to 1.5

        private Texture2D YouWin;
        //You win texture 

        private double YouWinTimer = 0;
        //Timer set to 0 

        private const double YouWinDuration = 1.5f;
        //For duration that YouWin texture loads 

        SpriteFont Font;
        //Font to draw coins 

        Player car;
        //Access player class 


        Tilemap tileMap;
        //Access tilemap class
        //
        Random random;
        //Random number generation 



        public Level2(Game1 game, GraphicsDevice graphicsDevice, ContentManager content, GraphicsDeviceManager graphicsDeviceManager) : base(game, graphicsDevice, content, graphicsDeviceManager)
        {
            Initialize();
            LoadContent();
        }
        protected void Initialize()
        {
            camera = new Camera();
            //Initialise camera

            random = new Random();
            //Initialise random number generation 

            enemies = new List<Enemy>();
            //Initialise enemy list 

            powerups = new List<PowerUps>();
            //Initialise power ups list 
        }
        protected void LoadContent()
        {

            gameOver = _content.Load<Texture2D>("GameOver (2)");

            YouWin = _content.Load<Texture2D>("YouWin (2)");

            Font = _content.Load<SpriteFont>("Font85");


            car = new Player(_content.Load<Texture2D>("New Piskel (3)"), new Rectangle(), 100);
            //Loading player texture 

            _enemyTextures = new List<Texture2D>
            {
                _content.Load<Texture2D>("fish (1)"),
                 _content.Load<Texture2D>("Whale 2"),
                  _content.Load<Texture2D>("turtle orig"),

            };
            //Load enemy textures 

            PowerUpTextures = new List<Texture2D>
            {
                _content.Load<Texture2D>("healthboost"),
                _content.Load<Texture2D>("resistance"),
                 _content.Load<Texture2D>("coin"),
            };
            //Load power up textures 


            temp = _content.Load<Texture2D>("health (5)");
            //Temp healthbar texture 



            //tileMap instance creation 

            int[,] map = new int[,]
            {
                #region tilemap
                

               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},
               {0, 0, 0, 0, 0, 0, 0, 0, 5, 4},


              
              







                #endregion
            };

            tileMap = new Tilemap(map, 32, 32, _content);
        }
        //Setting dimensions and getting textures from content 



        public override void Draw(GameTime gameTime, SpriteBatch _spriteBatch)
        {

            #region move


            _spriteBatch.Begin(transformMatrix: camera.Transform);
            //Draws the camera 

            tileMap.Draw(_spriteBatch);
            //Draws tilemap 

            if (car.GetHealth > 0)
            {
                car.Draw(_spriteBatch);

            }
            //Draws the player when health is bigger then zero

            foreach (var enemy in enemies)
            {
                enemy.Draw(_spriteBatch);
            }
            //Draws all spawned enemies with textures

            foreach (var powerup in powerups)
            {
                powerup.Draw(_spriteBatch);
            }
            //Draw powerups 

            _spriteBatch.End();
            #endregion

            #region stationary
            _spriteBatch.Begin();

            if (car.GetHealth > 0)
            {
                _spriteBatch.Draw(temp, healthbarect, Color.White);
            }
            //When player is still alive, and health is more then 0 then the health rectangle is drawn. 

            if (car.GetHealth <= 0)
            {
                _spriteBatch.Draw(gameOver, new Rectangle(0, 0, 800, 400), Color.White);
            }
            //If health is less then 0, game over screen is displayed. 

            if (car.CoinCount >= 5)
            {
                _spriteBatch.Draw(YouWin, new Rectangle(0, 0, 800, 400), Color.White);
            }

            car.StationaryDraw(_spriteBatch, this.Font, _content);

            _spriteBatch.End();
           
            #endregion

        }
       
        public override void PostUpdate(GameTime gameTime)
        {


        }



        public override void Update(GameTime gameTime)
        {

            car.Update(gameTime);
            //Updates player 

            camera.TrackPlayer(car, _graphicsDM);

            healthbarect = new Rectangle(50, 20, car.GetHealth + 2, 125);
            //Updates car health based on collision 

            #region enemy code
            //enemy spawning 
            spawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            //Update spawn timer

            if (spawnTimer >= SpawnInterval && enemies.Count < maxEnemies)
            //Check if its time to spawn an object 
            {
                int randomIndex = random.Next(_enemyTextures.Count);

                Texture2D randomTexture = _enemyTextures[randomIndex];
                //Pick a random texture 

                spawnTimer = 0f;
                //Reset spawnTimer 

                int spawnX = (int)car.GetPosition.X + 125;
                //enemy x spawning position so it spawns in front of the camera 

                int spawnY = random.Next(-25, 140);
                //random enemy y spawning position within boundaries

                SpawnInterval = (float)(random.NextDouble() * 2.0 + 1.3);
                //random spawn interval


                var newEnemy = new Enemy(randomTexture, new Vector2(spawnX, spawnY));

                enemies.Add(newEnemy);

                //creating and adding new enemy      
            }


            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var enemy = enemies[i];

                enemy.Update(gameTime);
                //Enemies updated constantly 

                if (enemy.IsOffScreen(_graphicsDM.PreferredBackBufferWidth, car))
                {
                    enemies.RemoveAt(i);
                    continue;
                }
                //Removes enemy when it goes off left hand side of screen 

                if (enemies[i].CheckCollision(car, enemy))
                {
                    enemies.RemoveAt(i);
                    car.GetHealth -= car.Damagetaken;
                    continue;
                }
            }
            //Removes enemy after collision with player 

            #endregion

            #region powerup code

            powerupspawntimer += gameTime.ElapsedGameTime.TotalSeconds;

            if (powerupspawntimer > powerinterval && powerups.Count < maxPowerUps)
            {

                powerupspawntimer = 0;
                //Resetting the spawn timer everytime the update method is updated 

                int indexrandom = random.Next(PowerUpTextures.Count);
                //Choosing a random texture for the powerup 

                Texture2D ptexture = PowerUpTextures[indexrandom];
                //Setting the random texture 

                int randomdistance = random.Next(200, 300);
                //Choosing a random distance 

                int xposition = (int)car.GetPosition.X + randomdistance;
                //X positon of powerup which is chosen based on random distance plus the car's X position at that moment 

                int yposition = random.Next(0, 144);
                //Y position of powerup

                //this chooses a random y position on the screen to spawn the power up on.

                var newpowerup = new PowerUps(new Vector2(xposition, yposition), ptexture);
                // Spawns new power up 

                powerups.Add(newpowerup);
                //Adding powerup to screen

            }


            for (int j = powerups.Count - 1; j >= 0; j--)
            {
                var power = powerups[j];
                //Enemies updated constantly 

                if (power.OffScreen(_graphicsDM.PreferredBackBufferWidth, car))
                {
                    powerups.RemoveAt(j);
                    continue;
                }
                //Removes enemy when it goes off left hand side of screen 

                if (powerups[j].TouchedPowerUp(car, power))
                {
                    if (power.boostTexture == PowerUpTextures[0])
                    //checks if the texture is the health texture and runs corresponding code
                    {
                        car.HealthBoost = true;
                    }
                    else
                    {

                    }


                    if (power.boostTexture == PowerUpTextures[2])
                    //checks if the texture is the coin texture and runs corresponding code
                    {
                        car.CoinCount++;
                        car.Coin = true;
                    }
                    else
                    {
                        car.CoinCount = car.CoinCount;
                        car.Coin = false;
                    }

                    powerups.RemoveAt(j);

                    continue;


                }
            }
            #endregion


            if (car.GetHealth <= 0)
            {
                gameOverTimer += gameTime.ElapsedGameTime.TotalSeconds;

                if (gameOverTimer > GameOverDuration)
                {
                    _game.ChangeState(new MenuState(_game, _graphicsDM.GraphicsDevice, _content, _graphicsDM));
                    gameOverTimer = 0;
                }
                //When health is 0, the game over timer is started and screen is displayed until duration is over. After this, the user will return
                //to menustate
            }


            if (car.CoinCount >= 5)
            {
                YouWinTimer += gameTime.ElapsedGameTime.TotalSeconds;

                if (YouWinTimer > YouWinDuration)
                {
                    YouWinTimer = 0;
                    _game.ChangeState(new MenuState(_game, _graphicsDM.GraphicsDevice, _content, _graphicsDM));
                    return;

                }
            }
        }



      
    }
}





    
