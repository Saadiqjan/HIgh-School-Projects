//Author: Saadiq Shahsamand
//File Name: Game1.cs
//Project Name: ParticleProject
//Creation Date: Oct. 17 2023
//Modified Date: Oct. 30 2023
//Description: A system of emitters and particles
using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using GameUtility;

namespace ParticleProject
{
    /// <summary>
    /// This is the main type for your game.
    /// </summary>
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        //public RNG to be used by all classes. e.g. Game1.rng.Next(1,11)
        public static Random rng = new Random();

        //Spritefonts for various forms of output
        private SpriteFont hudFont;
        private SpriteFont popUpFont;

        //Store the background image
        private Texture2D bgImg;

        //Store the emitter image
        private Texture2D emitterImg;      

        //Store the particle images
        private Texture2D[] smokeImgs = new Texture2D[2];
        private Texture2D meteorImg;
        private Texture2D meteorChunkImg;
        private Texture2D blankPartImg;
        private Texture2D bluePartImg;
        private Texture2D redPartImg;
        private Texture2D starImg;

        //Store the explosion and platform images
        private Texture2D explodeImg;
        private Texture2D brickImg;

        //Store the background rectangle
        private Rectangle bgRec;

        //Store input states
        private KeyboardState kb;
        private KeyboardState prevKb;
        private MouseState mouse;
        private MouseState prevMouse;

        //Store the screen dimensions
        private int screenWidth;
        private int screenHeight;

        //Store the game's paused state
        private bool paused = false;

        //forces Vectors, they can be directly added to combine them if needed
        public static Vector2 gravity = new Vector2(0, 9.8f);
        public static Vector2 wind = new Vector2(2f, 0);

        //Store the platforms
        private List<Platform> platforms = new List<Platform>();

        //Define List of all Emitters here (Thank you polymorphism!)
        private List<Emitter> emitters = new List<Emitter>();

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            IsMouseVisible = true;

            //Setup the screen dimensions
            graphics.PreferredBackBufferWidth = 1000;
            graphics.PreferredBackBufferHeight = 740;
            graphics.ApplyChanges();
            screenWidth = graphics.GraphicsDevice.Viewport.Width;
            screenHeight = graphics.GraphicsDevice.Viewport.Height;

            base.Initialize();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);

            //Load fonts
            hudFont = Content.Load<SpriteFont>("Fonts/HUDFont");
            popUpFont = Content.Load<SpriteFont>("Fonts/PopUpFont");

            //Load the background, emitter, platform and particle images
            bgImg = Content.Load<Texture2D>("Images/Backgrounds/GrassBG");
            emitterImg = Content.Load<Texture2D>("Images/Sprites/Box");
            meteorImg = Content.Load<Texture2D>("Images/Sprites/Meteor");
            meteorChunkImg = Content.Load<Texture2D>("Images/Sprites/MeteorChunk");
            smokeImgs[0] = Content.Load<Texture2D>("Images/Sprites/Smoke");
            smokeImgs[1] = Content.Load<Texture2D>("Images/Sprites/Smoke2");
            blankPartImg = Content.Load<Texture2D>("Images/Sprites/WhiteBall");
            bluePartImg = Content.Load<Texture2D>("Images/Sprites/BlueBall");
            redPartImg = Content.Load<Texture2D>("Images/Sprites/RedBall");
            starImg = Content.Load<Texture2D>("Images/Sprites/Star");
            explodeImg = Content.Load<Texture2D>("Images/Sprites/Explode");
            brickImg = Content.Load<Texture2D>("Images/Sprites/Brick");

            //Store the background rectangle
            bgRec = new Rectangle(0, 0, screenWidth, screenHeight);

            //Setup platforms for walls and floating platforms
            float brickScale = 0.25f;
            platforms.Add(new Platform(brickImg, 26, brickScale, 0, 0, false));                                                 //left wall
            platforms.Add(new Platform(brickImg, 26, brickScale, screenWidth - (int)(brickImg.Width * brickScale), 0, false));  //right wall
            platforms.Add(new Platform(brickImg, 10, 1f, 0, screenHeight - brickImg.Height, true));                             //floor

            platforms.Add(new Platform(brickImg, 4, 0.5f, 150, 500, true));                                                     //left platform
            platforms.Add(new Platform(brickImg, 2, 0.5f, 200, 400, false));

            platforms.Add(new Platform(brickImg, 1, 0.5f, 700, 590, false));                                                    //Hill
            platforms.Add(new Platform(brickImg, 2, 0.5f, 750, 540, false));
            platforms.Add(new Platform(brickImg, 3, 0.5f, 800, 490, false));
            platforms.Add(new Platform(brickImg, 2, 0.5f, 850, 540, false));
            platforms.Add(new Platform(brickImg, 1, 0.5f, 900, 590, false));

            platforms.Add(new Platform(brickImg, 10, 0.25f, 25, 108, true));                                                    //Water platform

            //Setup permanent mouse emitter
            emitters.Add(new Emitter(null, 0f, new Vector2(0, 0), Emitter.INFINITE, 50, 100, blankPartImg, 
                0.1f, 0.2f, 1000, 2000, 0, 360, 0, 100, gravity, Particle.BOWLING_BALL, Color.Green, false, true));

            //Setup permanent water emitter
            emitters.Add(new Emitter(emitterImg, 0.25f, new Vector2(38, 96), Emitter.INFINITE, 0, 10, bluePartImg, 
                0.1f, 0.25f, 3000, 4000, 330, 390, 250, 300, gravity, Particle.SPLAT_BALL, Color.White, true, true));
            emitters.Add(new Emitter(emitterImg, 0.25f, new Vector2(screenWidth / 2, 12), Emitter.INFINITE, 0, 10, bluePartImg,
                0.1f, 0.25f, 3000, 4000, 240, 300, 250, 300, gravity, Particle.SPLAT_BALL, Color.White, true, true));
            emitters.Add(new Emitter(emitterImg, 0.25f, new Vector2(963, 100), Emitter.INFINITE, 0, 10, bluePartImg,
                0.1f, 0.25f, 3000, 4000, 150, 210, 250, 300, gravity, Particle.SPLAT_BALL, Color.White, true, true));
            emitters.Add(new Emitter(emitterImg, 0.25f, new Vector2(825, 480), Emitter.INFINITE, 0, 10, bluePartImg,
                0.1f, 0.25f, 3000, 4000, 60, 120, 250, 300, gravity, Particle.SPLAT_BALL, Color.White, true, true));

            //Setup permanent smoke emitter
            emitters.Add(new Emitter(emitterImg, 0.25f, new Vector2(225, 388), Emitter.INFINITE, 0, 100, smokeImgs[0],
                0.3f, 0.5f, 2500, 3500, 75, 105, 100, 100, new Vector2(0.5f, -1.5f), 0f, Color.White, true, true));

            //Setup circular emitter
            emitters.Add(new Circular(new Vector2(500, 300), Emitter.INFINITE, 50, 100, blankPartImg, 0.1f, 0.3f, 2000, 3000, 0, 360, 
                100, 150, gravity, Particle.BOWLING_BALL, Color.Yellow, true, true, 100, GraphicsDevice, Color.AliceBlue, false));

            //Setup rectangular emitter
            emitters.Add(new Rectangular(new Vector2(150f, 400f), Emitter.INFINITE, 200, 100, GraphicsDevice, Color.Red, 50, 100, 
                blankPartImg, 0.1f, 0.3f, 2000, 3000, 0, 360, 100, 150, gravity, Particle.BOWLING_BALL, Color.Yellow, true, true, false));

            //Setup meteor emitter
            emitters.Add(new Meteor(new Vector2(screenWidth / 2, -5), Emitter.INFINITE, screenWidth, 10, GraphicsDevice, 25, 50, 1000, 2000, 
                meteorImg, meteorChunkImg, smokeImgs[1], 0.1f, 0.12f, 0.08f, 0.1f, 0.5f, 0.8f, 1800, 2000, 250, 290, 1, 2, gravity, Particle.SPLAT_BALL, Color.White, true, false, true));

            //Activate permanent emitters
            for (int i = 0; i < emitters.Count; i++)
            {
                emitters[i].SetState(Emitter.ACTIVE);
            }

            //Toogle is running for mouse emitter
            emitters[0].ToggleIsRunning();
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// game-specific content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Nothing here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            //Exit on the escape key
            if (kb.IsKeyDown(Keys.Escape)) Exit();

            //Update input devices
            prevKb = kb;
            prevMouse = mouse;
            kb = Keyboard.GetState();
            mouse = Mouse.GetState();

            //Toggle pause
            if (kb.IsKeyDown(Keys.P) && !prevKb.IsKeyDown(Keys.P))
            {
                paused = !paused;
            }

            //Only update and get input when simulation is not paused
            if (!paused)
            {
                //Ignite Bomb at mouse click location
                if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
                {
                    bool noCollision = true;
                    //Verify no platforms collide with the mouse's click location
                    for (int i = 0; i < platforms.Count; i++)
                    {
                        if (platforms[i].GetBoundingBox().Contains(mouse.Position))
                        {
                            noCollision = false;
                            break;
                        }
                    }

                    //No mouse collision with platforms was found, explosion is allowed
                    if (noCollision)
                    {
                        //Add an explosion of particles here to List of explosive emitters
                        emitters.Add(new Explosive(starImg, new Vector2(mouse.X, mouse.Y), 5000));
                    }
                }

                //Toggle water spouts
                if (kb.IsKeyDown(Keys.D1) && !prevKb.IsKeyDown(Keys.D1))    //Rightward spout with platform
                {
                    //Turn on/off left wall spout
                    emitters[1].ToggleIsRunning();
                    
                }
                if (kb.IsKeyDown(Keys.D2) && !prevKb.IsKeyDown(Keys.D2))    //Downward spout
                {
                    //Turn on/off top wall spout
                    emitters[2].ToggleIsRunning();

                }
                if (kb.IsKeyDown(Keys.D3) && !prevKb.IsKeyDown(Keys.D3))    //Leftward spout
                {
                    //Turn on/off right wall spout
                    emitters[3].ToggleIsRunning();

                }
                if (kb.IsKeyDown(Keys.D4) && !prevKb.IsKeyDown(Keys.D4))    //Upward Spout
                {
                    //Turn on/off bottom wall spout
                    emitters[4].ToggleIsRunning();
                }

                //Toggle Smoker
                if (kb.IsKeyDown(Keys.D5) && !prevKb.IsKeyDown(Keys.D5))    //Smoke emitter
                {
                    //Turn on/off smoker
                    emitters[5].ToggleIsRunning();
                }

                //Toggle the Circular, Rectangular and Line Emitters
                if (kb.IsKeyDown(Keys.D6) && !prevKb.IsKeyDown(Keys.D6))    //Circular Launcher
                {
                    //Turn on/off bottom wall spout
                    emitters[6].ToggleIsRunning();
                }
                if (kb.IsKeyDown(Keys.D7) && !prevKb.IsKeyDown(Keys.D7))    //Rectangular Launcher
                {
                    //Turn on/off rectangular launcher
                    emitters[7].ToggleIsRunning();
                }
                if (kb.IsKeyDown(Keys.D8) && !prevKb.IsKeyDown(Keys.D8))    //Meteor Launcher
                {
                    //Turn on/off bottom meteor emitter
                    emitters[8].ToggleIsRunning();
                }

                if (kb.IsKeyDown(Keys.Space) && !prevKb.IsKeyDown(Keys.Space))    //Show Launch indicators
                {
                    //Turn on/off bottom wall spout
                    emitters[6].ToggleShowLauncher();
                    emitters[7].ToggleShowLauncher();
                }

                //Set the mouse emitter to the mouse position
                emitters[0].SetPos(new Vector2(mouse.X, mouse.Y));
                

                //Update all emitters, removing them when completed
                for (int i = 0; i < emitters.Count; i++)
                {
                    emitters[i].Update(gameTime, platforms);
                    
                    if (emitters[i].GetState() == Emitter.DONE)
                    {
                        emitters.RemoveAt(i);
                    }
                }
            }

            base.Update(gameTime);
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            spriteBatch.Begin();

            //Draw the background
            spriteBatch.Draw(bgImg, bgRec, Color.White);

            //Draw all platforms
            for (int i = 0; i < platforms.Count; i++)
            {
                platforms[i].Draw(spriteBatch);
            }

            //Draw all emitters
            for (int i = 0; i < emitters.Count; i++)
            {
                emitters[i].Draw(spriteBatch);
            }

            spriteBatch.End();
            
            base.Draw(gameTime);
        }
    }
}
