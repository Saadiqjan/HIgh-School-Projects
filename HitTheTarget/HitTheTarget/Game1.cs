using Helper;
using Animation2D;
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

namespace HitTheTarget
{
    /// <summary>
    /// This is the main type for your game.
    /// </summary>
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        const int MENU = 0;
        const int INSTRUCTIONS = 1;
        const int PRE_GAME = 2;
        const int GAMEPLAY = 3;
        const int PAUSE = 4;
        const int GAME_OVER = 5;

        int gameState = MENU;

        int screenWidth;
        int screenHeight;

        KeyboardState prevKb;
        KeyboardState kb;
        MouseState prevMouse;
        MouseState mouse;

        bool mouseCheck;

        int highScore = 0;
        Vector2 highScorePos;

        int currentScore;

        Random rng = new Random();

        Timer gameTimer;
        Timer targetLife;
        Timer target2Life;
        Timer target3Life;
        Timer crateLife;

        SpriteFont scoreFont;

        Song menuMusic;
        SoundEffect arrowHit;
        SoundEffect cratePickup;
        SoundEffect targetBreak;

        Texture2D targetHitImg;
        Animation targetHitAnim;
        Vector2 targetHitPos;
        Texture2D targetBrokeImg;
        Animation targetBrokeAnim;
        Vector2 targetBrokePos;

        Animation targetHit2Anim;
        Vector2 targetHit2Pos;
        Animation targetBroke2Anim;
        Vector2 targetBroke2Pos;

        Animation targetHit3Anim;
        Vector2 targetHit3Pos;
        Animation targetBroke3Anim;
        Vector2 targetBroke3Pos;

        Texture2D bgImg;
        Rectangle bgRec;

        Texture2D menuTitleImg;
        Rectangle menuTitleRec;
        Texture2D pauseTitleImg;
        Rectangle pauseTitleRec;
        Texture2D gameOverTitleImg;
        Rectangle gameOverTitleRec;

        Texture2D playBtn1Img;
        Rectangle playBtn1Rec;
        Texture2D playBtn2Img;
        Rectangle playBtn2Rec;

        Texture2D instructBtn1Img;
        Rectangle instructBtn1Rec;
        Texture2D instructBtn2Img;
        Rectangle instructBtn2Rec;

        Texture2D exitBtn1Img;
        Rectangle exitBtn1Rec;
        Texture2D exitBtn2Img;
        Rectangle exitBtn2Rec;

        Texture2D goBtn1Img;
        Rectangle goBtn1Rec;
        Texture2D goBtn2Img;
        Rectangle goBtn2Rec;

        Texture2D backBtn1Img;
        Rectangle backBtn1Rec;
        Texture2D backBtn2Img;
        Rectangle backBtn2Rec;

        Texture2D menuBtn1Img;
        Rectangle menuBtn1Rec;
        Texture2D menuBtn2Img;
        Rectangle menuBtn2Rec;

        Texture2D instructionsImg;
        Rectangle instructionsRec;

        Texture2D targetImg;
        Rectangle targetRec;
        Texture2D target2Img;
        Rectangle target2Rec;
        Texture2D target3Img;
        Rectangle target3Rec;

        Texture2D arrowImg;
        Rectangle arrowRec;
        int amountAmmo = 10;

        Texture2D arrowCrateImg;
        Rectangle arrowCrateRec;
        int ranNum;

        Texture2D healthImg;
        Rectangle healthRec;
        int amountHealth = 10;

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
            this.graphics.PreferredBackBufferWidth = 1000;
            this.graphics.PreferredBackBufferHeight = 600;

            graphics.ApplyChanges();

            screenWidth = this.graphics.GraphicsDevice.Viewport.Width;
            screenHeight = this.graphics.GraphicsDevice.Viewport.Height;

            IsMouseVisible = true;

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
            gameTimer = new Timer(30000, false);
            targetLife = new Timer(3000, false);
            target2Life = new Timer(3000, false);
            target3Life = new Timer(3000, false);
            crateLife = new Timer(1500, false);

            MediaPlayer.Volume = 0.5f;
            MediaPlayer.IsRepeating = true;

            menuMusic = Content.Load<Song>("Audio/Music/MusicBG");
            arrowHit = Content.Load<SoundEffect>("Audio/SFX/Thwung");
            cratePickup = Content.Load<SoundEffect>("Audio/SFX/CratePickup");
            targetBreak = Content.Load<SoundEffect>("Audio/SFX/WoodCrack");

            scoreFont = Content.Load<SpriteFont>("Fonts/ScoreFont");

            targetHitImg = Content.Load<Texture2D>("Animations/TargetHit");
            targetHitPos = new Vector2(-200, -200);
            targetHitAnim = new Animation(targetHitImg, 4, 5, 19, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 2, targetHitPos, 1f, false);
            targetBrokeImg = Content.Load<Texture2D>("Animations/TargetBroke");
            targetBrokePos = new Vector2(-200, -200);
            targetBrokeAnim = new Animation(targetBrokeImg, 4, 4, 16, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 2, targetBrokePos, 1f, false);

            targetHit2Pos = new Vector2(-200, -200);
            targetHit2Anim = new Animation(targetHitImg, 4, 5, 19, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 2, targetHit2Pos, 1f, false);
            targetBroke2Pos = new Vector2(-200, -200);
            targetBroke2Anim = new Animation(targetBrokeImg, 4, 4, 16, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 2, targetBroke2Pos, 1f, false);

            targetHit3Pos = new Vector2(-200, -200);
            targetHit3Anim = new Animation(targetHitImg, 4, 5, 19, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 2, targetHit3Pos, 1f, false);
            targetBroke3Pos = new Vector2(-200, -200);
            targetBroke3Anim = new Animation(targetBrokeImg, 4, 4, 16, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 2, targetBroke3Pos, 1f, false);

            bgImg = Content.Load<Texture2D>("Images/Backgrounds/MenuBG");
            bgRec = new Rectangle(0, 0, screenWidth, screenHeight);

            menuTitleImg = Content.Load<Texture2D>("Images/Sprites/MenuTitle");
            menuTitleRec = new Rectangle((int)(500 - menuTitleImg.Width * 0.5), 50, menuTitleImg.Width, menuTitleImg.Height);
            pauseTitleImg = Content.Load<Texture2D>("Images/Sprites/PauseTitle");
            pauseTitleRec = new Rectangle((int)(500 - pauseTitleImg.Width * 0.5), 100, pauseTitleImg.Width, pauseTitleImg.Height);
            gameOverTitleImg = Content.Load<Texture2D>("Images/Sprites/GameOver");
            gameOverTitleRec = new Rectangle((int)(500 - gameOverTitleImg.Width * 0.5), 50, gameOverTitleImg.Width, gameOverTitleImg.Height);

            playBtn1Img = Content.Load<Texture2D>("Images/Sprites/PlayBtn1");
            playBtn1Rec = new Rectangle((int)(500 - playBtn1Img.Width * 0.5), 200, playBtn1Img.Width, playBtn1Img.Height);
            playBtn2Img = Content.Load<Texture2D>("Images/Sprites/PlayBtn2");
            playBtn2Rec = new Rectangle((int)(500 - playBtn2Img.Width * 0.5), 200, playBtn2Img.Width, playBtn2Img.Height);

            instructBtn1Img = Content.Load<Texture2D>("Images/Sprites/InstructionsBtn1");
            instructBtn1Rec = new Rectangle((int)(500 - instructBtn1Img.Width * 0.5), 300, instructBtn1Img.Width, instructBtn1Img.Height);
            instructBtn2Img = Content.Load<Texture2D>("Images/Sprites/InstructionsBtn2");
            instructBtn2Rec = new Rectangle((int)(500 - instructBtn2Img.Width * 0.5), 300, instructBtn2Img.Width, instructBtn2Img.Height);

            exitBtn1Img = Content.Load<Texture2D>("Images/Sprites/ExitBtn1");
            exitBtn1Rec = new Rectangle((int)(500 - exitBtn1Img.Width * 0.5), 400, exitBtn1Img.Width, exitBtn1Img.Height);
            exitBtn2Img = Content.Load<Texture2D>("Images/Sprites/ExitBtn2");
            exitBtn2Rec = new Rectangle((int)(500 - exitBtn2Img.Width * 0.5), 400, exitBtn2Img.Width, exitBtn2Img.Height);

            goBtn1Img = Content.Load<Texture2D>("Images/Sprites/GoBtn1");
            goBtn1Rec = new Rectangle((int)(500 - goBtn1Img.Width * 0.5), (int)(300 - goBtn1Img.Height * 0.5), goBtn1Img.Width, goBtn1Img.Height);
            goBtn2Img = Content.Load<Texture2D>("Images/Sprites/GoBtn2");
            goBtn2Rec = new Rectangle((int)(500 - goBtn2Img.Width * 0.5), (int)(300 - goBtn2Img.Height * 0.5), goBtn2Img.Width, goBtn2Img.Height);

            backBtn1Img = Content.Load<Texture2D>("Images/Sprites/BackBtn1");
            backBtn1Rec = new Rectangle((int)(500 - backBtn1Img.Width * 0.5), 500, backBtn1Img.Width, backBtn1Img.Height);
            backBtn2Img = Content.Load<Texture2D>("Images/Sprites/BackBtn2");
            backBtn2Rec = new Rectangle((int)(500 - backBtn2Img.Width * 0.5), 500, backBtn2Img.Width, backBtn2Img.Height);

            menuBtn1Img = Content.Load<Texture2D>("Images/Sprites/MenuBtn1");
            menuBtn1Rec = new Rectangle((int)(500 - menuBtn1Img.Width * 0.5), 450, menuBtn1Img.Width, menuBtn1Img.Height);
            menuBtn2Img = Content.Load<Texture2D>("Images/Sprites/MenuBtn2");
            menuBtn2Rec = new Rectangle((int)(500 - menuBtn2Img.Width * 0.5), 450, menuBtn2Img.Width, menuBtn2Img.Height);

            instructionsImg = Content.Load<Texture2D>("Images/Sprites/Instructions");
            instructionsRec = new Rectangle((int)(500 - instructionsImg.Width * 0.3), 25, (int)(instructionsImg.Width * 0.6), (int)(instructionsImg.Height * 0.6));

            arrowImg = Content.Load<Texture2D>("Images/Sprites/ArrowAmmo");
            arrowRec = new Rectangle(20, 20, (int)(arrowImg.Width * 0.6), (int)(arrowImg.Height * 0.6));

            arrowCrateImg = Content.Load<Texture2D>("Images/Sprites/AmmoCrate");
            arrowCrateRec = new Rectangle(-200, -200, 60, 60);

            healthImg = Content.Load<Texture2D>("Images/Sprites/Health");
            healthRec = new Rectangle(20, 80, (int)(healthImg.Width * 0.05), (int)(healthImg.Height * 0.05));

            targetImg = Content.Load<Texture2D>("Images/Sprites/Target");
            targetRec = new Rectangle(rng.Next(0, 1001 - targetImg.Width), rng.Next(0, 601 - targetImg.Height), targetImg.Width, targetImg.Height);
            target2Img = Content.Load<Texture2D>("Images/Sprites/Target");
            target2Rec = new Rectangle(-200, -200, target2Img.Width, target2Img.Height);
            target3Img = Content.Load<Texture2D>("Images/Sprites/Target");
            target3Rec = new Rectangle(-200, -200, target2Img.Width, target2Img.Height);

            highScorePos = new Vector2(20, 535);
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
            prevMouse = mouse;
            mouse = Mouse.GetState();

            prevKb = kb;
            kb = Keyboard.GetState();

            switch (gameState)
            {
                case MENU:
                    MenuUpdate(gameTime);
                    break;
                case INSTRUCTIONS:
                    InstructionsUpdate(gameTime);
                    break;
                case PRE_GAME:
                    PreGameUpdate(gameTime);
                    break;
                case GAMEPLAY:
                    GameplayUpdate(gameTime);
                    break;
                case PAUSE:
                    PauseUpdate(gameTime);
                    break;
                case GAME_OVER:
                    GameOverUpdate(gameTime);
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
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            spriteBatch.Begin();

            switch (gameState)
            {
                case MENU:
                    MenuDraw(gameTime);
                    break;
                case INSTRUCTIONS:
                    InstrutionsDraw(gameTime);
                    break;
                case PRE_GAME:
                    PreGameDraw(gameTime);
                    break;
                case GAMEPLAY:
                    GameplayDraw(gameTime);
                    break;
                case PAUSE:
                    PauseDraw(gameTime);
                    break;
                case GAME_OVER:
                    GameOverDraw(gameTime);
                    break;
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }

        private void MenuUpdate(GameTime gameTime)
        {
            //PLay music
            if (MediaPlayer.State != MediaState.Playing)
            {
                MediaPlayer.Play(menuMusic);
            }

            //Check for buttons pressed
            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                mouseCheck = IsMouseThere(mouse, playBtn1Rec);

                if (mouseCheck == true)
                {
                    gameState = PRE_GAME;
                }
            }           

            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                mouseCheck = IsMouseThere(mouse, instructBtn1Rec);

                if (mouseCheck == true)
                {
                    gameState = INSTRUCTIONS;
                }
            }

            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                mouseCheck = IsMouseThere(mouse, exitBtn1Rec);

                if (mouseCheck == true)
                {
                    Exit();
                }
            }
        }

        private void MenuDraw(GameTime gameTime)
        {
            spriteBatch.Draw(bgImg, bgRec, Color.White);

            spriteBatch.Draw(menuTitleImg, menuTitleRec, Color.White);
            spriteBatch.DrawString(scoreFont, "High Score: " + highScore.ToString(), highScorePos, Color.Black);

            spriteBatch.Draw(playBtn1Img, playBtn1Rec, Color.White);
            spriteBatch.Draw(instructBtn1Img, instructBtn1Rec, Color.White);
            spriteBatch.Draw(exitBtn1Img, exitBtn1Rec, Color.White);

            mouseCheck = IsMouseThere(mouse, playBtn1Rec);

            if (mouseCheck == true)
            {
                spriteBatch.Draw(playBtn2Img, playBtn2Rec, Color.White);
            }

            mouseCheck = IsMouseThere(mouse, instructBtn1Rec);

            if (mouseCheck == true)
            {
                spriteBatch.Draw(instructBtn2Img, instructBtn2Rec, Color.White);
            }

            mouseCheck = IsMouseThere(mouse, exitBtn1Rec);

            if (mouseCheck == true)
            {
                spriteBatch.Draw(exitBtn2Img, exitBtn2Rec, Color.White);
            }
        }

        private void InstructionsUpdate(GameTime gameTime)
        {
            if (mouse.LeftButton == ButtonState.Pressed)
            {
                mouseCheck = IsMouseThere(mouse, backBtn1Rec);

                if (mouseCheck == true)
                {
                    gameState = MENU;
                }
            }
        }

        private void InstrutionsDraw(GameTime gameTime)
        {
            spriteBatch.Draw(bgImg, bgRec, Color.White);
            spriteBatch.Draw(instructionsImg, instructionsRec, Color.White);
            spriteBatch.Draw(backBtn1Img, backBtn1Rec, Color.White);

            mouseCheck = IsMouseThere(mouse, backBtn1Rec);

            if (mouseCheck == true)
            {
                spriteBatch.Draw(backBtn2Img, backBtn2Rec, Color.White);
            }
        }

        private void PreGameUpdate(GameTime gameTime)
        {
            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                mouseCheck = IsMouseThere(mouse, goBtn1Rec);

                if (mouseCheck == true)
                {
                    gameState = GAMEPLAY;

                    MediaPlayer.Stop();
                }
            }
        }

        private void PreGameDraw(GameTime gameTime)
        {
            spriteBatch.Draw(bgImg, bgRec, Color.White);
            spriteBatch.Draw(goBtn1Img, goBtn1Rec, Color.White);

            mouseCheck = IsMouseThere(mouse, goBtn1Rec);

            if (mouseCheck == true)
            {
                spriteBatch.Draw(goBtn2Img, goBtn2Rec, Color.White);
            }
        }

        private void GameplayUpdate(GameTime gameTime)
        {
            gameTimer.Activate();
            targetLife.Activate();
            gameTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);
            targetLife.Update(gameTime.ElapsedGameTime.TotalMilliseconds);
            crateLife.Update(gameTime.ElapsedGameTime.TotalMilliseconds);

            if (kb.IsKeyDown(Keys.Escape) && !prevKb.IsKeyDown(Keys.Escape))
            {
                gameState = PAUSE;
            }

            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                amountAmmo -= 1;
                mouseCheck = IsMouseThere(mouse, targetRec);

                if (mouseCheck == true)
                {
                    currentScore += 100;

                    targetLife.ResetTimer(true);

                    targetHitAnim.destRec.X = targetRec.X;
                    targetHitAnim.destRec.Y = targetRec.Y;

                    arrowHit.CreateInstance().Play();
                    targetHitAnim.isAnimating = true;

                    targetRec.X = rng.Next(0, 1001 - targetImg.Width);
                    targetRec.Y = rng.Next(0, 601 - targetImg.Height);

                    ranNum = rng.Next(0, 2);
                    if (ranNum == 0 && arrowCrateRec.X == -200 && arrowCrateRec.Y == -200)
                    {
                        crateLife.Activate();

                        arrowCrateRec.X = rng.Next(0, 1001 - arrowCrateImg.Width);
                        arrowCrateRec.Y = rng.Next(0, 601 - arrowCrateImg.Height);
                    }
                }
                else
                {
                    currentScore -= 50;
                }
            }

            if (currentScore >= 1000 && target2Rec.X == -200 && target2Rec.Y == -200)
            {
                target2Life.Activate();
                target2Rec.X = rng.Next(0, 1001 - target2Img.Width);
                target2Rec.Y = rng.Next(0, 601 - target2Img.Height);
            }

            if (mouse.LeftButton == ButtonState.Pressed)
            {
                mouseCheck = IsMouseThere(mouse, target2Rec);
                
                if (mouseCheck == true)
                {
                    currentScore += 100;

                    target2Life.ResetTimer(true);

                    targetHit2Anim.destRec.X = target2Rec.X;
                    targetHit2Anim.destRec.Y = target2Rec.Y;

                    arrowHit.CreateInstance().Play();
                    targetHit2Anim.isAnimating = true;

                    target2Rec.X = rng.Next(0, 1001 - target2Img.Width);
                    target2Rec.Y = rng.Next(0, 601 - target2Img.Height);

                    ranNum = rng.Next(0, 2);
                    if (ranNum == 0 && arrowCrateRec.X == -200 && arrowCrateRec.Y == -200)
                    {
                        crateLife.Activate();

                        arrowCrateRec.X = rng.Next(0, 1001 - arrowCrateImg.Width);
                        arrowCrateRec.Y = rng.Next(0, 601 - arrowCrateImg.Height);
                    }
                }
            }

            if (currentScore >= 2000 && target3Rec.X == -200 && target3Rec.Y == -200)
            {
                target3Life.Activate();
                target3Rec.X = rng.Next(0, 1001 - target2Img.Width);
                target3Rec.Y = rng.Next(0, 601 - target2Img.Height);
            }

            if (mouse.LeftButton == ButtonState.Pressed)
            {
                mouseCheck = IsMouseThere(mouse, target3Rec);

                if (mouseCheck == true)
                {
                    currentScore += 100;

                    target3Life.ResetTimer(true);

                    targetHit3Anim.destRec.X = target3Rec.X;
                    targetHit3Anim.destRec.Y = target3Rec.Y;

                    arrowHit.CreateInstance().Play();
                    targetHit3Anim.isAnimating = true;

                    target3Rec.X = rng.Next(0, 1001 - target3Img.Width);
                    target3Rec.Y = rng.Next(0, 601 - target3Img.Height);

                    ranNum = rng.Next(0, 2);
                    if (ranNum == 0 && arrowCrateRec.X == -200 && arrowCrateRec.Y == -200)
                    {
                        crateLife.Activate();

                        arrowCrateRec.X = rng.Next(0, 1001 - arrowCrateImg.Width);
                        arrowCrateRec.Y = rng.Next(0, 601 - arrowCrateImg.Height);
                    }
                }
            }

            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                mouseCheck = IsMouseThere(mouse, arrowCrateRec);

                if (mouseCheck == true)
                {
                    cratePickup.CreateInstance().Play();

                    amountAmmo += 3;
                    currentScore += 50;
                    
                    arrowCrateRec.X = -200;
                    arrowCrateRec.Y = -200;
                }
            }
            else if (crateLife.IsFinished() == true)
            {
                arrowCrateRec.X = -200;
                arrowCrateRec.Y = -200;

                crateLife.Deactivate();
                crateLife.ResetTimer(false);
            }

            if (targetLife.IsFinished() == true)
            {
                amountHealth -= 5;
                currentScore -= 100;

                targetLife.ResetTimer(true);

                targetBreak.CreateInstance().Play();
                targetBrokeAnim.destRec.X = targetRec.X;
                targetBrokeAnim.destRec.Y = targetRec.Y;

                targetBrokeAnim.isAnimating = true;

                targetRec.X = rng.Next(0, 1001 - targetImg.Width);
                targetRec.Y = rng.Next(0, 601 - targetImg.Height);
            }

            if (target2Life.IsFinished() == true)
            {
                amountHealth -= 5;
                currentScore -= 100;

                target2Life.ResetTimer(true);

                targetBreak.CreateInstance().Play();
                targetBroke2Anim.destRec.X = target2Rec.X;
                targetBroke2Anim.destRec.Y = target2Rec.Y;

                targetBroke2Anim.isAnimating = true;

                target2Rec.X = rng.Next(0, 1001 - target2Img.Width);
                target2Rec.Y = rng.Next(0, 601 - target2Img.Height);
            }

            if (target3Life.IsFinished() == true)
            {
                amountHealth -= 5;
                currentScore -= 100;

                target3Life.ResetTimer(true);

                targetBreak.CreateInstance().Play();
                targetBroke3Anim.destRec.X = targetRec.X;
                targetBroke3Anim.destRec.Y = targetRec.Y;

                targetBroke3Anim.isAnimating = true;

                target3Rec.X = rng.Next(0, 1001 - target3Img.Width);
                target3Rec.Y = rng.Next(0, 601 - target3Img.Height);
            }

            targetHitAnim.Update(gameTime);
            targetHit2Anim.Update(gameTime);
            targetHit3Anim.Update(gameTime);
            targetBrokeAnim.Update(gameTime);
            targetBroke2Anim.Update(gameTime);
            targetBroke3Anim.Update(gameTime);

            //Handle win conditions
            
            if (gameTimer.IsFinished() == true || amountAmmo <= 0 || amountHealth <= 0)
            {
                ResetGame();

                if (currentScore > highScore)
                {
                    highScore = currentScore;
                }

                gameState = GAME_OVER;    
            }
            
        }

        private void GameplayDraw(GameTime gameTime)
        {
            spriteBatch.Draw(bgImg, bgRec, Color.White);
            spriteBatch.Draw(targetImg, targetRec, Color.White);
            spriteBatch.Draw(target2Img, target2Rec, Color.White);
            spriteBatch.Draw(target3Img, target3Rec, Color.White);
            spriteBatch.Draw(arrowCrateImg, arrowCrateRec, Color.White);

            targetBrokeAnim.Draw(spriteBatch, Color.White, Animation.FLIP_NONE);
            targetHitAnim.Draw(spriteBatch, Color.White, Animation.FLIP_NONE);
            targetHit2Anim.Draw(spriteBatch, Color.White, Animation.FLIP_NONE);
            targetHit3Anim.Draw(spriteBatch, Color.White, Animation.FLIP_NONE);

            spriteBatch.Draw(arrowImg, arrowRec, Color.White);
            spriteBatch.Draw(healthImg, healthRec, Color.White);
            spriteBatch.DrawString(scoreFont, amountAmmo.ToString(), new Vector2(80, 20), Color.Black);
            spriteBatch.DrawString(scoreFont, amountHealth.ToString(), new Vector2(80, 80), Color.Black);
            spriteBatch.DrawString(scoreFont, "Score: " + currentScore, new Vector2(20, 500), Color.Black);
            spriteBatch.DrawString(scoreFont, "High Score: " + highScore, new Vector2(20, 540), Color.Black);
            spriteBatch.DrawString(scoreFont, "Time Left: " + gameTimer.GetTimeRemainingAsString(Timer.FORMAT_SEC_MIL), new Vector2(700, 20), Color.Black);
        }

        private void PauseUpdate(GameTime gameTime)
        {
            if (kb.IsKeyDown(Keys.Escape) && !prevKb.IsKeyDown(Keys.Escape))
            {
                gameState = GAMEPLAY;
            }
        }

        private void PauseDraw(GameTime gameTime)
        {
            spriteBatch.Draw(bgImg, bgRec, Color.White);
            spriteBatch.Draw(pauseTitleImg, pauseTitleRec, Color.White);
        }

        private void GameOverUpdate(GameTime gameTime)
        {
            if (mouse.LeftButton == ButtonState.Pressed)
            {
                mouseCheck = IsMouseThere(mouse, menuBtn1Rec);

                if (mouseCheck == true)
                {
                    currentScore = 0;
                    gameState = MENU;
                }
            }
        }
        private void GameOverDraw(GameTime gameTime)
        {
            spriteBatch.Draw(bgImg, bgRec, Color.White);
            spriteBatch.Draw(gameOverTitleImg, gameOverTitleRec, Color.White);
            spriteBatch.Draw(menuBtn1Img, menuBtn1Rec, Color.White);
            
            mouseCheck = IsMouseThere(mouse, menuBtn1Rec);

            if (mouseCheck == true)
            {
                spriteBatch.Draw(menuBtn2Img, menuBtn2Rec, Color.White);
            }

            spriteBatch.DrawString(scoreFont, "Your Score: " + currentScore, new Vector2(300, 250), Color.Black);
            spriteBatch.DrawString(scoreFont, "High Score: " + highScore, new Vector2(300, 350), Color.Black);
        }

        private bool IsMouseThere(MouseState pos, Rectangle box)
        {
            if (pos.X >= box.X && pos.X <= (box.X + box.Width) && pos.Y >= box.Y && pos.Y <= (box.Y + box.Height))
            {
                return true;
            }
            else
            {
                return false; 
            }
        }

        private void ResetGame()
        {
            amountAmmo = 10;
            amountHealth = 10;

            targetLife.Deactivate();
            target2Life.Deactivate();
            target3Life.Deactivate();
            crateLife.Deactivate();
            gameTimer.Deactivate();
            gameTimer.ResetTimer(false);
            crateLife.ResetTimer(false);
            targetLife.ResetTimer(false);
            target2Life.ResetTimer(false);
            target3Life.ResetTimer(false);

            arrowCrateRec.X = -200;
            arrowCrateRec.Y = -200;
            targetBrokeAnim.destRec.X = -200;
            targetBrokeAnim.destRec.Y = -200;
            targetBroke2Anim.destRec.X = -200;
            targetBroke2Anim.destRec.Y = -200;
            targetBroke3Anim.destRec.X = -200;
            targetBroke3Anim.destRec.Y = -200;
            targetHitAnim.destRec.X = -200;
            targetHitAnim.destRec.Y = -200;
            targetHit2Anim.destRec.X = -200;
            targetHit2Anim.destRec.Y = -200;
            targetHit3Anim.destRec.X = -200;
            targetHit3Anim.destRec.Y = -200;
        }
    }
}
