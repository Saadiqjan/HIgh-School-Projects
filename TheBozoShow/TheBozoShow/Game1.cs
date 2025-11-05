//Author: Saadiq Shahsamand
//File Name: Game1.cs
//Project Name: TheBozoShow
//Creation Date: Nov. 23 2022
//Modified Date: Dec. 4 2022
//Description: a game that involves the player attempting to throw a ball into buckets in order to gain points

using Animation2D;
using Helper;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TheBozoShow
{
    /// <summary>
    /// This is the main type for your game.
    /// </summary>
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        //Store integers to represent each game state
        const int MENU = 0;
        const int SCORES = 1;
        const int GAMEPLAY = 2;
        const int PAUSE = 3;
        const int ENDGAME = 4;

        //Store integers to represent each background
        const int BG_MENU = 0;
        const int BG_SCORES = 1;
        const int BG_GAMEPLAY = 2;
        const int BG_ENDGAME = 3;

        //Store integers to represent each backgroud song
        const int BGM_MENU = 0;
        const int BGM_GAMEPLAY = 1;
        const int BGM_ENDGAME = 2;

        //Store integers to represent each button
        const int BTN_EASY = 0;
        const int BTN_HARD = 1;
        const int BTN_HIGHSORE = 2;
        const int BTN_EXIT = 3;
        const int BTN_MENU = 4;
        const int BTN_RESUME = 5;

        //Store integers to represent each bucket
        const int RED_BUCKET = 0;
        const int GREEN_BUCKET = 1;
        const int BLUE_BUCKET = 2;

        //Store integers to represent wind direction
        const int WIND_NONE = 0;
        const int WIND_RIGHT = 1;
        const int WIND_LEFT = 2;

        //Store integers to represent each hud elemet
        const int HUD_SCORE = 0;
        const int HUD_HIGHSORE = 1;
        const int HUD_STREAK = 2;
        const int HUD_TRIES = 3;
        const int HUD_SPEED = 4;
        const int HUD_ANGLE = 5;
        const int HUD_SHOTCLOCK = 6;

        //Store gravity
        const float GRAVITY = (float)(9.81 / 60);

        //Store the current game state
        int gameState = MENU;

        //Store screen dimensions
        int screenWidth;
        int screenHeight;

        //Set up rng
        Random rng = new Random();

        //Store the mouse state
        MouseState mouse;
        MouseState prevMouse;

        //Store the keyboard state
        KeyboardState kb;
        KeyboardState prevKb;

        //Store the angle that the ball will be thrown at
        float angleDeg;
        float angleRad;
        float rotateAngDeg;
        float rotateAngRad;

        //Store the ball speed
        float ballSpeed = 5f;
        float ballSpeedX;
        float ballSpeedY;
        float ballIncreaseSpd = 0.3f;

        //Store shot clock timer
        Timer shotClock;

        //Store wind speed
        float windSpeed;

        //Represents if the ball is in motion or not
        bool isBallMoving = false;

        //Represents if the player is playing in hard mode or not
        bool hardMode;

        //Store the number of tries the player has left
        int numTries = 5;

        //Store the players score
        int score;

        //Store the players streak
        int streak;

        //Store high sores
        int highScoreEasy;
        int highScoreHard;

        //Store font for text
        SpriteFont textFont;
        SpriteFont mediumFont;
        SpriteFont titleFont;

        //Store vector2s for HUD tet position
        Vector2[] hudTextPos = new Vector2[7]; 

        //Store background music
        Song[] bgm = new Song[3];

        //Store sounnd effects
        SoundEffect splash;
        SoundEffect buttonClick;

        //Store splash animation texture
        Texture2D splashImg;

        //Store splash animation
        Animation[] splashAnim = new Animation[3];

        //Store splash animation positions
        Vector2[] splashPos = new Vector2[3];

        //Store background image textures
        Texture2D[] backgroundImgs = new Texture2D[4];

        //Store background image rectangles
        Rectangle[] backgroundRecs = new Rectangle[4];

        //Store button textures
        Texture2D[] buttonsImgs = new Texture2D[6];

        //Store button rectangles
        Rectangle[] buttonsRecs = new Rectangle[6];

        //Store the bucket textures
        Texture2D[] bucketImgs = new Texture2D[3];

        //Store the bucket rectangles
        Rectangle[] bucketRecs = new Rectangle[3];

        //Store the rectagles of each blank
        Rectangle[] blankRecs = new Rectangle[3];

        //Store textures to represent wind direction
        Texture2D[] windImgs = new Texture2D[3];

        //Store rectangles for images representing wind direction
        Rectangle[] windRecs = new Rectangle[3];

        //Store the ball texture
        Texture2D ballImg;

        //Store the ball rectangle
        Rectangle ballRec;
        Vector2 ballStartPos;

        //Store the ball true position
        Vector2 ballPos;

        //Store the trajectory arrow texture
        Texture2D arrowImg;

        //Store the trajectory arrow rectangle 
        Rectangle arrowRec;

        //Store the origin of the trajectory arrow
        Vector2 arrowOriginPos;

        //Store the power meter texture
        Texture2D powerMeterImg;
        Texture2D powerBarImg;

        //Store the power meter rectanlge
        Rectangle powerMeterRec;
        Rectangle powerBarRec;

        //Store tint rectangle
        GameRectangle tint;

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
            //Change the screen dimensions
            this.graphics.PreferredBackBufferWidth = 800;
            this.graphics.PreferredBackBufferHeight = 600;

            //Make the mouse visible
            IsMouseVisible = true;

            //Apply graphical changes
            graphics.ApplyChanges();

            //Retrieve the screen dimensions
            screenWidth = this.GraphicsDevice.Viewport.Width;
            screenHeight = this.GraphicsDevice.Viewport.Height;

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
            
            // TODO: use this.Content to load your game content here
            //Set angle to 10 degrees
            angleDeg = 10;
            angleRad = angleDeg * (float)(Math.PI / 180);

            //Set rotation angle to 350 degrees
            rotateAngDeg = 350;
            rotateAngRad = rotateAngDeg * (float)(Math.PI / 180);

            //Load in the text font
            textFont = Content.Load<SpriteFont>("Fonts/TextFont");
            mediumFont = Content.Load<SpriteFont>("Fonts/MediumFont");
            titleFont = Content.Load<SpriteFont>("Fonts/TitleFonts");

            //Load in background music
            bgm[BGM_MENU] = Content.Load<Song>("Audio/BGM/EntryOfTheGladiators");
            bgm[BGM_GAMEPLAY] = Content.Load<Song>("Audio/BGM/RingMasterOverture");
            bgm[BGM_ENDGAME] = Content.Load<Song>("Audio/BGM/MenuMusic");

            //Load in sound effects
            splash = Content.Load<SoundEffect>("Audio/SFX/Splash");
            buttonClick = Content.Load<SoundEffect>("Audio/SFX/ButtonClick");

            //Set background music volume
            MediaPlayer.Volume = 0.3f;

            //Loop background music
            MediaPlayer.IsRepeating = true;

            //Load in shot clock
            shotClock = new Timer(15000, false);

            //Load splash animation texture
            splashImg = Content.Load<Texture2D>("Images/Sprites/Splash");

            //Load in background image textures
            backgroundImgs[BG_MENU] = Content.Load<Texture2D>("Images/Backgrounds/MenuBG");
            backgroundImgs[BG_SCORES] = Content.Load<Texture2D>("Images/Backgrounds/HighScoreBG");
            backgroundImgs[BG_GAMEPLAY] = Content.Load<Texture2D>("Images/Backgrounds/CircusBG");
            backgroundImgs[BG_ENDGAME] = Content.Load<Texture2D>("Images/Backgrounds/EndGameBG");

            //Load in button textures
            buttonsImgs[BTN_EASY] = Content.Load<Texture2D>("Images/Sprites/BtnEasy");
            buttonsImgs[BTN_HARD] = Content.Load<Texture2D>("Images/Sprites/BtnHard");
            buttonsImgs[BTN_HIGHSORE] = Content.Load<Texture2D>("Images/Sprites/BtnHighscores");
            buttonsImgs[BTN_EXIT] = Content.Load<Texture2D>("Images/Sprites/BtnExit");
            buttonsImgs[BTN_MENU] = Content.Load<Texture2D>("Images/Sprites/BtnMenu");
            buttonsImgs[BTN_RESUME] = Content.Load<Texture2D>("Images/Sprites/BtnResume");

            //Load in bucket textures
            bucketImgs[RED_BUCKET] = Content.Load<Texture2D>("Images/Sprites/RedBucket");
            bucketImgs[GREEN_BUCKET] = Content.Load<Texture2D>("Images/Sprites/GreenBucket");
            bucketImgs[BLUE_BUCKET] = Content.Load<Texture2D>("Images/Sprites/BlueBucket");

            //Load in wind direction textures
            windImgs[WIND_NONE] = Content.Load<Texture2D>("Images/Sprites/NoWind");
            windImgs[WIND_RIGHT] = Content.Load<Texture2D>("Images/Sprites/WindArrowRight");
            windImgs[WIND_LEFT] = Content.Load<Texture2D>("Images/Sprites/WindArrowLeft");

            //Load splash animation texture
            splashImg = Content.Load<Texture2D>("Images/Sprites/Splash");

            //Load in the ball texture
            ballImg = Content.Load<Texture2D>("Images/Sprites/ball");

            //Load in the trajectory arrow texture
            arrowImg = Content.Load<Texture2D>("Images/Sprites/TrajectoryArrow4");

            //Load in the power meter texture
            powerMeterImg = Content.Load<Texture2D>("Images/Sprites/PowerMeter");
            powerBarImg = Content.Load<Texture2D>("Images/Sprites/PowerBar");

            //Load in background image rectangles
            backgroundRecs[BG_MENU] = new Rectangle(0, 0, screenWidth, screenHeight);
            backgroundRecs[BG_SCORES] = new Rectangle(200, 0, (int)(screenWidth * 0.5), screenHeight);
            backgroundRecs[BG_GAMEPLAY] = new Rectangle(0, 0, screenWidth, screenHeight);
            backgroundRecs[BG_ENDGAME] = new Rectangle(0, 0, screenWidth, screenHeight);

            //Load in button rectangles
            buttonsRecs[BTN_EASY] = new Rectangle((int)(400 - buttonsImgs[BTN_EASY].Width * 0.5), 275, buttonsImgs[BTN_EASY].Width, buttonsImgs[BTN_EASY].Height);
            buttonsRecs[BTN_HARD] = new Rectangle((int)(400 - buttonsImgs[BTN_HARD].Width * 0.5), 350, buttonsImgs[BTN_HARD].Width, buttonsImgs[BTN_HARD].Height);
            buttonsRecs[BTN_HIGHSORE] = new Rectangle((int)(400 - buttonsImgs[BTN_HIGHSORE].Width * 0.5), 425, buttonsImgs[BTN_HIGHSORE].Width, buttonsImgs[BTN_HIGHSORE].Height);
            buttonsRecs[BTN_EXIT] = new Rectangle((int)(400 - buttonsImgs[BTN_EXIT].Width * 0.5), 500, buttonsImgs[BTN_EXIT].Width, buttonsImgs[BTN_EXIT].Height);
            buttonsRecs[BTN_MENU] = new Rectangle((int)(400 - buttonsImgs[BTN_MENU].Width * 0.5), 500, buttonsImgs[BTN_MENU].Width, buttonsImgs[BTN_MENU].Height);
            buttonsRecs[BTN_RESUME] = new Rectangle((int)(400 - buttonsImgs[BTN_RESUME].Width * 0.5), 300, buttonsImgs[BTN_RESUME].Width, buttonsImgs[BTN_RESUME].Height);

            //Load in bucket rectangles
            bucketRecs[RED_BUCKET] = new Rectangle(410, 435, bucketImgs[RED_BUCKET].Width, bucketImgs[RED_BUCKET].Height);
            bucketRecs[GREEN_BUCKET] = new Rectangle(580, 465, bucketImgs[GREEN_BUCKET].Width, bucketImgs[GREEN_BUCKET].Height);
            bucketRecs[BLUE_BUCKET] = new Rectangle(710, 510, bucketImgs[BLUE_BUCKET].Width, bucketImgs[BLUE_BUCKET].Height);

            //Load in blank rectangles
            blankRecs[RED_BUCKET] = new Rectangle(410, 445, bucketRecs[RED_BUCKET].Width, (int)(bucketRecs[RED_BUCKET].Height * 0.2));
            blankRecs[GREEN_BUCKET] = new Rectangle(580, 470, bucketRecs[GREEN_BUCKET].Width, (int)(bucketRecs[GREEN_BUCKET].Height * 0.2));
            blankRecs[BLUE_BUCKET] = new Rectangle(710, 513, bucketRecs[BLUE_BUCKET].Width, (int)(bucketRecs[BLUE_BUCKET].Height * 0.2));

            //Load in wind direction rectangles
            windRecs[WIND_NONE] = new Rectangle(700, 150, windImgs[WIND_NONE].Width, windImgs[WIND_NONE].Height);
            windRecs[WIND_RIGHT] = new Rectangle(700, 150, windImgs[WIND_RIGHT].Width, windImgs[WIND_RIGHT].Height);
            windRecs[WIND_LEFT] = new Rectangle(700, 150, windImgs[WIND_LEFT].Width, windImgs[WIND_LEFT].Height);

            //Load in the ball rectangle
            ballStartPos = new Vector2(30, 530);
            ballRec = new Rectangle((int)ballStartPos.X, (int)ballStartPos.Y, (int)(ballImg.Width * 0.1), (int)(ballImg.Height * 0.1));
            ballPos = new Vector2(ballRec.X, ballRec.Y);

            //Load in the trajectory arrow rectangle
            arrowRec = new Rectangle(ballRec.Center.X, ballRec.Center.Y,arrowImg.Width, arrowImg.Height);

            //Create origin for trajectory arrow
            arrowOriginPos = new Vector2(0, (float)(arrowImg.Height * 0.5));

            //Load in the power meter rectangle
            powerMeterRec = new Rectangle(10, 340, (int)(powerMeterImg.Width * 0.65), (int)(powerMeterImg.Height * 0.65));
            powerBarRec = new Rectangle(10, powerMeterRec.Y + (int)(powerMeterRec.Height * 0.75), powerMeterRec.Width, (int)(powerMeterRec.Height * 0.25));

            //Load in vector2 positions for hud elements
            hudTextPos[HUD_SCORE] = new Vector2(20, 20);
            hudTextPos[HUD_HIGHSORE] = new Vector2(hudTextPos[HUD_SCORE].X, hudTextPos[HUD_SCORE].Y + 40);
            hudTextPos[HUD_STREAK] = new Vector2(hudTextPos[HUD_SCORE].X, hudTextPos[HUD_SCORE].Y + 80);
            hudTextPos[HUD_SHOTCLOCK] = new Vector2(hudTextPos[HUD_SCORE].X, hudTextPos[HUD_SCORE].Y + 120);
            hudTextPos[HUD_TRIES] = new Vector2(650, 20);
            hudTextPos[HUD_SPEED] = new Vector2(hudTextPos[HUD_TRIES].X, hudTextPos[HUD_TRIES].Y + 40);
            hudTextPos[HUD_ANGLE] = new Vector2(hudTextPos[HUD_TRIES].X, hudTextPos[HUD_TRIES].Y + 80);

            //Load in splash positions
            splashPos[RED_BUCKET] = new Vector2(bucketRecs[RED_BUCKET].X, bucketRecs[RED_BUCKET].Y - 70);
            splashPos[GREEN_BUCKET] = new Vector2(bucketRecs[GREEN_BUCKET].X, bucketRecs[GREEN_BUCKET].Y - 50);
            splashPos[BLUE_BUCKET] = new Vector2(bucketRecs[BLUE_BUCKET].X, bucketRecs[BLUE_BUCKET].Y - 30);

            //Load in splash animations
            splashAnim[RED_BUCKET] = new Animation(splashImg, 9, 5, 45, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 1, splashPos[RED_BUCKET], 1f, false);
            splashAnim[GREEN_BUCKET] = new Animation(splashImg, 9, 5, 45, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 1, splashPos[GREEN_BUCKET], 1f, false);
            splashAnim[BLUE_BUCKET] = new Animation(splashImg, 9, 5, 45, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 1, splashPos[BLUE_BUCKET], 1f, false);

            //Adjust splash animation sizes and position
            splashAnim[RED_BUCKET].destRec.Width = bucketRecs[RED_BUCKET].Width;
            splashAnim[RED_BUCKET].destRec.Height = (int)(bucketRecs[RED_BUCKET].Width * 0.835);
            splashAnim[GREEN_BUCKET].destRec.Width = bucketRecs[GREEN_BUCKET].Width;
            splashAnim[GREEN_BUCKET].destRec.Height = (int)(bucketRecs[GREEN_BUCKET].Width * 0.835);
            splashAnim[BLUE_BUCKET].destRec.Width = bucketRecs[BLUE_BUCKET].Width;
            splashAnim[BLUE_BUCKET].destRec.Height = (int)(bucketRecs[BLUE_BUCKET].Width * 0.835);

            //Load in tint
            tint = new GameRectangle(GraphicsDevice, 0, 0, screenWidth, screenHeight);
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// game-specific content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            // TODO: Add your update logic here

            //Retrieve the mouse state
            prevMouse = mouse;
            mouse = Mouse.GetState();

            //Retrieve keyboard state
            prevKb = kb;
            kb = Keyboard.GetState();

            //Execute the appropriate update code based on the current game state
            switch(gameState)
            {
                case MENU:
                    MenuUpdate();
                    break;
                case SCORES:
                    ScoresUpdate();
                    break;
                case GAMEPLAY:
                    GameplayUpdate(gameTime);
                    break;
                case PAUSE:
                    PauseUpdate();
                    break;
                case ENDGAME:
                    EndgameUpdate();
                    break;
            }

            base.Update(gameTime);
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.IndianRed);

            // TODO: Add your drawing code here
            spriteBatch.Begin();

            //Execute the appropriate draw code based on the current game state
            switch (gameState)
            {
                case MENU:
                    MenuDraw();
                    break;
                case SCORES:
                    ScoresDraw();
                    break;
                case GAMEPLAY:
                    GameplayDraw();
                    break;
                case PAUSE:
                    GameplayDraw();
                    PauseDraw();
                    break;
                case ENDGAME:
                    EndgameDraw();
                    break;
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }

        //Pre: None
        //Post: None
        //Desc: Update code for the menu state
        private void MenuUpdate()
        {
            //Play background music
            if (MediaPlayer.State != MediaState.Playing)
            {
                MediaPlayer.Play(bgm[BGM_MENU]);
            }

            //Check if user clicked
            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                //Check if user clicked over a button and perform appropriate actions
                if (buttonsRecs[BTN_EASY].Contains(mouse.Position))
                {
                    //Stop background music
                    MediaPlayer.Stop();

                    //Play sound effect
                    buttonClick.CreateInstance().Play();

                    //Set hard mode to false
                    hardMode = false;

                    //Reset game
                    ResetGame();

                    //Take user to game
                    gameState = GAMEPLAY;
                }
                else if (buttonsRecs[BTN_HARD].Contains(mouse.Position))
                {
                    //Stop background music
                    MediaPlayer.Stop();

                    //Play sound effect
                    buttonClick.CreateInstance().Play();

                    //Set hard mode to true
                    hardMode = true;

                    //Reset game
                    ResetGame();

                    //Take user to game
                    gameState = GAMEPLAY;
                }
                else if (buttonsRecs[BTN_HIGHSORE].Contains(mouse.Position))
                {
                    //Play sound effect
                    buttonClick.CreateInstance().Play();

                    //Take user to score board
                    gameState = SCORES;
                }
                else if (buttonsRecs[BTN_EXIT].Contains(mouse.Position))
                {
                    //Play sound effect
                    buttonClick.CreateInstance().Play();

                    //Exit the game
                    Exit();
                }
            }
        }

        //Pre: None
        //Post: None
        //Desc: Draw code for the menu state
        private void MenuDraw()
        {
            //Draw the background image
            spriteBatch.Draw(backgroundImgs[BG_MENU], backgroundRecs[BG_MENU], Color.White);

            //Draw menu buttons
            spriteBatch.Draw(buttonsImgs[BTN_EASY], buttonsRecs[BTN_EASY], Color.White);
            spriteBatch.Draw(buttonsImgs[BTN_HARD], buttonsRecs[BTN_HARD], Color.White);
            spriteBatch.Draw(buttonsImgs[BTN_HIGHSORE], buttonsRecs[BTN_HIGHSORE], Color.White);
            spriteBatch.Draw(buttonsImgs[BTN_EXIT], buttonsRecs[BTN_EXIT], Color.White);
        }

        //Pre: None
        //Post: None
        //Desc: Update code for the scores state
        private void ScoresUpdate()
        {
            //Check if user clicked
            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                //CHeck is use clicked the menu button
                if (buttonsRecs[BTN_MENU].Contains(mouse.Position))
                {
                    //Play sound effect
                    buttonClick.CreateInstance().Play();

                    //Return user back to the menu
                    gameState = MENU;
                }
            }
        }

        //Pre: None
        //Post: None
        //Desc: Draw code for the scores state
        private void ScoresDraw()
        {
            //Draw the background images
            spriteBatch.Draw(backgroundImgs[BG_SCORES], backgroundRecs[BG_SCORES], Color.White);

            //Draw the menu button
            spriteBatch.Draw(buttonsImgs[BTN_MENU], buttonsRecs[BTN_MENU], Color.White);

            //Display the high scores 
            DrawCenteredText(mediumFont, "EASY", new Vector2(0, 30), Color.Brown);
            DrawCenteredText(mediumFont, "HARD", new Vector2(0, 230), Color.Brown);
            DrawCenteredText(textFont, "High Score: " + highScoreEasy, new Vector2(0, 130), Color.BlueViolet);
            DrawCenteredText(textFont, "High Score: " + highScoreHard, new Vector2(0, 330), Color.BlueViolet);
        }

        //Pre: None
        //Post: None
        //Desc: Update code for the gameplay state
        private void GameplayUpdate(GameTime gameTime)
        {
            //Play background music
            if (MediaPlayer.State != MediaState.Playing)
            {
                MediaPlayer.Play(bgm[BGM_GAMEPLAY]);
            }

            //Update animations
            splashAnim[RED_BUCKET].Update(gameTime);
            splashAnim[GREEN_BUCKET].Update(gameTime);
            splashAnim[BLUE_BUCKET].Update(gameTime);

            //Update timer
            shotClock.Update(gameTime.ElapsedGameTime.TotalMilliseconds);

            //Check if player is in hard mode
            if (hardMode == true)
            {
                //Activate timer
                shotClock.Activate();
            }

            ////////////////////
            /// Handle Input ///
            ////////////////////

            //Check if player pauses the game
            if (kb.IsKeyDown(Keys.Escape) && !prevKb.IsKeyDown(Keys.Escape))
            {
                //Pause the game
                gameState = PAUSE;
            }


            //Check to see if the ball is not moving
            if (isBallMoving == false)
            {

                //Check which arrow key the user clicks and perform the appropriate action
                if (kb.IsKeyDown(Keys.Down))
                {
                    //Dencrease the angle
                    rotateAngDeg += 2;
                    angleDeg -= 2;

                    //Stop the angle from going below 10
                    if (rotateAngDeg >= 350)
                    {
                        rotateAngDeg = 350;
                    }
                    if (angleDeg <= 10)
                    {
                        angleDeg = 10;
                    }
                }
                else if (kb.IsKeyDown(Keys.Up))
                {
                    //Increase the angle
                    rotateAngDeg -= 2;
                    angleDeg += 2;

                    //Stop the angle from going above 90
                    if (rotateAngDeg <= 270)
                    {
                        rotateAngDeg = 270;
                    }
                    if (angleDeg >= 90)
                    {
                        angleDeg = 90;
                    }
                }

                //Check if player is in hard mode or not
                if (hardMode == false)
                {
                    if (kb.IsKeyDown(Keys.Right))
                    {
                        //Increase ball speed
                        ballSpeed += 0.3f;

                        //Stop the ball speed from going above 20
                        if (ballSpeed > 20)
                        {
                            ballSpeed = 20;
                        }
                    }
                    else if (kb.IsKeyDown(Keys.Left))
                    {
                        //Decrease the ball speed
                        ballSpeed -= 0.3f;

                        //Stop the ball speed from going below 5
                        if (ballSpeed < 5)
                        {
                            ballSpeed = 5;
                        }
                    }
                }
                else
                {
                    //Increase/decrease power
                    ballSpeed += ballIncreaseSpd;

                    //reverse diretion i speed reaches either 5 or 20
                    if (ballSpeed > 20)
                    {
                        ballIncreaseSpd *= -1;
                    }
                    else if (ballSpeed < 5)
                    {
                        ballIncreaseSpd *= -1;
                    }
                }

                //Check if user launches the ball
                if (kb.IsKeyDown(Keys.Space) || shotClock.IsFinished() == true)
                {
                    //Set true so ball starts moving
                    isBallMoving = true;

                    //Stop the shot clock
                    shotClock.Deactivate();

                    //Calculate the balls X and Y speeds
                    ballSpeedY = (float)(ballSpeed * Math.Sin(angleRad));
                    ballSpeedX = (float)(ballSpeed * Math.Cos(angleRad));
                }

                //Adjust power bar to match ball speed
                powerBarRec.Y = (int)(powerMeterRec.Y + (powerMeterRec.Height - powerMeterRec.Height * (ballSpeed / 20)));
                powerBarRec.Height = (int)(powerMeterRec.Height * (ballSpeed / 20));

                //Convert degrees to radians
                angleRad = angleDeg * (float)(Math.PI / 180);
                rotateAngRad = rotateAngDeg * (float)(Math.PI / 180);
            }

            ///////////////////////
            /// Handle Movement ///
            ///////////////////////

            //Check if ball should be moving
            if (isBallMoving == true)
            {
                //Update ball position
                ballSpeedY -= GRAVITY;
                ballSpeedX += windSpeed;
                ballPos.X += ballSpeedX;
                ballPos.Y -= ballSpeedY;
                ballRec.X = (int)ballPos.X;
                ballRec.Y = (int)ballPos.Y;
            }

            /////////////////////////
            /// Handle Collisions ///
            /////////////////////////

            //Check if the ball lands in any of the buckets
            if (ballRec.Intersects(blankRecs[RED_BUCKET]))
            {
                //Play sound effect
                splash.CreateInstance().Play();

                //Increase streak
                streak += 1;

                //Increase score
                score += 100 * streak;

                //Animate splash
                splashAnim[RED_BUCKET].isAnimating = true;

                //Reset ball
                ResetBall();
            }
            else if (ballRec.Intersects(blankRecs[GREEN_BUCKET]))
            {
                //Play sound effect
                splash.CreateInstance().Play();

                //Increase streak
                streak += 1;

                //Increase score
                score += 200 * streak;

                //Animate splash
                splashAnim[GREEN_BUCKET].isAnimating = true;

                //Reset ball
                ResetBall();
            }
            else if (ballRec.Intersects(blankRecs[BLUE_BUCKET]))
            {
                //Play sound effect
                splash.CreateInstance().Play();

                //Increase streak
                streak += 1;

                //Increase score
                score += 400 * streak;

                //Animate splash
                splashAnim[BLUE_BUCKET].isAnimating = true;

                //Reset ball
                ResetBall();
            }

            //Check if the ball hits the sides or the ceiling
            if (ballRec.Top <= 0)
            {
                //Reverse direction
                ballSpeedY *= -1;
            }
            if (ballRec.Right >= screenWidth || ballRec.Left <= 0)
            {
                //Reverse direction
                ballSpeedX *= -1;
            }

            //Check if ball hits the floor
            if (ballRec.Bottom >= screenHeight)
            {
                //Reset streak
                streak = 0;

                //Reset ball
                ResetBall();
            }

            //Check for game over
            if (numTries == 0 && splashAnim[RED_BUCKET].isAnimating == false && splashAnim[GREEN_BUCKET].isAnimating == false && splashAnim[BLUE_BUCKET].isAnimating == false)
            {
                //Stop background music
                MediaPlayer.Stop();

                //Take player to game over screen
                gameState = ENDGAME;
            }
        }

        //Pre: None
        //Post: None
        //Desc: Draw code for the gameplay state
        private void GameplayDraw()
        {
            //Draw the background image
            spriteBatch.Draw(backgroundImgs[BG_GAMEPLAY], backgroundRecs[BG_GAMEPLAY], Color.White);

            //Draw the buckets
            spriteBatch.Draw(bucketImgs[RED_BUCKET], bucketRecs[RED_BUCKET], Color.White);
            spriteBatch.Draw(bucketImgs[GREEN_BUCKET], bucketRecs[GREEN_BUCKET], Color.White);
            spriteBatch.Draw(bucketImgs[BLUE_BUCKET], bucketRecs[BLUE_BUCKET], Color.White);

            //Draw animations
            splashAnim[RED_BUCKET].Draw(spriteBatch, Color.White, Animation.FLIP_NONE);
            splashAnim[GREEN_BUCKET].Draw(spriteBatch, Color.White, Animation.FLIP_NONE);
            splashAnim[BLUE_BUCKET].Draw(spriteBatch, Color.White, Animation.FLIP_NONE);

            //Draw the ball
            spriteBatch.Draw(ballImg, ballRec, Color.White);

            //Draw only if ball is not moving
            if (isBallMoving == false)
            {
                //Draw the power meter
                spriteBatch.Draw(powerBarImg, powerBarRec, Color.White);
                spriteBatch.Draw(powerMeterImg, powerMeterRec, Color.White);

                //Draw the trajectory arrow
                spriteBatch.Draw(arrowImg, null, arrowRec, null, arrowOriginPos, rotateAngRad, null, Color.White);

            }

            //Draw HUD
            spriteBatch.DrawString(textFont, "Tries: " + numTries, hudTextPos[HUD_TRIES], Color.Brown);
            spriteBatch.DrawString(textFont, "Speed: " + Math.Round(ballSpeed, 1), hudTextPos[HUD_SPEED], Color.Brown);
            spriteBatch.DrawString(textFont, "Angle: " + angleDeg, hudTextPos[HUD_ANGLE], Color.Brown);
            spriteBatch.DrawString(textFont, "Score: " + score, hudTextPos[HUD_SCORE], Color.Brown);
            spriteBatch.DrawString(textFont, "Streak: " + streak, hudTextPos[HUD_STREAK], Color.Brown);

            //CHeck which mode player is in
            if (hardMode == true)
            {
                //Display hard mode high score
                spriteBatch.DrawString(textFont, "High Score: " + highScoreHard, hudTextPos[HUD_HIGHSORE], Color.Brown);

                //Display shot clock tiemr
                spriteBatch.DrawString(textFont, "Shot Clock: " + shotClock.GetTimeRemainingAsString(Timer.FORMAT_SEC_MIL), hudTextPos[HUD_SHOTCLOCK], Color.Brown);
            }
            else
            {
                //Display easy mode high score
                spriteBatch.DrawString(textFont, "High Score: " + highScoreEasy, hudTextPos[HUD_HIGHSORE], Color.Brown);
            }

            if (windSpeed == 0)
            {
                spriteBatch.Draw(windImgs[WIND_NONE], windRecs[WIND_NONE], Color.White);
            }
            else if (windSpeed > 0)
            {
                spriteBatch.Draw(windImgs[WIND_RIGHT], windRecs[WIND_RIGHT], Color.White);
            }
            else if (windSpeed < 0)
            {
                spriteBatch.Draw(windImgs[WIND_LEFT], windRecs[WIND_LEFT], Color.White);
            }
        }

        //Pre: None
        //Post: None
        //Desc: Update code for the pause state
        private void PauseUpdate()
        {
            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                //CHeck is use clicked the resume button
                if (buttonsRecs[BTN_RESUME].Contains(mouse.Position))
                {
                    //Play sound effect
                    buttonClick.CreateInstance().Play();

                    //Resume the game
                    gameState = GAMEPLAY;
                }
            }
        }

        //Pre: None
        //Post: None
        //Desc: Draw code for the pause state
        private void PauseDraw()
        {
            //Draw tint
            tint.Draw(spriteBatch, Color.Black * 0.65f, true);

            //Draw Pause Title
            DrawCenteredText(titleFont, "PAUSED", new Vector2(0, 100), Color.Brown);

            //Draw the resume button
            spriteBatch.Draw(buttonsImgs[BTN_RESUME], buttonsRecs[BTN_RESUME], Color.White);
        }

        //Pre: None
        //Post: None
        //Desc: Update code for the endgame state
        private void EndgameUpdate()
        {
            //Play background music
            if (MediaPlayer.State != MediaState.Playing)
            {
                MediaPlayer.Play(bgm[BGM_ENDGAME]);
            }

            //Check if user clicked
            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                //Check if user clicked menu button
                if (buttonsRecs[BTN_MENU].Contains(mouse.Position))
                {
                    //Play sound effect
                    buttonClick.CreateInstance().Play();

                    //Stop background music
                    MediaPlayer.Stop();

                    //Return user to menu
                    gameState = MENU;
                }
            }
        }

        //Pre: None
        //Post: None
        //Desc: Draw code for the endgame state
        private void EndgameDraw()
        {
            //Draw the background
            spriteBatch.Draw(backgroundImgs[BG_ENDGAME], backgroundRecs[BG_ENDGAME], Color.White);

            //Draw game over title
            DrawCenteredText(titleFont, "Game Over", new Vector2(100, 20), Color.Brown);

            //Display the players score
            DrawCenteredText(mediumFont, "Your Score: " + score, new Vector2(0, 240), Color.BlueViolet);

            //Check if user achieved a new highScore
            if (hardMode == true)
            {
                if (score >= highScoreHard)
                {
                    DrawCenteredText(mediumFont, "New High Score!" , new Vector2(0, 330), Color.BlueViolet);
                    highScoreHard = score;
                }
                else
                {
                    DrawCenteredText(mediumFont, "High Score: " + highScoreHard, new Vector2(0, 330), Color.BlueViolet);
                }
            }
            else
            {
                if (score >= highScoreEasy)
                {
                    DrawCenteredText(mediumFont, "New High Score!", new Vector2(0, 330), Color.BlueViolet);
                    highScoreEasy = score;
                }
                else
                {
                    DrawCenteredText(mediumFont, "High Score: " + highScoreEasy, new Vector2(200, 330), Color.BlueViolet);
                }
            }

            //Draw menu button
            spriteBatch.Draw(buttonsImgs[BTN_MENU], buttonsRecs[BTN_MENU], Color.White);
        }

        //Pre: None
        //Post: None
        //Desc: Reset the ball position
        private void ResetBall()
        {
            //Set to false so the ball stops moving
            isBallMoving = false;

            //Reset ball position
            ballRec.X = (int)ballStartPos.X;
            ballRec.Y = (int)ballStartPos.Y;
            ballPos = ballStartPos;

            //Reset angle and speed
            ballSpeed = 5;
            ballSpeedX = 0;
            ballSpeedY = 0;
            angleDeg = 10;
            rotateAngDeg = 350;

            //Reduce number of tries
            numTries -= 1;

            //Check which mode the plyer is in
            if(hardMode == true)
            {
                //Randomly generate a wind speed
                windSpeed = rng.Next(-15, 16);
                windSpeed /= 100;
            }
            else
            {
                //Set win speed to 0
                 windSpeed = 0;
            }

            //reset shot clock
            shotClock.ResetTimer(false);
        }

        //Pre: None
        //Post: None
        //Desc: Reset the game
        private void ResetGame()
        {
            //Reset the ball
            ResetBall();

            //Reset score
            score = 0;

            //Reset number of tries
            numTries = 5;

            //Reset streak
            streak = 0;
        }

        //Pre: a font for the text, the text as a string, a Vector2 position for the text, a color for the text
        //Post: None
        //Desc: Align text to be in the center of a screen
        private void DrawCenteredText(SpriteFont font, String text, Vector2 textPos, Color color)
        {
            int halfStringLength;

            halfStringLength = (int)(font.MeasureString(text).X * 0.5);

            spriteBatch.DrawString(font, text, new Vector2(400 - halfStringLength, textPos.Y), color);
        }
    }
}