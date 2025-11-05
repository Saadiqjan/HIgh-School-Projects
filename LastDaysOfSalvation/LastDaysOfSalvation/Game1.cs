//Author: Saadiq Shahsamand
//File Name: Game1.cs
//Project Name: LastDaysOfSalvation
//Creation Date: Dec. 10 2022
//Modified Date: Jan. 06 2023
//Description:

using Animation2D;
using Camera; 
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

namespace LastDaysOfSalvation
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
        const int INSTRUCTIONS = 1;
        const int SAVE = 2;
        const int HOME = 3;
        const int FOREST = 4;
        const int SHOP = 5;
        const int GAMEPLAY = 6;
        const int PAUSE = 7;
        const int FADE = 8;
        const int DEAD = 9;
        const int DAYWON = 10;

        //Store integers to represent each menu button
        const int BTN_NEW_GAME = 0;
        const int BTN_CONTINUE = 1;
        const int BTN_INSTRUCTIONS = 2;
        const int BTN_EXIT = 3;

        //Store integers to represent each shop button
        const int BTN_BUY = 0;
        const int BTN_UPGRADE = 1;
        const int BTN_SELECT = 2;
        const int BTN_SELECTED = 3;
        const int BTN_SELL = 4;

        //Store integers to represent other buttons
        const int BTN_BACK = 0;
        const int BTN_MENU = 1;
        const int BTN_RESUME = 2;

        //Store integers to represet each save
        const int SAVE1 = 0;
        const int SAVE2 = 1;
        const int SAVE3 = 2;

        //Store integers to represent each menu background layer
        const int BG_MENU1 = 0;
        const int BG_MENU2 = 1;
        const int BG_MENU3 = 2;
        const int BG_MENU4 = 3;
        const int BG_MENU5 = 4;
        const int BG_MENU6 = 5;
        const int BG_MENU7 = 6;
        const int BG_MENU8 = 7;

        //Store integers to represent each forest background layer
        const int BG_FOREST1 = 0;
        const int BG_FOREST2 = 1;
        const int BG_FOREST3 = 2;

        //Store integers to represent each song
        const int BGM_MENU = 0;
        const int BGM_FOREST = 1;
        const int BGM_BATTLE = 2;
        const int BGM_BOSS = 3;
        const int BGM_GAMEOVER = 4;

        //Store integers to represent each player state
        const int IDLE = 0;
        const int RUN = 1;
        const int JUMP = 2;
        const int DEATH = 3;

        //Store integers to represent each gun
        const int PISTOL = 0;
        const int SMG = 1;
        const int RIFLE = 2;
        const int SHOTGUN = 3;

        //Store integers to represet each droppable item
        const int WOOD = 0;
        const int ROPE = 1;
        const int GEM = 2;

        //Store integers to represent each font
        const int FONT_HUD = 0;
        const int FONT_TITLE = 1;
        const int FONT_SHOP = 2;

        //Store integers to represent each UI sound effect
        const int SFX_UI_SELECT = 0;
        const int SFX_UI_EQUIP = 1;
        const int SFX_UI_RESUME = 2;
        const int SFX_UI_PAUSE = 3;
        const int SFX_UI_SAVE = 4;
        const int SFX_UI_SHOP = 5;
        const int SFX_UI_EXIT = 6;
        const int SFX_UI_CONFIRM = 7;

        //Store integers to represent each voice sound effect
        const int SFX_DAMAGE = 0;
        const int SFX_DEATH = 1;
        const int SFX_VICTORY = 2;

        //Store integers to represent each keyboard icon
        const int ARROW_LEFT = 0;
        const int ARROW_RIGHT = 1;
        const int ARROW_UP = 2;
        const int KEY_Z = 3;
        const int KEY_X = 4;

        //Store integers to represent each boss state
        const int BOSS_IDLE = 0;
        const int BOSS_THROW = 1;

        //Store integers to represet right and left
        const int RIGHT = 0;
        const int LEFT = 1;

        //Store gravity
        const float GRAVITY = -9.81f / 60f;

        //Store current player state
        int playerState = IDLE;

        //Store current boss state
        int bossState = BOSS_IDLE;

        //Store current and previous game state
        int gameState = MENU;
        int prevGameState;

        //Store which guns are owned and which is currently selected
        bool[] isGunOwned = new bool[] { true, false, false, false };
        int gunSelected = PISTOL;

        //Store the prices for buying and upgrading guns
        int buyPrice = 250;
        int[] upgradePrice = new int[] { 350, 350, 350, 350 };
        float[] priceMultiplier = new float[] { 1f, 1f, 1f, 1f };

        //Store screen dimensions
        int screenWidth;
        int screenHeight;

        //Create rng variable for producing random numbers
        Random rng = new Random();

        //Store the camera system
        Cam2D cam;

        //Store the file being overwrited or opened
        StreamWriter outFile;
        StreamReader inFile;

        //Store selected saveFile
        string selectedSaveFile;
        string openOrCreate;
        int selectedSaveNumber;

        //Store world bounderies
        Rectangle worldBounds;
        Rectangle worldBounds2;

        //Store mouse state
        MouseState mouse;
        MouseState prevMouse;

        //Store keyboard state
        KeyboardState kb;
        KeyboardState prevKb;

        //Store the position of inactive objects
        Vector2 inactive = new Vector2(-400, -400);

        //Store spawn index
        int spawnIdx;

        //Store number of active objects
        int numActiveObjects;

        //Store timers
        Timer fadeTimer;
        Timer recovery;
        Timer throwTimer;
        Timer[] fireRates = new Timer[4];

        //Store background music
        Song[] bgm = new Song[5];

        //Store sound effects
        SoundEffect[] sfxUI = new SoundEffect[8];
        SoundEffect[] gunShots = new SoundEffect[4];
        SoundEffect[] sfxVoice = new SoundEffect[3];
        SoundEffect doorOpen;
        SoundEffect monsterDeathSFX;
        SoundEffect jump;
        SoundEffect jeepIgnition;
        SoundEffect itemGet;

        //Store sound effect instances
        SoundEffectInstance[] shots = new SoundEffectInstance[4];

        //Store fonts
        SpriteFont[] fonts = new SpriteFont[3];

        //Store information that will be displayed on the HUD
        int day = 0;
        int coins = 0;
        int coinsEarnedToday = 0;
        int playerHealth = 100;
        Rectangle gunSelectedRec;

        //Store a random number
        int ranNum;

        //Store the quantity of droppable items the player has
        int[] numItems = new int[] { 0, 0, 0 };

        //Store the sell price of each item
        int[] sellPrices = new int[] { 25, 50, 100 };

        //Store the texture and Rectanngles of droppable items
        Texture2D[] itemImgs = new Texture2D[3];
        Rectangle[] itemRecs = new Rectangle[3];
        Rectangle[] woodRecs = new Rectangle[30];
        Rectangle[] ropeRecs = new Rectangle[30];
        Rectangle[] gemRecs = new Rectangle[30];

        //Store menu button tetures and rectangles
        Texture2D[] menuBtnImgs = new Texture2D[4];
        Texture2D[] menuBtnSelectImgs = new Texture2D[4];
        Rectangle[] menuBtnRecs = new Rectangle[4];

        //Store shop button textures and rectangles
        Texture2D[] shopBtnImgs = new Texture2D[5];
        Texture2D[] shopBtnSelectImgs = new Texture2D[5];
        Rectangle[] buyBtnRecs = new Rectangle[4];
        Rectangle[] upgradeBtnRecs = new Rectangle[4];
        Rectangle[] selectBtnRecs = new Rectangle[4];
        Rectangle[] sellBtnRecs = new Rectangle[3];
        Rectangle selectedBtnRec;

        //Store other button textures and rectangles
        Texture2D[] otherBtnImgs = new Texture2D[3];
        Texture2D[] otherBtnSelectImgs = new Texture2D[3];
        Rectangle[] otherBtnRecs = new Rectangle[3];

        //Store save button textures and Rectangles
        Texture2D[] saveBtnImgs = new Texture2D[3];
        Texture2D[] saveBtnSelectImgs = new Texture2D[3];
        Rectangle[] saveBtnRecs = new Rectangle[3];

        //Store the date each file was last saved and the position it will be placed at
        string[] dateSaved = new string[] { "", "", "" };
        Vector2[] dateTextPos = new Vector2[3];

        //Store menu background textures and rectangles
        Texture2D[] bgMenuImgs = new Texture2D[8];
        Rectangle[] bgMenuRecs = new Rectangle[8];
        Rectangle[] bgMenuRecs2 = new Rectangle[8];

        //Store home background texture and rectangle
        Texture2D bgHomeImg;
        Rectangle bgHomeRec;

        //Store shop gui background texture and rectangle
        Texture2D shopBgImg;
        Rectangle shopBgRec;

        //Store forest background textures and rectangles
        Texture2D[] bgForestImgs = new Texture2D[3];
        Rectangle[] bgForestRecs = new Rectangle[3];
        Rectangle[] bgForestRecs2 = new Rectangle[3];

        //Store gun textures and rectangles
        Texture2D[] gunImgs = new Texture2D[4];
        Rectangle[] gunRecs = new Rectangle[4];

        //Store the texture and rectangle of any titles
        Texture2D menuTitleImg;
        Rectangle menuTitleRec;
        Texture2D pauseTitleImg;
        Rectangle pauseTitleRec;

        //Store player speeds
        float playerSpeedX = 8f;
        float playerSpeedY;

        //Store player visual information
        bool isPlayerJumping = false;
        SpriteEffects playerFlip = SpriteEffects.None;
        Texture2D[] playerSprites = new Texture2D[4];
        Animation[] playerAnims = new Animation[4];

        //Store player position and rectangles
        Vector2 playerPos;
        Rectangle playerRec;
        Rectangle playerFeetRec;

        //Store how many times the player has jumped
        int jumpCount = 0;

        //Store the max number of bullets
        const int MAX_BULLETS = 35;

        //Store bullet damage
        int[] bulletDamage = new int[] { 20, 10, 20, 50 };
        float[] damageMultiplier = new float[] { 0f, 0f, 0f, 0f };

        //Store bullet speed and direction
        float bulletSpeed = 12.5f;
        int[] bulletDirs = new int[MAX_BULLETS];

        //Store bullet textures, rectangles, and positions
        Texture2D bulletImg;
        Rectangle[] bulletRecs = new Rectangle[MAX_BULLETS];
        Vector2[] bulletPos = new Vector2[MAX_BULLETS];

        //Store max number of enemies and enemies per round
        const int MAX_ENEMIES = 30;
        int numEnemies = 4;
        
        //Store enemy health
        int[] enemyHealth = new int[MAX_ENEMIES];
        float healthMultiplier = 1f;

        //Store enemy speed
        float enemySpeed = 2f;
        
        //Store enemy visual stuff
        SpriteEffects[] signMonsterFlip = new SpriteEffects[MAX_ENEMIES];
        Texture2D signMonsterImg;
        Animation[] signMonsterAnims = new Animation[MAX_ENEMIES];
        Vector2[] signMonsterPos = new Vector2[MAX_ENEMIES];

        //Store information regarding enemy death animation
        Texture2D monsterDeathImg;
        Animation[] monsterDeathAnims = new Animation[MAX_ENEMIES];
        Vector2[] monsterDeathPos = new Vector2[MAX_ENEMIES];

        //Boss stuff
        bool bossDay = false;
        int bossHealth;
        Texture2D bossIdleImg;
        Texture2D bossThrowImg;
        Animation[] bossAnims = new Animation[2];
        Vector2 bossPos;

        //Ice cream stuff
        float iceCreamSpeed = 10;
        int deltaX;
        int deltaY;
        float throwAngle;
        Vector2[] iceCreamSpdXY = new Vector2[5];
        int iceCreamRotateDeg;
        float iceCreamRotateRad;
        Texture2D iceCreamImg;
        Texture2D iceCreamSplatImg;
        Rectangle[] iceCreamRec = new Rectangle[5];
        Vector2[] iceCreamPos = new Vector2[5];
        Vector2 iceCreamOrigin;
        GameCircle[] iceCreamCircles = new GameCircle[5];

        //Store explosion
        Vector2 explosionPos;
        Texture2D explosionImg;
        Animation explosionAnim;

        //Store furniture textures and rectangles
        Texture2D doorImg;
        Texture2D door2Img;
        Rectangle doorRec;
        Rectangle door2Rec;
        Texture2D bedImg;
        Rectangle bedRec;

        //Store the forest ground
        Texture2D forestGroundImg;
        Rectangle forestGroundRec;

        //Store the shop animation
        Texture2D shopImg;
        Animation shopAnim;
        Vector2 shopPos;

        //Store the house exterior
        Texture2D homeImg;
        Rectangle homeRec;

        //Store the cool wizard cat
        Texture2D catImg;
        Animation catAnim;
        Vector2 catPos;

        //Store the jeep animation
        Texture2D jeepImg;
        Animation jeepAnim;
        Vector2 jeepPos;

        //Store the health meter and bar for plyer
        Texture2D healthMeterImg;
        Rectangle healthMeterRec;
        Texture2D healthBarImg;
        Rectangle healthBarRec;

        //Store the health meter a
        Texture2D bossHealthMeterImg;
        Rectangle bossHealthMeterRec;
        Texture2D bossHealthBarImg;
        Rectangle bossHealthBarRec;

        //Store keyboard key icons
        Texture2D[] keyboardIconImgs = new Texture2D[5];
        Rectangle[] keyboardIconRecs = new Rectangle[5];

        //Store the platforms the player can jump on
        Texture2D platformImg;
        Rectangle[] platformRecs = new Rectangle[5];

        //Store black rectangle and its transparency
        GameRectangle blackRec;
        float transparency = 0f;
        bool fadeout = false;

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

            //Change screen dimensions
            this.graphics.PreferredBackBufferWidth = 1500;
            this.graphics.PreferredBackBufferHeight = 780;
            IsMouseVisible = true;

            //Apply graphical changes
            this.graphics.ApplyChanges();

            //Store screenn dimensons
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
            //Create timer for transitions
            fadeTimer = new Timer(3000, false);

            //Create timer for recovery after player gets damaged
            recovery = new Timer(1000, true);

            //Create timer for how often boss throws
            throwTimer = new Timer(5000, true);

            //Create timers for each guns firerate
            fireRates[PISTOL] = new Timer(500, true);
            fireRates[SMG] = new Timer(100, true);
            fireRates[RIFLE] = new Timer(250, true);
            fireRates[SHOTGUN] = new Timer(1000, true);

            //Load background songs
            bgm[BGM_MENU] = Content.Load<Song>("Audio/BGM/MenuTheme");
            bgm[BGM_FOREST] = Content.Load<Song>("Audio/BGM/ForestTheme");
            bgm[BGM_BATTLE] = Content.Load<Song>("Audio/BGM/BattleTheme");
            bgm[BGM_BOSS] = Content.Load<Song>("Audio/BGM/BossTheme");
            bgm[BGM_GAMEOVER] = Content.Load<Song>("Audio/BGM/GameOverTheme");

            //Adjust media player settings
            MediaPlayer.Volume = 0.3f;
            MediaPlayer.IsRepeating = true;

            //Start playing the main menu theme
            MediaPlayer.Play(bgm[BGM_MENU]);

            //Load in ui sound effects
            sfxUI[SFX_UI_SELECT] = Content.Load<SoundEffect>("Audio/SFX/SFX_UI_MenuSelections");
            sfxUI[SFX_UI_EQUIP] = Content.Load<SoundEffect>("Audio/SFX/SFX_UI_Equip");
            sfxUI[SFX_UI_RESUME] = Content.Load<SoundEffect>("Audio/SFX/SFX_UI_Resume");
            sfxUI[SFX_UI_PAUSE] = Content.Load<SoundEffect>("Audio/SFX/SFX_UI_Pause");
            sfxUI[SFX_UI_SAVE] = Content.Load<SoundEffect>("Audio/SFX/SFX_UI_Saved");
            sfxUI[SFX_UI_SHOP] = Content.Load<SoundEffect>("Audio/SFX/SFX_UI_Shop");
            sfxUI[SFX_UI_EXIT] = Content.Load<SoundEffect>("Audio/SFX/SFX_UI_Exit");
            sfxUI[SFX_UI_CONFIRM] = Content.Load<SoundEffect>("Audio/SFX/SFX_UI_Confirm");

            //Load in gun shot sound effects
            gunShots[PISTOL] = Content.Load<SoundEffect>("Audio/SFX/22LR Single WAV");
            gunShots[SMG] = Content.Load<SoundEffect>("Audio/SFX/556 Single WAV");
            gunShots[RIFLE] = Content.Load<SoundEffect>("Audio/SFX/762x39 Single WAV");
            gunShots[SHOTGUN] = Content.Load<SoundEffect>("Audio/SFX/762x54r Single WAV");

            //Load in voice sound effects
            sfxVoice[SFX_DAMAGE] = Content.Load<SoundEffect>("Audio/SFX/damage_8_sean");
            sfxVoice[SFX_DEATH] = Content.Load<SoundEffect>("Audio/SFX/death_9_sean");
            sfxVoice[SFX_VICTORY] = Content.Load<SoundEffect>("Audio/SFX/completion_1_sean");

            //Load in other sound effects
            doorOpen = Content.Load<SoundEffect>("Audio/SFX/DoorOpen");
            monsterDeathSFX = Content.Load<SoundEffect>("Audio/SFX/Explosion");
            jump = Content.Load<SoundEffect>("Audio/SFX/Jump");
            jeepIgnition = Content.Load<SoundEffect>("Audio/SFX/JeepIgnition");
            itemGet = Content.Load<SoundEffect>("Audio/SFX/ItemGet");

            //Load in fonts
            fonts[FONT_HUD] = Content.Load<SpriteFont>("Fonts/HudFont");
            fonts[FONT_TITLE] = Content.Load<SpriteFont>("Fonts/TitleFont");
            fonts[FONT_SHOP] = Content.Load<SpriteFont>("Fonts/ShopFont");

            //Load in menu background textures
            bgMenuImgs[BG_MENU1] = Content.Load<Texture2D>("Images/Backgrounds/8");
            bgMenuImgs[BG_MENU2] = Content.Load<Texture2D>("Images/Backgrounds/7");
            bgMenuImgs[BG_MENU3] = Content.Load<Texture2D>("Images/Backgrounds/6");
            bgMenuImgs[BG_MENU4] = Content.Load<Texture2D>("Images/Backgrounds/5");
            bgMenuImgs[BG_MENU5] = Content.Load<Texture2D>("Images/Backgrounds/4");
            bgMenuImgs[BG_MENU6] = Content.Load<Texture2D>("Images/Backgrounds/3");
            bgMenuImgs[BG_MENU7] = Content.Load<Texture2D>("Images/Backgrounds/2");
            bgMenuImgs[BG_MENU8] = Content.Load<Texture2D>("Images/Backgrounds/1");

            //Load in forest background textures
            bgForestImgs[BG_FOREST1] = Content.Load<Texture2D>("Images/Backgrounds/background_layer_1");
            bgForestImgs[BG_FOREST2] = Content.Load<Texture2D>("Images/Backgrounds/background_layer_2");
            bgForestImgs[BG_FOREST3] = Content.Load<Texture2D>("Images/Backgrounds/background_layer_3");

            //Load in home background texture
            bgHomeImg = Content.Load<Texture2D>("Images/Backgrounds/Home_BG");

            //Load in shop gui background texture
            shopBgImg = Content.Load<Texture2D>("Images/Backgrounds/ShopBg");

            //Load in menu button textures
            menuBtnImgs[BTN_NEW_GAME] = Content.Load<Texture2D>("Images/Sprites/NewGameBtn1");
            menuBtnImgs[BTN_CONTINUE] = Content.Load<Texture2D>("Images/Sprites/ContinueBtn1");
            menuBtnImgs[BTN_INSTRUCTIONS] = Content.Load<Texture2D>("Images/Sprites/InstructionsBtn1");
            menuBtnImgs[BTN_EXIT] = Content.Load<Texture2D>("Images/Sprites/ExitBtn1");

            //Load in shop button textures
            shopBtnImgs[BTN_BUY] = Content.Load<Texture2D>("Images/Sprites/BuyBtn1");
            shopBtnImgs[BTN_UPGRADE] = Content.Load<Texture2D>("Images/Sprites/UpgradeBtn1");
            shopBtnImgs[BTN_SELECT] = Content.Load<Texture2D>("Images/Sprites/SelectBtn1");
            shopBtnImgs[BTN_SELECTED] = Content.Load<Texture2D>("Images/Sprites/SelectedBtn");
            shopBtnImgs[BTN_SELL] = Content.Load<Texture2D>("Images/Sprites/SellBtn1");

            //Load in other button textures
            otherBtnImgs[BTN_BACK] = Content.Load<Texture2D>("Images/Sprites/BackBtn1");
            otherBtnImgs[BTN_MENU] = Content.Load<Texture2D>("Images/Sprites/MenuBtn1");
            otherBtnImgs[BTN_RESUME] = Content.Load<Texture2D>("Images/Sprites/ResumeBtn1");

            //Load in save button textures
            saveBtnImgs[SAVE1] = Content.Load<Texture2D>("Images/Sprites/Save1Btn1");
            saveBtnImgs[SAVE2] = Content.Load<Texture2D>("Images/Sprites/Save2Btn1");
            saveBtnImgs[SAVE3] = Content.Load<Texture2D>("Images/Sprites/Save3Btn1");

            //Load in button textures for selected menu buttons
            menuBtnSelectImgs[BTN_NEW_GAME] = Content.Load<Texture2D>("Images/Sprites/NewGameBtn2");
            menuBtnSelectImgs[BTN_CONTINUE] = Content.Load<Texture2D>("Images/Sprites/ContinueBtn2");
            menuBtnSelectImgs[BTN_INSTRUCTIONS] = Content.Load<Texture2D>("Images/Sprites/InstructionsBtn2");
            menuBtnSelectImgs[BTN_EXIT] = Content.Load<Texture2D>("Images/Sprites/ExitBtn2");

            //Load in button textures for selected shop buttons
            shopBtnSelectImgs[BTN_BUY] = Content.Load<Texture2D>("Images/Sprites/BuyBtn2");
            shopBtnSelectImgs[BTN_UPGRADE] = Content.Load<Texture2D>("Images/Sprites/UpgradeBtn2");
            shopBtnSelectImgs[BTN_SELECT] = Content.Load<Texture2D>("Images/Sprites/SelectBtn2");
            shopBtnSelectImgs[BTN_SELL] = Content.Load<Texture2D>("Images/Sprites/SellBtn2");

            //Load in button textures for selected buttons
            otherBtnSelectImgs[BTN_BACK] = Content.Load<Texture2D>("Images/Sprites/BackBtn2");
            otherBtnSelectImgs[BTN_MENU] = Content.Load<Texture2D>("Images/Sprites/MenuBtn2");
            otherBtnSelectImgs[BTN_RESUME] = Content.Load<Texture2D>("Images/Sprites/ResumeBtn2");

            //Load in buttonn textures for selected save buttons
            saveBtnSelectImgs[SAVE1] = Content.Load<Texture2D>("Images/Sprites/Save1Btn2");
            saveBtnSelectImgs[SAVE2] = Content.Load<Texture2D>("Images/Sprites/Save2Btn2");
            saveBtnSelectImgs[SAVE3] = Content.Load<Texture2D>("Images/Sprites/Save3Btn2");

            //Load in gun textures
            gunImgs[PISTOL] = Content.Load<Texture2D>("Images/Sprites/M1911");
            gunImgs[SMG] = Content.Load<Texture2D>("Images/Sprites/MP5");
            gunImgs[RIFLE] = Content.Load<Texture2D>("Images/Sprites/Honeybadger");
            gunImgs[SHOTGUN] = Content.Load<Texture2D>("Images/Sprites/MP-133");

            //Load in menu title texture
            menuTitleImg = Content.Load<Texture2D>("Images/Sprites/MenuTitle");
            pauseTitleImg = Content.Load<Texture2D>("Images/Sprites/Pause Title");

            //Load in player animation textures
            playerSprites[IDLE] = Content.Load<Texture2D>("Animation/Gunner_Black_Idle");
            playerSprites[RUN] = Content.Load<Texture2D>("Animation/Gunner_Black_Run");
            playerSprites[JUMP] = Content.Load<Texture2D>("Animation/Gunner_Black_Jump");
            playerSprites[DEATH] = Content.Load<Texture2D>("Animation/Gunner_Black_Death");

            //Load in interactive home furniture textures
            doorImg = Content.Load<Texture2D>("Images/Sprites/Door");
            door2Img = Content.Load<Texture2D>("Images/Sprites/Door2");
            bedImg = Content.Load<Texture2D>("Images/Sprites/Bed");

            //Load in forest ground texture
            forestGroundImg = Content.Load<Texture2D>("Images/Sprites/ForestGround");

            //Load in building textures
            shopImg = Content.Load<Texture2D>("Animation/shop_anim");
            homeImg = Content.Load<Texture2D>("Images/Sprites/Home");

            //Load in cool wizard cat animation texture
            catImg = Content.Load<Texture2D>("Animation/Cat");

            //Load in jeep texture
            jeepImg = Content.Load<Texture2D>("Animation/Jeep");

            //load in bullet texture
            bulletImg = Content.Load<Texture2D>("Images/Sprites/SpongeBullet");

            //Load in sign monster texture
            signMonsterImg = Content.Load<Texture2D>("Animation/SignMonsterWalk");
            monsterDeathImg = Content.Load<Texture2D>("Animation/SignMonsterDeath");

            //Load in Health meter and bar textures
            healthMeterImg = Content.Load<Texture2D>("Images/Sprites/HealthMeter");
            healthBarImg = Content.Load<Texture2D>("Images/Sprites/HealthBar");

            //Load i
            bossHealthMeterImg = Content.Load<Texture2D>("Images/Sprites/Boarder1");
            bossHealthBarImg = Content.Load<Texture2D>("Images/Sprites/Bar2");

            //Load in droppable item textures
            itemImgs[WOOD] = Content.Load<Texture2D>("Images/Sprites/Wood");
            itemImgs[ROPE] = Content.Load<Texture2D>("Images/Sprites/Rope");
            itemImgs[GEM] = Content.Load<Texture2D>("Images/Sprites/Gem");

            //Load in keyboard key icon textures
            keyboardIconImgs[ARROW_LEFT] = Content.Load<Texture2D>("Images/Sprites/keyboard_73");
            keyboardIconImgs[ARROW_RIGHT] = Content.Load<Texture2D>("Images/Sprites/keyboard_72");
            keyboardIconImgs[ARROW_UP] = Content.Load<Texture2D>("Images/Sprites/keyboard_70");
            keyboardIconImgs[KEY_Z] = Content.Load<Texture2D>("Images/Sprites/keyboard_32");
            keyboardIconImgs[KEY_X] = Content.Load<Texture2D>("Images/Sprites/keyboard_33");

            //Load in platform texture
            platformImg = Content.Load<Texture2D>("Images/Sprites/Platform");

            //Load in boss textures
            bossIdleImg = Content.Load<Texture2D>("Animation/BossIdle");
            bossThrowImg = Content.Load<Texture2D>("Animation/BossThrow");

            //Load in ice cream textures 
            iceCreamImg = Content.Load<Texture2D>("Images/Sprites/IceCream");
            iceCreamSplatImg = Content.Load<Texture2D>("Animation/IceCreamSplat");

            //Load in explosion texture
            explosionImg = Content.Load<Texture2D>("Animation/Explosion");

            //Create rectangle for world bounderies
            worldBounds = new Rectangle(0, 0, screenWidth * 2, screenHeight);
            worldBounds2 = new Rectangle(0, -390, screenWidth * 2, (int)(screenHeight * 1.5));

            //Create rectangles for the menu buttons
            for (int i = 0; i < menuBtnRecs.Length; i++)
            {
                menuBtnRecs[i] = new Rectangle((int)(750 - menuBtnImgs[i].Width * 0.5), 375 + i * 75, menuBtnImgs[i].Width, menuBtnImgs[i].Height);
            }

            //Create a rectangle for the shop gui background
            shopBgRec = new Rectangle((int)(750 - shopBgImg.Width * 6), (int)(390 - shopBgImg.Height * 3), shopBgImg.Width * 12, shopBgImg.Height * 6);

            //Create rectangles for the buy buttons
            for (int i = 0; i < buyBtnRecs.Length; i++)
            {
                buyBtnRecs[i] = new Rectangle(shopBgRec.X + 69 + i * 288, shopBgRec.Y + 140, shopBtnImgs[BTN_BUY].Width, shopBtnImgs[BTN_BUY].Height);
            }

            //Create rectangles for the upgrade buttons
            for (int i = 0; i < upgradeBtnRecs.Length; i++)
            {
                upgradeBtnRecs[i] = new Rectangle(shopBgRec.X + 69 + i * 288, shopBgRec.Y + 140, shopBtnImgs[BTN_UPGRADE].Width, shopBtnImgs[BTN_UPGRADE].Height);
            }

            //Create rectangles for the select buttons
            for (int i = 0; i < selectBtnRecs.Length; i++)
            {
                selectBtnRecs[i] = new Rectangle(shopBgRec.X + 69 + i * 288, shopBgRec.Y + 200, shopBtnImgs[BTN_SELECT].Width, shopBtnImgs[BTN_SELECT].Height);
            }

            //Create rectangles for the sell buttons
            for (int i = 0; i < sellBtnRecs.Length; i++)
            {
                sellBtnRecs[i] = new Rectangle(shopBgRec.X + 115 + i * 384, shopBgRec.Y + 400, shopBtnImgs[BTN_SELL].Width, shopBtnImgs[BTN_SELL].Height);
            }

            //Create rectangles for the save buttons
            for (int i = 0; i < saveBtnRecs.Length; i++)
            {
                saveBtnRecs[i] = new Rectangle((int)(750 - saveBtnImgs[i].Width), 250 + i * 150, saveBtnImgs[i].Width * 2, saveBtnImgs[i].Height * 2);
                dateTextPos[i] = new Vector2(saveBtnRecs[i].X, saveBtnRecs[i].Bottom + 5);
            }

            //Create rectangle for the selected button
            selectedBtnRec = selectBtnRecs[PISTOL];

            //Create rectangles for the other buttons
            otherBtnRecs[BTN_BACK] = new Rectangle((int)(750 - otherBtnImgs[BTN_BACK].Width * 0.5), shopBgRec.Height, otherBtnImgs[BTN_BACK].Width, otherBtnImgs[BTN_BACK].Height);
            otherBtnRecs[BTN_MENU] = new Rectangle((int)(750 - otherBtnImgs[BTN_MENU].Width * 0.5), 375, otherBtnImgs[BTN_MENU].Width, otherBtnImgs[BTN_MENU].Height);
            otherBtnRecs[BTN_RESUME] = new Rectangle((int)(750 - otherBtnImgs[BTN_RESUME].Width * 0.5), 300, otherBtnImgs[BTN_RESUME].Width, otherBtnImgs[BTN_RESUME].Height);

            //Create rectangles for each gun
            for (int i = 0; i < gunRecs.Length; i++)
            {
                gunRecs[i] = new Rectangle((int)(buyBtnRecs[i].Center.X - gunImgs[i].Width), buyBtnRecs[i].Top - gunImgs[i].Height * 2 - 40, gunImgs[i].Width * 2, gunImgs[i].Height * 2);
            }

            //Create rectangles for each droppable item
            for (int i = 0; i < itemRecs.Length; i++)
            {
                itemRecs[i] = new Rectangle((int)(sellBtnRecs[i].Center.X - itemImgs[i].Width * 1.5), sellBtnRecs[i].Top - itemImgs[i].Height * 3 - 40, itemImgs[i].Width * 3, itemImgs[i].Height * 3);
            }

            //Create a rectangle for the menu title
            menuTitleRec = new Rectangle((int)(750 - menuTitleImg.Width * 1.5), 50, menuTitleImg.Width * 3, menuTitleImg.Height * 3);
            pauseTitleRec = new Rectangle((int)(750 - pauseTitleImg.Width * 1.5), 50, pauseTitleImg.Width * 3, pauseTitleImg.Height * 3);

            //Create rectangles for each menu background layer
            for (int i = 0; i < bgMenuRecs.Length; i++)
            {
                bgMenuRecs[i] = new Rectangle(0, 0, screenWidth, screenHeight);
            }
            for (int i = 0; i < bgMenuRecs2.Length; i++)
            {
                bgMenuRecs2[i] = new Rectangle(screenWidth, 0, screenWidth, screenHeight);
            }

            //Create rectangles for each forest background layer
            for (int i = 0; i < bgForestRecs.Length; i++)
            {
                bgForestRecs[i] = new Rectangle(0, 0, screenWidth, screenHeight);
            }
            for (int i = 0; i < bgForestRecs2.Length; i++)
            {
                bgForestRecs2[i] = new Rectangle(screenWidth, 0, screenWidth, screenHeight);
            }

            //Create rectangle for forest ground
            forestGroundRec = new Rectangle(0, screenHeight - forestGroundImg.Height, forestGroundImg.Width, forestGroundImg.Height);

            //Create rectanlge for home background
            bgHomeRec = new Rectangle((int)(750 - bgHomeImg.Width * 2), (int)(390 - bgHomeImg.Height * 2), bgHomeImg.Width * 4, bgHomeImg.Height * 4);

            //Create rectangles for home furniture
            bedRec = new Rectangle(bgHomeRec.X + 20, bgHomeRec.Bottom - bedImg.Height * 4, bedImg.Width * 4, bedImg.Height * 4);
            doorRec = new Rectangle(bgHomeRec.Right - 200, bgHomeRec.Bottom - doorImg.Height * 4, doorImg.Width * 4, doorImg.Height * 4);
            door2Rec = new Rectangle(1575, forestGroundRec.Y - (int)(door2Img.Height * 0.65), (int)(door2Img.Width * 0.7), (int)(door2Img.Height * 0.65));

            //Set player position
            playerPos = new Vector2(500, bgHomeRec.Bottom - 126);

            //Create animations for each player state
            playerAnims[IDLE] = new Animation(playerSprites[IDLE], 5, 1, 5, 0, Animation.NO_IDLE, Animation.ANIMATE_FOREVER, 9, playerPos, 3.5f, true);
            playerAnims[RUN] = new Animation(playerSprites[RUN], 6, 1, 6, 0, Animation.NO_IDLE, Animation.ANIMATE_FOREVER, 7, playerPos, 3.5f, true);
            playerAnims[JUMP] = new Animation(playerSprites[JUMP], 2, 1, 2, 0, Animation.NO_IDLE, Animation.ANIMATE_FOREVER, 30, playerPos, 3.5f, true);
            playerAnims[DEATH] = new Animation(playerSprites[DEATH], 8, 1, 8, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 7, playerPos, 3.5f, true);

            //Create player rectangles
            playerRec = new Rectangle((int)playerPos.X, (int)playerPos.Y, playerAnims[IDLE].destRec.Width, playerAnims[IDLE].destRec.Height);
            playerFeetRec = new Rectangle(playerRec.X + (int)(0.15f * playerRec.Width), playerRec.Y + (int)(playerRec.Height * 0.75f), (int)(playerRec.Width * 0.7f), (int)(playerRec.Height * 0.25f));

            //Create animation for the shop
            shopPos = new Vector2(50, forestGroundRec.Top - shopImg.Height * 3.5f);
            shopAnim = new Animation(shopImg, 6, 1, 6, 0, Animation.NO_IDLE, Animation.ANIMATE_FOREVER, 4, shopPos, 3.5f, true);

            //Create rectangle for players home
            homeRec = new Rectangle(700, (int)(forestGroundRec.Top - homeImg.Height * 0.65), (int)(homeImg.Width * 0.7), (int)(homeImg.Height * 0.65));

            //Create new camera
            cam = new Cam2D(GraphicsDevice.Viewport, worldBounds, 0f, 4f, 0f, playerRec);

            //Create animation for the really cool wizard cat
            catPos = new Vector2(shopAnim.destRec.Right + 50, forestGroundRec.Top - catImg.Height * 2);
            catAnim = new Animation(catImg, 8, 1, 8, 0, Animation.NO_IDLE, Animation.ANIMATE_FOREVER, 10, catPos, 2f, true);

            //Create animation for the jeep
            jeepPos = new Vector2(homeRec.Right + 250, forestGroundRec.Top - jeepImg.Height * 2);
            jeepAnim = new Animation(jeepImg, 3, 1, 3, 0, Animation.NO_IDLE, Animation.ANIMATE_FOREVER, 5, jeepPos, 2f, true);

            //Creat bullet rectangles
            for (int i = 0; i < bulletRecs.Length; i++)
            {
                bulletRecs[i] = new Rectangle((int)inactive.X, (int)inactive.Y, bulletImg.Width * 3, bulletImg.Height * 3);
                bulletPos[i] = inactive;
            }

            //Create enemy Rectangles
            for (int i = 0; i < signMonsterAnims.Length; i++)
            {
                signMonsterPos[i] = inactive;
                monsterDeathPos[i] = inactive;
                signMonsterAnims[i] = new Animation(signMonsterImg, 8, 1, 8, 0, Animation.NO_IDLE, Animation.ANIMATE_FOREVER, 10, signMonsterPos[i], 2f, false);
                monsterDeathAnims[i] = new Animation(monsterDeathImg, 8, 1, 8, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 10, monsterDeathPos[i], 2f, false);
                signMonsterFlip[i] = SpriteEffects.FlipHorizontally;
                enemyHealth[i] = 100;
            }

            //Create boss animation
            bossPos = inactive;
            bossAnims[BOSS_IDLE] = new Animation(bossIdleImg, 8, 1, 8, 0, Animation.NO_IDLE, Animation.ANIMATE_FOREVER, 4, bossPos, 5f, true);
            bossAnims[BOSS_THROW] = new Animation(bossThrowImg, 3, 1, 3, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 8, bossPos, 5f, false);

            //Create ice cream splat animation
            for (int i = 0; i < iceCreamPos.Length; i++)
            {
                iceCreamPos[i] = inactive;
                iceCreamRec[i] = new Rectangle((int)iceCreamPos[i].X, (int)iceCreamPos[i].Y, iceCreamImg.Width * 5, iceCreamImg.Height * 5);
                iceCreamOrigin = new Vector2(iceCreamImg.Width / 2, iceCreamImg.Height / 2);
                iceCreamCircles[i] = new GameCircle(GraphicsDevice, new Vector2(iceCreamRec[i].Center.X, iceCreamRec[i].Center.Y), iceCreamRec[i].Width / 2 - 5);
                iceCreamRotateDeg = 360;
            }

            //Create rectangles for the health meter and bar
            healthMeterRec = new Rectangle(20, 20, healthMeterImg.Width * 3, healthMeterImg.Height * 3);
            healthBarRec = new Rectangle(77, 44, 168, 12);

            //Create rectangles for the boss health bar and meter
            bossHealthMeterRec = new Rectangle((int)(750 - bossHealthMeterImg.Width * 0.5), 50, bossHealthMeterImg.Width, bossHealthMeterImg.Height);
            bossHealthBarRec = new Rectangle(bossHealthMeterRec.X, bossHealthMeterRec.Y, bossHealthBarImg.Width, bossHealthBarImg.Height);

            //Create rectangle for selected gun
            gunSelectedRec = new Rectangle(40, 100, gunRecs[gunSelected].Width, gunRecs[gunSelected].Height);

            //Create rectangles for droppable items
            for (int i = 0; i < MAX_ENEMIES; i++)
            {
                woodRecs[i] = new Rectangle((int)inactive.X, (int)inactive.Y, itemImgs[WOOD].Width, itemImgs[WOOD].Height);
                ropeRecs[i] = new Rectangle((int)inactive.X, (int)inactive.Y, itemImgs[ROPE].Width, itemImgs[ROPE].Height);
                gemRecs[i] = new Rectangle((int)inactive.X, (int)inactive.Y, itemImgs[GEM].Width, itemImgs[GEM].Height);
            }

            //Create explosion 
            explosionPos = inactive;
            explosionAnim = new Animation(explosionImg, 31, 1, 31, 0, Animation.NO_IDLE, Animation.ANIMATE_ONCE, 1, explosionPos, 10f, false);

            //Create rectangles for each keyboard icon
            keyboardIconRecs[ARROW_LEFT] = new Rectangle(1100, 150, keyboardIconImgs[ARROW_LEFT].Width * 2, keyboardIconImgs[ARROW_LEFT].Height * 2);
            keyboardIconRecs[ARROW_RIGHT] = new Rectangle(keyboardIconRecs[ARROW_LEFT].Right + 10, 150, keyboardIconImgs[ARROW_LEFT].Width * 2, keyboardIconImgs[ARROW_LEFT].Height * 2);
            keyboardIconRecs[ARROW_UP] = new Rectangle(1100, 250, keyboardIconImgs[ARROW_LEFT].Width * 2, keyboardIconImgs[ARROW_LEFT].Height * 2);
            keyboardIconRecs[KEY_Z] = new Rectangle(1100, 350, keyboardIconImgs[ARROW_LEFT].Width * 2, keyboardIconImgs[ARROW_LEFT].Height * 2);
            keyboardIconRecs[KEY_X] = new Rectangle(1100, 450, keyboardIconImgs[ARROW_LEFT].Width * 2, keyboardIconImgs[ARROW_LEFT].Height * 2);

            //Create rectangles for each platform
            platformRecs[0] = new Rectangle(600, 450, platformImg.Width, platformImg.Height);
            platformRecs[1] = new Rectangle(1200, 175, platformImg.Width, platformImg.Height);
            platformRecs[2] = new Rectangle(1800, 425, platformImg.Width, platformImg.Height);
            platformRecs[3] = new Rectangle(400, 0, platformImg.Width, platformImg.Height);
            platformRecs[4] = new Rectangle(2000, 0, platformImg.Width, platformImg.Height);

            blackRec = new GameRectangle(GraphicsDevice, new Rectangle(0, 0, screenWidth, screenHeight), 1f);

            OpenDates();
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
                    MenuUpdate();
                    break;
                case INSTRUCTIONS:
                    InstructionUpdate();
                    break;
                case SAVE:
                    SaveUpdate();
                    break;
                case HOME:
                    HomeUpdate(gameTime);
                    break;
                case FOREST:
                    ForestUpdate(gameTime);
                    break;
                case SHOP:
                    ShopUpdate();
                    break;
                case GAMEPLAY:
                    GameplayUpdate(gameTime);
                    break;
                case PAUSE:
                    PauseUpdate();
                    break;
                case FADE:
                    FadeUpdate(gameTime);
                    break;
                case DEAD:
                    DeadUpdate(gameTime);
                    break;
                case DAYWON:
                    DayWonUpdate(gameTime);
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
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here
            switch (gameState)
            {
                case MENU:
                    MenuDraw();
                    break;
                case INSTRUCTIONS:
                    InstructionDraw();
                    break;
                case SAVE:
                    SaveDraw();
                    break;
                case HOME:
                    HomeDraw();
                    break;
                case FOREST:
                    ForestDraw();
                    break;
                case SHOP:
                    ForestDraw();
                    ShopDraw();
                    break;
                case GAMEPLAY:
                    GameplayDraw();
                    break;
                case PAUSE:
                    PauseDraw();
                    break;
                case FADE:
                    if (fadeTimer.IsFinished())
                    {
                        GameplayDraw();
                    }
                    else
                    {
                        ForestDraw();
                    }
                    FadeDraw();
                    break;
                case DEAD:
                    if (fadeTimer.IsFinished())
                    {
                        HomeDraw();
                    }
                    else
                    {
                        GameplayDraw();
                    }
                    DeadDraw();
                    break;
                case DAYWON:
                    if (fadeTimer.IsFinished())
                    {
                        ForestDraw();
                    }
                    else
                    {
                        GameplayDraw();
                    }
                    DayWonDraw();
                    break;
            }

            base.Draw(gameTime);
        }

        //Pre: None
        //Post: None
        //Desc: Update code for the menu
        private void MenuUpdate()
        {
            UpdateMenuBg();

            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                if (menuBtnRecs[BTN_NEW_GAME].Contains(mouse.Position))
                {
                    sfxUI[SFX_UI_SELECT].CreateInstance().Play();
                    openOrCreate = "Create";
                    gameState = SAVE;
                }
                else if (menuBtnRecs[BTN_CONTINUE].Contains(mouse.Position))
                {
                    sfxUI[SFX_UI_SELECT].CreateInstance().Play();
                    openOrCreate = "Open";
                    gameState = SAVE;
                }
                else if (menuBtnRecs[BTN_INSTRUCTIONS].Contains(mouse.Position))
                {
                    sfxUI[SFX_UI_SELECT].CreateInstance().Play();
                    gameState = INSTRUCTIONS;
                }
                else if (menuBtnRecs[BTN_EXIT].Contains(mouse.Position))
                {
                    sfxUI[SFX_UI_EXIT].CreateInstance().Play();
                    Exit();
                }
            }
        }

        //Pre: None 
        //Post: None
        //Desc: Draw code for the menu
        private void MenuDraw()
        {
            spriteBatch.Begin();

            //Draw backgrounds
            DrawMenuBG();

            //Draw menu title
            spriteBatch.Draw(menuTitleImg, menuTitleRec, Color.White);

            //Draw menu buttons
            for (int i = 0; i < menuBtnRecs.Length; i++)
            {
                spriteBatch.Draw(menuBtnImgs[i], menuBtnRecs[i], Color.White);
            }

            //Draw selected button when the player hovers over said button
            for (int i = 0; i < menuBtnRecs.Length; i++)
            {
                if (menuBtnRecs[i].Contains(mouse.Position))
                {
                    spriteBatch.Draw(menuBtnSelectImgs[i], menuBtnRecs[i], Color.White);
                }
            }

            spriteBatch.End();
        }

        //Pre: None
        //Post: None
        //Desc: Update code for the instructions state
        private void InstructionUpdate()
        {
            UpdateMenuBg();

            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                if (otherBtnRecs[BTN_BACK].Contains(mouse.Position))
                {
                    sfxUI[SFX_UI_SELECT].CreateInstance().Play();
                    gameState = MENU;
                }
            }
        }

        //Pre: None
        //Post: None
        //Desc: Draw code for the instructions state
        private void InstructionDraw()
        {
            spriteBatch.Begin();

            DrawMenuBG();

            spriteBatch.Draw(otherBtnImgs[BTN_BACK], otherBtnRecs[BTN_BACK], Color.White);

            if (otherBtnRecs[BTN_BACK].Contains(mouse.Position))
            {
                spriteBatch.Draw(otherBtnSelectImgs[BTN_BACK], otherBtnRecs[BTN_BACK], Color.White);
            }

            AlignTextCenter(fonts[FONT_HUD], "CONTROLS", new Vector2(52, 52), Color.Black, false);
            AlignTextCenter(fonts[FONT_HUD], "CONTROLS", new Vector2(50, 50), Color.White, false);

            spriteBatch.DrawString(fonts[FONT_HUD], "Use left and right arrow keys to move", new Vector2(302, 152), Color.Black);
            spriteBatch.DrawString(fonts[FONT_HUD], "Use left and right arrow keys to move", new Vector2(300, 150), Color.White);
            spriteBatch.DrawString(fonts[FONT_HUD], "Use up arrow key to interact with objects", new Vector2(302, 252), Color.Black);
            spriteBatch.DrawString(fonts[FONT_HUD], "Use up arrow key to interact with objects", new Vector2(300, 250), Color.White);
            spriteBatch.DrawString(fonts[FONT_HUD], "Use z key to jump", new Vector2(302, 352), Color.Black);
            spriteBatch.DrawString(fonts[FONT_HUD], "Use z key to jump", new Vector2(300, 350), Color.White);
            spriteBatch.DrawString(fonts[FONT_HUD], "Use x key to shoot bullets", new Vector2(302, 452), Color.Black);
            spriteBatch.DrawString(fonts[FONT_HUD], "Use x key to shoot bullets", new Vector2(300, 450), Color.White);


            for (int i = 0; i < keyboardIconImgs.Length; i++)
            {
                spriteBatch.Draw(keyboardIconImgs[i], keyboardIconRecs[i], Color.White);
            }

            spriteBatch.End();
        }

        //Pre: None
        //Post: None
        //Desc: Update code for the save state
        private void SaveUpdate()
        {
            //Move menu background 
            UpdateMenuBg();

            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                if (saveBtnRecs[SAVE1].Contains(mouse.Position))
                {
                    MediaPlayer.Stop();
                    MediaPlayer.Play(bgm[BGM_FOREST]);
                    sfxUI[SFX_UI_SELECT].CreateInstance().Play();

                    selectedSaveFile = "GameSave1.txt";
                    selectedSaveNumber = SAVE1;
                    if (openOrCreate.Equals("Open"))
                    {
                        OpenSave(selectedSaveFile);
                    }

                    IsMouseVisible = false;
                    playerPos.Y = bgHomeRec.Bottom - playerRec.Height;
                    playerPos.X = 500;
                    gameState = HOME;
                }
                else if (saveBtnRecs[SAVE2].Contains(mouse.Position))
                {
                    MediaPlayer.Stop();
                    MediaPlayer.Play(bgm[BGM_FOREST]);
                    sfxUI[SFX_UI_SELECT].CreateInstance().Play();

                    selectedSaveFile = "GameSave2.txt";
                    selectedSaveNumber = SAVE2;
                    if (openOrCreate.Equals("Open"))
                    {
                        OpenSave(selectedSaveFile);
                    }

                    IsMouseVisible = false;
                    playerPos.Y = bgHomeRec.Bottom - playerRec.Height;
                    playerPos.X = 500;
                    gameState = HOME;
                }
                else if (saveBtnRecs[SAVE3].Contains(mouse.Position))
                {
                    MediaPlayer.Stop();
                    MediaPlayer.Play(bgm[BGM_FOREST]);
                    sfxUI[SFX_UI_SELECT].CreateInstance().Play();

                    selectedSaveFile = "GameSave3.txt";
                    selectedSaveNumber = SAVE3;
                    if (openOrCreate.Equals("Open"))
                    {
                        OpenSave(selectedSaveFile);
                    }

                    IsMouseVisible = false;
                    playerPos.Y = bgHomeRec.Bottom - playerRec.Height;
                    playerPos.X = 500;
                    gameState = HOME;
                }
            }
        }

        //Pre: None
        //Post: None
        //Desc: Draw code for the save state
        private void SaveDraw()
        {
            spriteBatch.Begin();
            //Draw background
            DrawMenuBG();

            //Draw save buttons
            for (int i = 0; i < saveBtnRecs.Length; i++)
            {
                spriteBatch.Draw(saveBtnImgs[i], saveBtnRecs[i], Color.White);
            }

            //Draw selected button when the player hovers over said button
            for (int i = 0; i < saveBtnRecs.Length; i++)
            {
                if (saveBtnRecs[i].Contains(mouse.Position))
                {
                    spriteBatch.Draw(saveBtnSelectImgs[i], saveBtnRecs[i], Color.White);
                }
            }

            //Draw the date the save file was last saved
            for (int i = 0; i < dateSaved.Length; i++)
            {
                spriteBatch.DrawString(fonts[FONT_SHOP], "Last Saved: " + dateSaved[i], new Vector2(dateTextPos[i].X + 2, dateTextPos[i].Y + 2), Color.Black);
                spriteBatch.DrawString(fonts[FONT_SHOP], "Last Saved: " + dateSaved[i], dateTextPos[i], Color.White);
            }

            spriteBatch.End();
        }

        //Pre: GameTime gameTime to update animations and timers
        //Post: None
        //Desc: Gameplay update code for when the user is at home
        private void HomeUpdate(GameTime gameTime)
        {
            playerAnims[IDLE].Update(gameTime);
            playerAnims[RUN].Update(gameTime);
            playerAnims[JUMP].Update(gameTime);
            playerAnims[DEATH].Update(gameTime);
            UpdatePlayerRecs();

            CheckForInput(bgHomeRec);

            if (playerRec.Bottom > bgHomeRec.Bottom)
            {
                isPlayerJumping = false;
                playerPos.Y = bgHomeRec.Bottom - playerRec.Height;
                jumpCount = 0;
                playerSpeedY = 0;
            }

            //Check if player interacts with bed
            if (playerRec.Intersects(bedRec) && kb.IsKeyDown(Keys.Up) && !prevKb.IsKeyDown(Keys.Up))
            {
                sfxUI[SFX_UI_SAVE].CreateInstance().Play();
                playerHealth = 100;
                SaveGame(selectedSaveFile);
                healthBarRec.Width = (int)(168 * (playerHealth / 100f));
            }

            //Check if
            if (playerRec.Intersects(doorRec) && kb.IsKeyDown(Keys.Up) && !prevKb.IsKeyDown(Keys.Up))
            {
                doorOpen.CreateInstance().Play();
                playerPos.Y = forestGroundRec.Y - playerRec.Height;
                playerPos.X = door2Rec.X;
                cam = new Cam2D(GraphicsDevice.Viewport, worldBounds, 0f, 4f, 0f, playerRec);
                gameState = FOREST;
            }
        }

        //Pre: None
        //Post: None
        //Desc: Gameplay draw code for when the user is at home
        private void HomeDraw()
        {
            spriteBatch.Begin();

            //Draw background
            spriteBatch.Draw(bgHomeImg, bgHomeRec, Color.White);

            //Draw door and bed
            spriteBatch.Draw(bedImg, bedRec, Color.White);
            spriteBatch.Draw(doorImg, doorRec, Color.White);

            //Draw player
            playerAnims[playerState].Draw(spriteBatch, Color.White, playerFlip);

            DrawHud();

            spriteBatch.End();
        }

        //Pre: GameTime gameTime
        //Post: None
        //Desc: Gameplay update code for when the user is in the forest clearing
        private void ForestUpdate(GameTime gameTime)
        {
            shopAnim.Update(gameTime);
            jeepAnim.Update(gameTime);
            catAnim.Update(gameTime);
            playerAnims[IDLE].Update(gameTime);
            playerAnims[RUN].Update(gameTime);
            playerAnims[JUMP].Update(gameTime);
            playerAnims[DEATH].Update(gameTime);

            UpdatePlayerRecs();

            for (int i = 0; i < bgForestRecs.Length; i++)
            {
                if (bgForestRecs[i].Right <= 0)
                {
                    bgForestRecs[i].X = bgForestRecs2[i].Right;
                }
                else if (bgForestRecs[i].X >= screenWidth)
                {
                    bgForestRecs[i].X = bgForestRecs2[i].X - screenWidth;
                }
            }

            for (int i = 0; i < bgForestRecs2.Length; i++)
            {
                if (bgForestRecs2[i].Right <= 0)
                {
                    bgForestRecs2[i].X = bgForestRecs[i].Right;
                }
                else if (bgForestRecs2[i].X >= screenWidth)
                {
                    bgForestRecs2[i].X = bgForestRecs[i].X - screenWidth;
                }
            }

            CheckForInput(worldBounds);

            if (playerRec.Bottom > forestGroundRec.Top)
            {
                isPlayerJumping = false;
                playerPos.Y = forestGroundRec.Top - playerRec.Height;
                jumpCount = 0;
                playerSpeedY = 0;
            }

            //Check if player interacts with door
            if (door2Rec.Intersects(playerRec) && kb.IsKeyDown(Keys.Up) && !prevKb.IsKeyDown(Keys.Up))
            {
                doorOpen.CreateInstance().Play();
                playerPos.Y = bgHomeRec.Bottom - playerRec.Height;
                playerPos.X = doorRec.X;
                gameState = HOME;
            }

            //Check if player interacts with shop
            if (playerRec.Intersects(shopAnim.destRec) && kb.IsKeyDown(Keys.Up) && !prevKb.IsKeyDown(Keys.Up))
            {
                IsMouseVisible = true;
                sfxUI[SFX_UI_SHOP].CreateInstance().Play();
                playerPos.Y = forestGroundRec.Y - playerRec.Height;
                gameState = SHOP;
            }

            //Check if player interacts with jeep
            if (jeepAnim.destRec.Intersects(playerRec) && kb.IsKeyDown(Keys.Up) && !prevKb.IsKeyDown(Keys.Up))
            {
                jeepIgnition.CreateInstance().Play();
                MediaPlayer.Stop();

                ResetDay();
                playerPos.X = 100;
                playerFlip = SpriteEffects.None;
                cam = new Cam2D(GraphicsDevice.Viewport, worldBounds2, 0f, 4f, 0f, playerRec);

                fadeTimer.Activate();
                gameState = FADE;
            }

            //Look at player
            cam.LookAt(playerRec);
        }

        //Pre: None
        //Post: None
        //Desc: Gameplay draw code for when the user is in the forest clearing
        private void ForestDraw()
        {
            spriteBatch.Begin();

            //Draw forest background
            for (int i = 0; i < bgForestRecs.Length; i++)
            {
                spriteBatch.Draw(bgForestImgs[i], bgForestRecs[i], Color.White);
                spriteBatch.Draw(bgForestImgs[i], bgForestRecs2[i], Color.White);
            }

            DrawHud();

            spriteBatch.End();

            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, null, null, null, null, cam.GetTransformation());

            //Draw forest ground
            spriteBatch.Draw(forestGroundImg, forestGroundRec, Color.White);

            //Draw home
            spriteBatch.Draw(homeImg, homeRec, Color.White);

            //Draw door
            spriteBatch.Draw(door2Img, door2Rec, Color.White);

            //Draw shop
            shopAnim.Draw(spriteBatch, Color.White, SpriteEffects.None);

            //Draw jeep
            jeepAnim.Draw(spriteBatch, Color.White, SpriteEffects.FlipHorizontally);

            //Draw cat
            if (catAnim.destRec.Center.X > playerRec.Center.X)
            {
                catAnim.Draw(spriteBatch, Color.White, SpriteEffects.None);
            }
            else
            {
                catAnim.Draw(spriteBatch, Color.White, SpriteEffects.FlipHorizontally);
            }

            //Draw player sprites for current player state
            playerAnims[playerState].Draw(spriteBatch, Color.White, playerFlip);

            spriteBatch.End();
        }

        //Pre: None
        //Post: None
        //Desc: Update code for the shop menu
        private void ShopUpdate()
        {
            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                for (int i = 0; i < buyBtnRecs.Length; i++)
                {
                    if (buyBtnRecs[i].Contains(mouse.Position) && !isGunOwned[i] && coins >= buyPrice)
                    {
                        sfxUI[SFX_UI_CONFIRM].CreateInstance().Play();
                        coins -= buyPrice;
                        isGunOwned[i] = true;
                    }
                    else if (upgradeBtnRecs[i].Contains(mouse.Position) && isGunOwned[i] && coins >= upgradePrice[i])
                    {
                        sfxUI[SFX_UI_CONFIRM].CreateInstance().Play();
                        coins -= upgradePrice[i];
                        priceMultiplier[i] += 0.5f;
                        upgradePrice[i] = (int)(upgradePrice[i] * priceMultiplier[i]);
                        damageMultiplier[i] += (int)(bulletDamage[i] * damageMultiplier[i]);
                    }
                }

                for (int i = 0; i < selectBtnRecs.Length; i++)
                {
                    if (selectBtnRecs[i].Contains(mouse.Position) && isGunOwned[i])
                    {
                        sfxUI[SFX_UI_EQUIP].CreateInstance().Play();
                        gunSelected = i;
                        selectedBtnRec = selectBtnRecs[i];
                        gunSelectedRec = new Rectangle(40, 100, gunRecs[gunSelected].Width, gunRecs[gunSelected].Height);
                    }
                }

                for (int i = 0; i < sellBtnRecs.Length; i++)
                {
                    if (sellBtnRecs[i].Contains(mouse.Position) && numItems[i] > 0)
                    {
                        sfxUI[SFX_UI_CONFIRM].CreateInstance().Play();
                        numItems[i]--;
                        coins += sellPrices[i];
                    }    
                }

                if (otherBtnRecs[BTN_BACK].Contains(mouse.Position))
                {
                    IsMouseVisible = false;
                    sfxUI[SFX_UI_EXIT].CreateInstance().Play();
                    gameState = FOREST;
                }
            }
        }

        //Pre: None
        //Post: None
        //Desc: Draw code for the shop menu
        private void ShopDraw()
        {
            spriteBatch.Begin();

            //Draw tint
            blackRec.Draw(spriteBatch, Color.Black * 0.6f, true);

            //Draw gui background
            spriteBatch.Draw(shopBgImg, shopBgRec, Color.White);

            //Draw back button
            spriteBatch.Draw(otherBtnImgs[BTN_BACK], otherBtnRecs[BTN_BACK], Color.White);

            //Loop through each buy button
            for (int i = 0; i < buyBtnRecs.Length; i++)
            {
                //Draw buy button for guns not owned
                if (!isGunOwned[i])
                {
                    spriteBatch.DrawString(fonts[FONT_SHOP], "Cost: " + buyPrice, new Vector2(buyBtnRecs[i].X + 2, buyBtnRecs[i].Top - 28), Color.Black);
                    spriteBatch.DrawString(fonts[FONT_SHOP], "Cost: " + buyPrice, new Vector2(buyBtnRecs[i].X, buyBtnRecs[i].Top - 30), Color.White);
                    spriteBatch.Draw(shopBtnImgs[BTN_BUY], buyBtnRecs[i], Color.White);
                }

                if (buyBtnRecs[i].Contains(mouse.Position) && !isGunOwned[i])
                {
                    spriteBatch.Draw(shopBtnSelectImgs[BTN_BUY], buyBtnRecs[i], Color.White);
                }
            }

            for (int i = 0; i < buyBtnRecs.Length; i++)
            {
                if (isGunOwned[i])
                {
                    spriteBatch.DrawString(fonts[FONT_SHOP], "Cost: " + upgradePrice[i], new Vector2(buyBtnRecs[i].X + 2, buyBtnRecs[i].Top - 28), Color.Black);
                    spriteBatch.DrawString(fonts[FONT_SHOP], "Cost: " + upgradePrice[i], new Vector2(buyBtnRecs[i].X, buyBtnRecs[i].Top - 30), Color.White);
                    spriteBatch.Draw(shopBtnImgs[BTN_UPGRADE], upgradeBtnRecs[i], Color.White);
                }

                if (upgradeBtnRecs[i].Contains(mouse.Position) && isGunOwned[i])
                {
                    spriteBatch.Draw(shopBtnSelectImgs[BTN_UPGRADE], upgradeBtnRecs[i], Color.White);
                }
            }

            for (int i = 0; i < buyBtnRecs.Length; i++)
            {
                if (isGunOwned[i])
                {
                    spriteBatch.Draw(shopBtnImgs[BTN_SELECT], selectBtnRecs[i], Color.White);
                }

                if (selectBtnRecs[i].Contains(mouse.Position) && isGunOwned[i])
                {
                    spriteBatch.Draw(shopBtnSelectImgs[BTN_SELECT], selectBtnRecs[i], Color.White);
                }
            }

            for (int i = 0; i < sellBtnRecs.Length; i++)
            {
                spriteBatch.DrawString(fonts[FONT_SHOP], "Quantity: " + numItems[i], new Vector2(sellBtnRecs[i].X + 2, sellBtnRecs[i].Top - 28), Color.Black);
                spriteBatch.DrawString(fonts[FONT_SHOP], "Quantity: " + numItems[i], new Vector2(sellBtnRecs[i].X, sellBtnRecs[i].Top - 30), Color.White);
                spriteBatch.Draw(shopBtnImgs[BTN_SELL], sellBtnRecs[i], Color.White);

                if (sellBtnRecs[i].Contains(mouse.Position))
                {
                    spriteBatch.Draw(shopBtnSelectImgs[BTN_SELL], sellBtnRecs[i], Color.White);
                }
            }

            if (otherBtnRecs[BTN_BACK].Contains(mouse.Position))
            {
                spriteBatch.Draw(otherBtnSelectImgs[BTN_BACK], otherBtnRecs[BTN_BACK], Color.White);
            }

            for (int i = 0; i < gunImgs.Length; i++)
            {
                spriteBatch.Draw(gunImgs[i], gunRecs[i], Color.White);
            }

            for (int i = 0; i < itemRecs.Length; i++)
            {
                spriteBatch.Draw(itemImgs[i], itemRecs[i], Color.White);
            }

            spriteBatch.Draw(shopBtnImgs[BTN_SELECTED], selectedBtnRec, Color.White);

            spriteBatch.End();
        }

        //Pre: GameTime
        //Post: None
        //Desc: Gameplay update code for the main gameplay
        private void GameplayUpdate(GameTime gameTime)
        {
            playerAnims[IDLE].Update(gameTime);
            playerAnims[RUN].Update(gameTime);
            playerAnims[JUMP].Update(gameTime);
            playerAnims[DEATH].Update(gameTime);
            bossAnims[BOSS_IDLE].Update(gameTime);
            bossAnims[BOSS_THROW].Update(gameTime);
            explosionAnim.Update(gameTime);
            throwTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);
            recovery.Update(gameTime.ElapsedGameTime.TotalMilliseconds);
            for (int i = 0; i < fireRates.Length; i++)
            {
                fireRates[i].Update(gameTime.ElapsedGameTime.TotalMilliseconds);
            }

            for (int i = 0; i < signMonsterAnims.Length; i++)
            {
                if (signMonsterPos[i] != inactive)
                {
                    signMonsterAnims[i].Update(gameTime);
                }

                if (monsterDeathPos[i] != inactive)
                {
                    monsterDeathAnims[i].Update(gameTime);
                }
            }

            UpdatePlayerRecs();

            for (int i = 0; i < bgForestRecs.Length; i++)
            {
                if (bgForestRecs[i].Right <= 0)
                {
                    bgForestRecs[i].X = bgForestRecs2[i].Right;
                }
                else if (bgForestRecs[i].X >= screenWidth)
                {
                    bgForestRecs[i].X = bgForestRecs2[i].X - screenWidth;
                }
            }

            for (int i = 0; i < bgForestRecs2.Length; i++)
            {
                if (bgForestRecs2[i].Right <= 0)
                {
                    bgForestRecs2[i].X = bgForestRecs[i].Right;
                }
                else if (bgForestRecs2[i].X >= screenWidth)
                {
                    bgForestRecs2[i].X = bgForestRecs[i].X - screenWidth;
                }
            }

            CheckForInput(worldBounds2);
            UpdatePlayerRecs();

            //Check throw timer is done
            if (bossDay && throwTimer.IsFinished())
            {
                spawnIdx = FindInactiveObject(iceCreamRec);

                if (spawnIdx != -1)
                {
                    bossState = BOSS_THROW;
                    bossAnims[BOSS_THROW].isAnimating = true;
                    throwTimer.ResetTimer(true);

                    iceCreamPos[spawnIdx] = new Vector2(bossPos.X + 100, bossPos.Y + 150);
                    iceCreamRec[spawnIdx].X = (int)iceCreamPos[spawnIdx].X;
                    iceCreamRec[spawnIdx].Y = (int)iceCreamPos[spawnIdx].Y;
                    iceCreamCircles[spawnIdx].TranslateTo(iceCreamRec[spawnIdx].X, iceCreamRec[spawnIdx].Y);

                    //Calculate ice cream speed
                    deltaX = iceCreamRec[spawnIdx].Center.X - playerRec.Center.X;
                    deltaY = iceCreamRec[spawnIdx].Center.Y - playerRec.Center.Y;
                    throwAngle = (float)Math.Atan2(deltaY, deltaX);

                    iceCreamSpdXY[spawnIdx].X = (float)(iceCreamSpeed * Math.Cos(throwAngle));
                    iceCreamSpdXY[spawnIdx].Y = (float)(iceCreamSpeed * Math.Sin(throwAngle));
                }
            }

            if (!bossAnims[BOSS_THROW].isAnimating)
            {
                bossState = IDLE;
            }

            //Check when player collides with floor while jumping
            if (playerRec.Intersects(forestGroundRec))
            {
                isPlayerJumping = false;
                playerPos.Y = forestGroundRec.Top - playerRec.Height;
                jumpCount = 0;
                playerSpeedY = 0;
                UpdatePlayerRecs();
            }

            //Check if player shoots a bullet
            if (kb.IsKeyDown(Keys.Q) && fireRates[gunSelected].IsFinished())
            {
                spawnIdx = FindInactiveObject(bulletRecs);

                if (spawnIdx != -1)
                {
                    if (playerFlip == SpriteEffects.FlipHorizontally)
                    {
                        bulletPos[spawnIdx].X = playerRec.Left - bulletRecs[spawnIdx].Width;
                        bulletDirs[spawnIdx] = -1;
                    }
                    else
                    {
                        bulletPos[spawnIdx].X = playerRec.Right;
                        bulletDirs[spawnIdx] = 1;
                    }
                    bulletPos[spawnIdx].Y = playerRec.Y + playerRec.Height * 0.5f;
                    bulletRecs[spawnIdx].X = (int)bulletPos[spawnIdx].X;
                    bulletRecs[spawnIdx].Y = (int)bulletPos[spawnIdx].Y;

                    switch (gunSelected)
                    {
                        case PISTOL:
                            shots[PISTOL] = gunShots[PISTOL].CreateInstance();
                            shots[PISTOL].Volume = 0.3f;
                            shots[PISTOL].Play();
                            break;
                        case SMG:
                            shots[SMG] = gunShots[SMG].CreateInstance();
                            shots[SMG].Volume = 0.3f;
                            shots[SMG].Play();
                            break;
                        case RIFLE:
                            shots[RIFLE] = gunShots[RIFLE].CreateInstance();
                            shots[RIFLE].Volume = 0.3f;
                            shots[RIFLE].Play();
                            break;
                        case SHOTGUN:
                            shots[SHOTGUN] = gunShots[SHOTGUN].CreateInstance();
                            shots[SHOTGUN].Volume = 0.3f;
                            shots[SHOTGUN].Play();
                            break;
                    }
                }

                fireRates[gunSelected].ResetTimer(true);
            }

            //Move active bullets
            for (int i = 0; i < bulletRecs.Length; i++)
            {
                if (bulletPos[i] != inactive)
                {
                    bulletPos[i].X += bulletSpeed * bulletDirs[i];
                    bulletRecs[i].X = (int)(bulletPos[i].X);
                }
            }

            //Move active ice cream 
            for (int i = 0; i < iceCreamRec.Length; i++)
            {
                if (iceCreamPos[i] != inactive)
                {
                    iceCreamPos[i].X -= iceCreamSpdXY[i].X;
                    iceCreamPos[i].Y -= iceCreamSpdXY[i].Y;
                    iceCreamRec[i].X = (int)iceCreamPos[i].X;
                    iceCreamRec[i].Y = (int)iceCreamPos[i].Y;
                    iceCreamCircles[i].TranslateTo(iceCreamRec[i].X, iceCreamRec[i].Y);
                }
            }

            //Rotate ice cream when active
            iceCreamRotateDeg -= 4;
            if (iceCreamRotateDeg < 1)
            {
                iceCreamRotateDeg = 360;
            }
            iceCreamRotateRad = (float)(iceCreamRotateDeg * (Math.PI / 180f));

            for (int i = 0; i < numEnemies; i++)
            {
                if (signMonsterPos[i] != inactive)
                {
                    if (playerRec.Center.X > signMonsterAnims[i].destRec.Center.X)
                    {
                        signMonsterPos[i].X = MoveHorizontal(enemySpeed, signMonsterAnims[i].destRec, signMonsterPos[i], worldBounds2, true);
                        signMonsterAnims[i].destRec.X = (int)signMonsterPos[i].X;
                        signMonsterFlip[i] = SpriteEffects.None;
                    }
                    else
                    {
                        signMonsterPos[i].X = MoveHorizontal(-enemySpeed, signMonsterAnims[i].destRec, signMonsterPos[i], worldBounds2, true);
                        signMonsterAnims[i].destRec.X = (int)signMonsterPos[i].X;
                        signMonsterFlip[i] = SpriteEffects.FlipHorizontally;
                    }
                }
            }

            //Collision Detection
            for (int i = 0; i < bulletRecs.Length; i++)
            {
                //Check if the bullets leave the screen
                if (bulletRecs[i].X > worldBounds2.Right || bulletRecs[i].Right < 0)
                {
                    bulletPos[i] = inactive;
                    bulletRecs[i].X = (int)inactive.X;
                    bulletRecs[i].Y = (int)inactive.Y;
                }

                if (bossDay)
                {
                    if (bossAnims[BOSS_IDLE].destRec.Intersects(bulletRecs[i]))
                    {
                        bulletPos[i] = inactive;
                        bulletRecs[i].X = (int)bulletPos[i].X;
                        bulletRecs[i].Y = (int)bulletPos[i].Y;
                        switch (gunSelected)
                        {
                            case PISTOL:
                                bossHealth -= bulletDamage[PISTOL];
                                break;
                            case SMG:
                                bossHealth -= bulletDamage[SMG];
                                break;
                            case RIFLE:
                                bossHealth -= bulletDamage[RIFLE];
                                break;
                            case SHOTGUN:
                                bossHealth -= bulletDamage[SHOTGUN];
                                break;
                        }

                        bossHealthBarRec.Width = (int)(bossHealthMeterRec.Width * (bossHealth / 1000f));
                    }
                }
                else
                {
                    for (int j = 0; j < numEnemies; j++)
                    {
                        if (bulletPos[i] != inactive && signMonsterPos[j] != inactive)
                        {
                            if (bulletRecs[i].Intersects(signMonsterAnims[j].destRec))
                            {
                                bulletPos[i] = inactive;
                                bulletRecs[i].X = (int)bulletPos[i].X;
                                bulletRecs[i].Y = (int)bulletPos[i].Y;
                                switch (gunSelected)
                                {
                                    case PISTOL:
                                        enemyHealth[j] -= bulletDamage[PISTOL];
                                        break;
                                    case SMG:
                                        enemyHealth[j] -= bulletDamage[SMG];
                                        break;
                                    case RIFLE:
                                        enemyHealth[j] -= bulletDamage[RIFLE];
                                        break;
                                    case SHOTGUN:
                                        enemyHealth[j] -= bulletDamage[SHOTGUN];
                                        break;
                                }
                            }
                        }
                    }
                }
            }

            //Check if ice cream goes off screen
            for (int i = 0; i < iceCreamRec.Length; i++)
            {
                if (iceCreamRec[i].X > worldBounds2.Width || iceCreamRec[i].Right < 0 || iceCreamRec[i].Bottom < worldBounds2.Top || iceCreamRec[i].Top > worldBounds2.Height)
                {
                    iceCreamPos[i] = inactive;
                    iceCreamRec[i].X = (int)iceCreamPos[i].X;
                    iceCreamRec[i].Y = (int)iceCreamPos[i].Y;
                    iceCreamCircles[i].TranslateTo((int)inactive.X, (int)inactive.Y);
                }
            }

            //Check for collision with platforms
            for (int i = 0; i < platformRecs.Length; i++)
            {
                if (platformRecs[i].Intersects(playerRec))
                {
                    if (platformRecs[i].Intersects(playerFeetRec) && playerFeetRec.Top < platformRecs[i].Top)
                    {
                        playerPos.Y = platformRecs[i].Top - playerRec.Height;
                        playerSpeedY = 0;
                        UpdatePlayerRecs();
                        isPlayerJumping = false;
                        jumpCount = 0;
                    }
                }
            }

            //Check if player has picked up any items
            for (int i = 0; i < MAX_ENEMIES; i++)
            {
                //Check if player has picked up wood
                if (playerRec.Intersects(woodRecs[i]))
                {
                    //Play item pickup sound efffecct
                    itemGet.CreateInstance().Play();

                    //Increase quantity of wood
                    numItems[WOOD]++;

                    //Set dropped item to inactive position
                    woodRecs[i].X = (int)inactive.X;
                    woodRecs[i].Y = (int)inactive.Y;
                }

                //Check if player has picked up rope
                if (playerRec.Intersects(ropeRecs[i]))
                {
                    //Play item pickup sound efffecct
                    itemGet.CreateInstance().Play();

                    //Increase quantity of rope
                    numItems[ROPE]++;

                    //Set dropped item to inactive position
                    ropeRecs[i].X = (int)inactive.X;
                    ropeRecs[i].Y = (int)inactive.Y;
                }

                //Check if player has picked up gems
                if (playerRec.Intersects(gemRecs[i]))
                {
                    //Play item pickup sound efffecct
                    itemGet.CreateInstance().Play();

                    //Increase quantity of wood
                    numItems[GEM]++;

                    //Set dropped item to inactive position
                    gemRecs[i].X = (int)inactive.X;
                    gemRecs[i].Y = (int)inactive.Y;
                }
            }

            //Loop through each enemy
            for (int i = 0; i < numEnemies; i++)
            {
                //Check if the monster has died
                if (signMonsterPos[i] != inactive && enemyHealth[i] <= 0)
                {
                    //Play enemy death sound effect
                    monsterDeathSFX.CreateInstance().Play();

                    //Randomly drop an item
                    DropItem(i);

                    //Set death animation to location of the monster killed
                    monsterDeathPos[i].X = signMonsterPos[i].X - 50;
                    monsterDeathPos[i].Y = signMonsterPos[i].Y - 50;
                    monsterDeathAnims[i].destRec.X = (int)monsterDeathPos[i].X;
                    monsterDeathAnims[i].destRec.Y = (int)monsterDeathPos[i].Y;
                    monsterDeathAnims[i].isAnimating = true;

                    //Set the animation of the monster killed to inactive
                    signMonsterPos[i] = inactive;
                    signMonsterAnims[i].destRec.X = (int)signMonsterPos[i].X;
                    signMonsterAnims[i].destRec.Y = (int)signMonsterPos[i].Y;
                    coinsEarnedToday += rng.Next(5, 11);

                    //Once the death animation has completed set it to inactive
                    if (monsterDeathAnims[i].isAnimating == false)
                    {
                        monsterDeathPos[i] = signMonsterPos[i];
                        monsterDeathAnims[i].destRec.X = (int)monsterDeathPos[i].X;
                        monsterDeathAnims[i].destRec.Y = (int)monsterDeathPos[i].Y;
                    }
                }

                //Check if the player has been attacked
                if (playerRec.Intersects(signMonsterAnims[i].destRec) && recovery.IsFinished())
                {
                    sfxVoice[SFX_DAMAGE].CreateInstance().Play();
                    recovery.ResetTimer(true);
                    playerHealth -= 10;
                    healthBarRec.Width = (int)(168 * (playerHealth / 100f));
                }
            }

            //Check if player has collided with ice cream
            for (int i = 0; i < iceCreamRec.Length; i++)
            {
                if (playerRec.Intersects(iceCreamCircles[i].GetBoundingBox()) && recovery.IsFinished())
                {
                    //Damage player
                    sfxVoice[SFX_DAMAGE].CreateInstance().Play();
                    recovery.ResetTimer(true);
                    playerHealth -= 10;
                    healthBarRec.Width = (int)(168 * (playerHealth / 100f));

                    //Deactivate ice cream
                    iceCreamPos[i] = inactive;
                    iceCreamRec[i].X = (int)iceCreamPos[i].X;
                    iceCreamRec[i].Y = (int)iceCreamPos[i].Y;
                    iceCreamCircles[i].TranslateTo((int)inactive.X, (int)inactive.Y);
                }
            }
            
            //Check if player collides with boss
            if (bossDay)
            {
                if (playerRec.Intersects(bossAnims[BOSS_IDLE].destRec) && recovery.IsFinished())
                {
                    //Damage player
                    sfxVoice[SFX_DAMAGE].CreateInstance().Play();
                    recovery.ResetTimer(true);
                    playerHealth -= 10;
                    healthBarRec.Width = (int)(168 * (playerHealth / 100f));
                }
            }

            //Check for day lost 
            if (playerHealth <= 0)
            {
                sfxVoice[SFX_DEATH].CreateInstance().Play();
                playerState = DEATH;
                playerAnims[DEATH].isAnimating = true;
                fadeTimer.Activate();
                MediaPlayer.Stop();
                MediaPlayer.Play(bgm[BGM_GAMEOVER]);
                OpenSave(selectedSaveFile);
                playerPos = new Vector2(500, bgHomeRec.Bottom - playerRec.Height);
                gameState = DEAD;
            }

            //Check day gained
            if (bossDay)
            {
                if (bossHealth <= 0)
                {
                    explosionPos = new Vector2(bossAnims[BOSS_IDLE].destRec.X - 400, bossAnims[BOSS_IDLE].destRec.Y - 400);
                    explosionAnim.destRec.X = (int)explosionPos.X;
                    explosionAnim.destRec.Y = (int)explosionPos.Y;
                    explosionAnim.isAnimating = true;
   
                    sfxVoice[SFX_VICTORY].CreateInstance().Play();
                    fadeTimer.Activate();
                    MediaPlayer.Stop();
                    playerPos = new Vector2(2200, forestGroundRec.Top - playerRec.Height);
                    coinsEarnedToday += rng.Next(250, 500);
                    gameState = DAYWON;
                }
            }
            else
            {
                numActiveObjects = CountActivePositions(signMonsterPos);

                if (numActiveObjects == 0)
                {
                    numActiveObjects = CountActiveAnimations(monsterDeathAnims);

                    if (numActiveObjects == 0)
                    {
                        sfxVoice[SFX_VICTORY].CreateInstance().Play();
                        CollectDrops();
                        fadeTimer.Activate();
                        MediaPlayer.Stop();
                        playerPos = new Vector2(2200, forestGroundRec.Top - playerRec.Height);
                        coinsEarnedToday += rng.Next(25, 76);
                        gameState = DAYWON;
                    }
                }
            }

            cam.LookAt(playerRec);
        }

        //Pre: None
        //Post: None
        //Desc: Gameplay draw code for the main gameplay
        private void GameplayDraw()
        {
            spriteBatch.Begin();

            //Draw forest background
            for (int i = 0; i < bgForestRecs.Length; i++)
            {
                spriteBatch.Draw(bgForestImgs[i], bgForestRecs[i], Color.White);
                spriteBatch.Draw(bgForestImgs[i], bgForestRecs2[i], Color.White);
            }

            spriteBatch.End();

            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, null, null, null, null, cam.GetTransformation());

            //Draw forest ground
            spriteBatch.Draw(forestGroundImg, forestGroundRec, Color.White);

            //Draw platforms
            for (int i = 0; i < platformRecs.Length; i++)
            {
                spriteBatch.Draw(platformImg, platformRecs[i], Color.White);
            }

            //Draw boss
            if (bossPos != inactive)
            {
                bossAnims[bossState].Draw(spriteBatch, Color.White, SpriteEffects.FlipHorizontally);
            }

            //Draw player sprites for current player state
            playerAnims[playerState].Draw(spriteBatch, Color.White, playerFlip);

            //Draw bullets
            for (int i = 0; i < bulletRecs.Length; i++)
            {
                if (bulletPos[i] != inactive)
                {
                    spriteBatch.Draw(bulletImg, bulletRecs[i], Color.White);
                }
            }

            //Draw sign monsters
            for (int i = 0; i < signMonsterAnims.Length; i++)
            {
                if (signMonsterPos[i] != inactive)
                {
                    signMonsterAnims[i].Draw(spriteBatch, Color.White, signMonsterFlip[i]);
                }

                //
                if (monsterDeathPos[i] != inactive)
                {
                    monsterDeathAnims[i].Draw(spriteBatch, Color.White, signMonsterFlip[i]);
                }
            }

            //Draw dropped items
            for (int i = 0; i < MAX_ENEMIES; i++)
            {
                if (woodRecs[i].X != inactive.X && woodRecs[i].Y != inactive.Y)
                {
                    spriteBatch.Draw(itemImgs[WOOD], woodRecs[i], Color.White);
                }
                if (ropeRecs[i].X != inactive.X && ropeRecs[i].Y != inactive.Y)
                {
                    spriteBatch.Draw(itemImgs[ROPE], ropeRecs[i], Color.White);
                }
                if (gemRecs[i].X != inactive.X && gemRecs[i].Y != inactive.Y)
                {
                    spriteBatch.Draw(itemImgs[GEM], gemRecs[i], Color.White);
                }
            }

            //Draw ice cream
            for (int i = 0; i < iceCreamRec.Length; i++)
            {
                if (iceCreamPos[i] != inactive)
                {
                    spriteBatch.Draw(iceCreamImg, iceCreamRec[i], null, Color.White, iceCreamRotateRad, iceCreamOrigin, SpriteEffects.None, 0);
                }
            }

            //Draw explosion
            explosionAnim.Draw(spriteBatch, Color.White, SpriteEffects.None);
            spriteBatch.End();

            spriteBatch.Begin();
            DrawHud();
            if (bossDay)
            {
                spriteBatch.Draw(bossHealthBarImg, bossHealthBarRec, Color.White);
                spriteBatch.Draw(bossHealthMeterImg, bossHealthMeterRec, Color.White);
            }
            spriteBatch.End();
        }

        //Pre: None
        //Post: None
        //Desc: Update code for pause state
        private void PauseUpdate()
        {
            UpdateMenuBg();

            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                if (otherBtnRecs[BTN_RESUME].Contains(mouse.Position))
                {
                    sfxUI[SFX_UI_RESUME].CreateInstance().Play();
                    IsMouseVisible = false;
                    gameState = prevGameState;
                }
                else if (otherBtnRecs[BTN_MENU].Contains(mouse.Position))
                {
                    MediaPlayer.Stop();
                    MediaPlayer.Play(bgm[BGM_MENU]);
                    sfxUI[SFX_UI_EXIT].CreateInstance().Play();

                    ResetGame();

                    gameState = MENU;
                }
            }
        }

        //Pre: None
        //Post: None
        //Desc: Draw code for the pause state
        private void PauseDraw()
        {
            spriteBatch.Begin();

            DrawMenuBG();

            spriteBatch.Draw(pauseTitleImg, pauseTitleRec, Color.White);

            spriteBatch.Draw(otherBtnImgs[BTN_MENU], otherBtnRecs[BTN_MENU], Color.White);
            spriteBatch.Draw(otherBtnImgs[BTN_RESUME], otherBtnRecs[BTN_RESUME], Color.White);

            if (otherBtnRecs[BTN_RESUME].Contains(mouse.Position))
            {
                spriteBatch.Draw(otherBtnSelectImgs[BTN_RESUME], otherBtnRecs[BTN_RESUME], Color.White);
            }
            else if (otherBtnRecs[BTN_MENU].Contains(mouse.Position))
            {
                spriteBatch.Draw(otherBtnSelectImgs[BTN_MENU], otherBtnRecs[BTN_MENU], Color.White);
            }

            spriteBatch.End();
        }

        //Pre: GameTime gameTime
        //Post: None
        //Desc: 
        private void FadeUpdate(GameTime gameTime)
        {
            fadeTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);
            playerAnims[IDLE].Update(gameTime);
            playerState = IDLE; 

            if (!fadeTimer.IsFinished())
            {
                transparency += 0.01f;
            }
            else
            {
                playerRec.X = (int)playerPos.X;
                playerRec.Y = (int)playerPos.Y;
                for (int i = 0; i < playerAnims.Length; i++)
                {
                    playerAnims[i].destRec.X = playerRec.X;
                    playerAnims[i].destRec.Y = playerRec.Y;
                }
                cam.LookAt(playerRec);
                transparency -= 0.01f;
            }

            if (fadeTimer.IsFinished() && transparency < 0)
            {
                if (bossDay)
                {
                    MediaPlayer.Play(bgm[BGM_BOSS]);
                }
                else
                {
                    MediaPlayer.Play(bgm[BGM_BATTLE]);
                }
                fadeTimer.ResetTimer(false);
                gameState = GAMEPLAY;
            }
        }

        //Pre: None
        //Post: None
        //Desc: 
        private void FadeDraw()
        {
            spriteBatch.Begin();
            blackRec.Draw(spriteBatch, Color.Black * transparency, true);
            AlignTextCenter(fonts[FONT_TITLE], "Day " + day, new Vector2(0, 0), Color.White * transparency, true);
            spriteBatch.End();
        }

        //Pre: GameTime gameTime
        //Post: None
        //Desc: 
        private void DeadUpdate(GameTime gameTime)
        {
            fadeTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);
            playerAnims[DEATH].Update(gameTime);
            playerAnims[IDLE].Update(gameTime);

            if (kb.IsKeyDown(Keys.Enter))
            {
                fadeout = true;
            }

            if (!fadeTimer.IsFinished() && transparency < 1)
            {
                transparency += 0.01f;
            }
            else if (fadeout && fadeTimer.IsFinished())
            {
                playerState = IDLE;
                playerRec.X = (int)playerPos.X;
                playerRec.Y = (int)playerPos.Y;
                for (int i = 0; i < playerAnims.Length; i++)
                {
                    playerAnims[i].destRec.X = playerRec.X;
                    playerAnims[i].destRec.Y = playerRec.Y;
                }
                playerHealth = 100;
                healthBarRec.Width = 168;
                cam.LookAt(playerRec);
                transparency -= 0.01f;
            }

            if (fadeTimer.IsFinished() && transparency < 0)
            {
                MediaPlayer.Stop();
                MediaPlayer.Play(bgm[BGM_FOREST]);
                fadeTimer.ResetTimer(false);
                fadeout = false;
                gameState = HOME;
            }
        }

        //Pre: None
        //Post: None
        //Desc:
        private void DeadDraw()
        {
            spriteBatch.Begin();
            blackRec.Draw(spriteBatch, Color.Black * transparency, true);
            AlignTextCenter(fonts[FONT_TITLE], "You Died", new Vector2(0, 0), Color.White * transparency, true);
            AlignTextCenter(fonts[FONT_HUD], "Press Enter to Return Home", new Vector2(0, 600), Color.White * transparency, false);
            spriteBatch.End();
        }

        //Pre: GameTime gameTime
        //Post: None
        //Desc: 
        private void DayWonUpdate(GameTime gameTime)
        {
            fadeTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);
            playerAnims[IDLE].Update(gameTime);
            explosionAnim.Update(gameTime);
            playerState = IDLE;

            if (kb.IsKeyDown(Keys.Enter))
            {
                fadeout = true;
            }

            if (!fadeTimer.IsFinished() && transparency < 1)
            {
                transparency += 0.01f;
            }
            else if (fadeout && fadeTimer.IsFinished())
            {
                playerRec.X = (int)playerPos.X;
                playerRec.Y = (int)playerPos.Y;
                for (int i = 0; i < playerAnims.Length; i++)
                {
                    playerAnims[i].destRec.X = playerRec.X;
                    playerAnims[i].destRec.Y = playerRec.Y;
                }
                playerFlip = SpriteEffects.FlipHorizontally;
                cam = new Cam2D(GraphicsDevice.Viewport, worldBounds, 0f, 4f, 0f, playerRec);
                cam.LookAt(playerRec);
                transparency -= 0.01f;
            }

            if (fadeTimer.IsFinished() && transparency < 0)
            {
                MediaPlayer.Play(bgm[BGM_FOREST]);
                coins += coinsEarnedToday;
                fadeTimer.ResetTimer(false);
                fadeout = false;
                gameState = FOREST;
            }
        }

        //Pre: None
        //Post: None
        //Desc:
        private void DayWonDraw()
        {
            spriteBatch.Begin();
            blackRec.Draw(spriteBatch, Color.Black * transparency, true);
            AlignTextCenter(fonts[FONT_TITLE], "Day Gained", new Vector2(0, 0), Color.White * transparency, true);
            AlignTextCenter(fonts[FONT_HUD], "Coins Earned Today: " + coinsEarnedToday, new Vector2(0, 575), Color.White * transparency, false);
            AlignTextCenter(fonts[FONT_HUD], "Press Enter to Return Home", new Vector2(0, 650), Color.White * transparency, false);
            spriteBatch.End();
        }

        //Pre: a direction to move the background
        //Post: None
        //Desc: move the background images when the player moves left or right
        private void MoveBG(int direction)
        {
            if (direction == RIGHT)
            {
                for (int i = 0; i < bgForestRecs.Length; i++)
                {
                    bgForestRecs[i].X -= 1 + i;
                    bgForestRecs2[i].X -= 1 + i;
                }
            }
            else
            {
                for (int i = 0; i < bgForestRecs.Length; i++)
                {
                    bgForestRecs[i].X += 1 + i;
                    bgForestRecs2[i].X += 1 + i;
                }
            }
        }

        //Pre: a speed to move by, a rectanlge to move, 
        //Post: a new .X position
        //Desc: move the player horizontally and avoid going out of bounds if specified
        private float MoveHorizontal(float amount, Rectangle playerRec, Vector2 playerPos, Rectangle boundaries, bool restrictMovement)
        {
            //Move the player vertically depending on movement restrictions
            if (restrictMovement == true)
            {
                //Clamp the player between the left (worldBounds.X) and 
                //right (worldBounds.Right - player1Rec.Width) edges of the world
                return MathHelper.Clamp(playerRec.X + amount, boundaries.X, boundaries.Right - playerRec.Width);
            }
            else
            {
                //No restriction required
                return playerPos.X + amount;
            }
        }

        //Pre: An array of Rectangles
        //Post: Index number
        //Desc: Find the first inactive object in an array
        private int FindInactiveObject(Rectangle[] objects)
        {
            for (int i = 0; i < objects.Length; i++)
            {
                if (objects[i].X == inactive.X && objects[i].Y == inactive.Y)
                {
                    return i;
                }
            }

            return -1;
        }

        //Pre: An array of rectangles
        //Post: the number of active objects
        //Desc: count the number of active objects in an array of vector2s
        private int CountActiveObjects(Rectangle[] objects)
        {
            int count = 0;

            for (int i = 0; i < objects.Length; i++)
            {
                if (objects[i].X != inactive.X && objects[i].Y != inactive.Y)
                {
                    count++;
                }
            }

            return count;
        }

        //Pre: An array of vector2s
        //Post: the number of active objects
        //Desc: count the number of active objects in an array of vector2s
        private int CountActivePositions(Vector2[] objects)
        {
            int count = 0;

            for (int i = 0; i < objects.Length; i++)
            {
                if (objects[i].X != inactive.X && objects[i].Y != inactive.Y)
                {
                    count++;
                }
            }

            return count;
        }

        //Pre: An array of animations
        //Post: number of animations animating
        //Desc:count the number of animations in the array currently animating
        private int CountActiveAnimations(Animation[] objects)
        {
            int count = 0;
            
            for (int i = 0; i < objects.Length; i++)
            {
                if(objects[i].isAnimating == true)
                {
                    count++;
                }
            }

            return count;
        }

        //Pre: None
        //Post: None
        //Desc: Reset everything to prepare for the next day
        private void ResetDay()
        {
            day++;
            coinsEarnedToday = 0;

            //Increase number of enemies every 3 days
            if (day % 3 == 0)
            {
                numEnemies += 1;
            }

            //Increase enemy health every 2 days
            if (day % 2 == 0)
            {
                healthMultiplier += 0.05f;
            }

            //Set bullets inactive
            for (int i = 0; i < bulletRecs.Length; i++)
            {
                bulletPos[i] = inactive;
                bulletRecs[i].X = (int)bulletPos[i].X;
                bulletRecs[i].Y = (int)bulletPos[i].Y;
            }

            //Set dropped items inactive
            for (int i = 0; i < MAX_ENEMIES; i++)
            {
                woodRecs[i].X = (int)inactive.X;
                woodRecs[i].Y = (int)inactive.Y;
                ropeRecs[i].X = (int)inactive.X;
                ropeRecs[i].Y = (int)inactive.Y;
                gemRecs[i].X = (int)inactive.X;
                gemRecs[i].Y = (int)inactive.Y;
            }

            //Set monsters inactive
            for (int i = 0; i < signMonsterAnims.Length; i++)
            {
                signMonsterPos[i]= inactive;
                signMonsterAnims[i].destRec.Y = (int)signMonsterPos[i].Y;
                signMonsterAnims[i].destRec.X = (int)signMonsterPos[i].X;
                signMonsterAnims[i].isAnimating = false;
            }

            //Set boss inactive
            bossPos = inactive;
            bossAnims[BOSS_IDLE].destRec.X = (int)bossPos.X;
            bossAnims[BOSS_IDLE].destRec.Y = (int)bossPos.Y;

            if (day % 10 == 0)
            {
                bossPos = new Vector2(worldBounds2.Width - bossAnims[BOSS_IDLE].destRec.Width, forestGroundRec.Top - bossAnims[BOSS_IDLE].destRec.Height);
                bossAnims[BOSS_IDLE].destRec.X = (int)bossPos.X;
                bossAnims[BOSS_IDLE].destRec.Y = (int)bossPos.Y;
                bossAnims[BOSS_THROW].destRec.X = (int)bossPos.X;
                bossAnims[BOSS_THROW].destRec.Y = (int)bossPos.Y;

                bossHealth = 1000;
                bossHealthBarRec = new Rectangle(bossHealthMeterRec.X, bossHealthMeterRec.Y, bossHealthBarImg.Width, bossHealthBarImg.Height);

                bossDay = true;
            }
            else
            {
                for (int i = 0; i < numEnemies; i++)
                {
                    enemyHealth[i] = (int)(100 * healthMultiplier);
                    signMonsterPos[i].Y = forestGroundRec.Top - signMonsterAnims[i].destRec.Height;
                    signMonsterAnims[i].destRec.Y = (int)signMonsterPos[i].Y;
                    signMonsterPos[i].X = rng.Next(1500, screenWidth * 2 - signMonsterAnims[i].destRec.Width);
                    signMonsterAnims[i].destRec.X = (int)signMonsterPos[i].X;
                    signMonsterAnims[i].isAnimating = true;
                }

                bossDay = false;
            }
        }

        //Pre: index of the monster that has just died
        //Post: None
        //Desc: Randomly drop an item
        private void DropItem(int i)
        {
            ranNum = rng.Next(1, 101);

            if (ranNum <= 10)
            {
                spawnIdx = FindInactiveObject(gemRecs);

                if (spawnIdx != -1)
                {
                    gemRecs[spawnIdx].X = signMonsterAnims[i].destRec.X + 20;
                    gemRecs[spawnIdx].Y = forestGroundRec.Top - gemRecs[spawnIdx].Height;
                }
            }
            else if (ranNum <= 30)
            {
                spawnIdx = FindInactiveObject(ropeRecs);

                if (spawnIdx != -1)
                {
                    ropeRecs[spawnIdx].X = signMonsterAnims[i].destRec.X + 20;
                    ropeRecs[spawnIdx].Y = forestGroundRec.Top - ropeRecs[spawnIdx].Height;
                }
            }
            else if (ranNum <= 60)
            {
                spawnIdx = FindInactiveObject(woodRecs);

                if (spawnIdx != -1)
                {
                    woodRecs[spawnIdx].X = signMonsterAnims[i].destRec.X + 20;
                    woodRecs[spawnIdx].Y = forestGroundRec.Top - woodRecs[spawnIdx].Height;
                }
            }
        }

        //Pre: None
        //Post: None
        //Desc: Collect dropped items that havent been picked up
        private void CollectDrops()
        {
            numItems[WOOD] += CountActiveObjects(woodRecs);
            numItems[ROPE] += CountActiveObjects(ropeRecs);
            numItems[GEM] += CountActiveObjects(gemRecs);
        }

        //Pre: Nonne
        //Post: None
        //Desc: Draw the HUD
        private void DrawHud()
        {
            spriteBatch.Draw(healthBarImg, healthBarRec, Color.White);
            spriteBatch.Draw(healthMeterImg, healthMeterRec, Color.White);
            spriteBatch.Draw(gunImgs[gunSelected], gunSelectedRec, Color.White * 0.6f);

            AlignTextLeft(fonts[FONT_HUD], "Day " + day, new Vector2(0, 23), Color.Black);
            AlignTextLeft(fonts[FONT_HUD], "Day " + day, new Vector2(0, 20), Color.White);
            AlignTextLeft(fonts[FONT_HUD], "Coins: " + coins, new Vector2(0, 63), Color.Black);
            AlignTextLeft(fonts[FONT_HUD], "Coins: " + coins, new Vector2(0, 60), Color.White);
        }

        //Pre: None
        //Post: None
        //Desc: Update menu backgrounds
        private void UpdateMenuBg()
        {
            for (int i = 0; i < bgMenuRecs.Length; i++)
            {
                bgMenuRecs[i].X -= i;
                bgMenuRecs2[i].X -= i;
            }

            for (int i = 0; i < bgMenuRecs.Length; i++)
            {
                if (bgMenuRecs[i].Right <= 0)
                {
                    bgMenuRecs[i].X = screenWidth;
                }
            }

            for (int i = 0; i < bgMenuRecs2.Length; i++)
            {
                if (bgMenuRecs2[i].Right <= 0)
                {
                    bgMenuRecs2[i].X = screenWidth;
                }
            }
        }

        //Pre: None
        //Post: None
        //Desc: Draw menu backgrounds
        private void DrawMenuBG()
        {
            for (int i = 0; i < bgMenuImgs.Length; i++)
            {
                spriteBatch.Draw(bgMenuImgs[i], bgMenuRecs[i], Color.White);
                spriteBatch.Draw(bgMenuImgs[i], bgMenuRecs2[i], Color.White);
            }
        }

        //Pre: a font for the text, the text as a string, a Vector2 position for the text, a color for the text
        //Post: None
        //Desc: Align text to be on the left of the screen
        private void AlignTextLeft(SpriteFont font, String text, Vector2 textPos, Color color)
        {
            int stringLength = (int)font.MeasureString(text).X;

            spriteBatch.DrawString(font, text, new Vector2(1480 - stringLength, textPos.Y), color);
        }

        //Pre: a font for the text, the text as a string, a Vector2 position for the text, a color for the text
        //Post: None
        //Desc: Align text to be in the center of a screen
        private void AlignTextCenter(SpriteFont font, String text, Vector2 textPos, Color color, bool alignY)
        {
            int halfStringLength = (int)(font.MeasureString(text).X * 0.5f);
            int halfStringHeight = (int)(font.MeasureString(text).Y * 0.5f);

            if (alignY)
            {
                spriteBatch.DrawString(font, text, new Vector2(screenWidth * 0.5f - halfStringLength, screenHeight * 0.5f - halfStringHeight), color);
            }
            else
            {
                spriteBatch.DrawString(font, text, new Vector2(screenWidth * 0.5f - halfStringLength, textPos.Y), color);
            }
        }

        //Pre: the boudaries of the current game state
        //Post: none
        //Desc: Check for user input
        private void CheckForInput(Rectangle bounds)
        {
            //Check if user pauses the game
            if (kb.IsKeyDown(Keys.Escape) && !prevKb.IsKeyDown(Keys.Escape))
            {
                IsMouseVisible = true;
                sfxUI[SFX_UI_PAUSE].CreateInstance().Play();
                prevGameState = gameState;
                gameState = PAUSE;
            }

            //Check if the player moves
            if (kb.IsKeyDown(Keys.Right))
            {
                if (!isPlayerJumping)
                {
                    playerState = RUN;
                }
                playerFlip = SpriteEffects.None;
                playerPos.X = MoveHorizontal(playerSpeedX, playerRec, playerPos, bounds, true);

                if (playerRec.Center.X > 750 && playerRec.Center.X < 2250)
                {
                    MoveBG(RIGHT);
                }
            }
            else if (kb.IsKeyDown(Keys.Left))
            {
                if (!isPlayerJumping)
                {
                    playerState = RUN;
                }
                playerFlip = SpriteEffects.FlipHorizontally;
                playerPos.X = MoveHorizontal(-playerSpeedX, playerRec, playerPos, bounds, true);

                if (playerRec.Center.X > 750 && playerRec.Center.X < 2250)
                {
                    MoveBG(LEFT);
                }
            }
            else
            {
                if (!isPlayerJumping)
                {
                    playerState = IDLE;
                }
            }

            if (kb.IsKeyDown(Keys.Z) && !prevKb.IsKeyDown(Keys.Z) && jumpCount < 2)
            {
                jump.CreateInstance().Play();
                playerState = JUMP;
                playerSpeedY = 8f;
                isPlayerJumping = true;
                jumpCount++;
            }

            playerPos.Y += -playerSpeedY;
            playerSpeedY += GRAVITY;
        }

        //Pre: GameTime gameTime
        //Post: None
        //Desc: Update player rectangles and animations
        private void UpdatePlayerRecs()
        {
            playerRec.X = (int)playerPos.X;
            playerRec.Y = (int)playerPos.Y;
            for (int i = 0; i < playerAnims.Length; i++)
            {
                playerAnims[i].destRec.X = playerRec.X;
                playerAnims[i].destRec.Y = playerRec.Y;
            }

            playerFeetRec = new Rectangle(playerRec.X + (int)(0.15f * playerRec.Width), playerRec.Y + (int)(playerRec.Height * 0.75f), (int)(playerRec.Width * 0.7f), (int)(playerRec.Height * 0.25f));
        }

        //Pre: None
        //Post: None
        //Desc: Reset game
        private void ResetGame()
        {
            day = 0;
            coins = 0;
            playerHealth = 100;
            numEnemies = 4;
            damageMultiplier = new float[] { 1, 1, 1, 1 };
            healthMultiplier = 1f;
            healthBarRec.Width = (int)(168 * (playerHealth / 100f));
            upgradePrice = new int[] { 350, 350, 350, 350 };
            priceMultiplier = new float[] { 1f, 1f, 1f, 1f };
            isGunOwned = new bool[] { true, false, false, false };
            numItems = new int[] { 0, 0, 0 };
            gunSelected = PISTOL;
            selectedBtnRec = selectBtnRecs[PISTOL];
            gunSelectedRec = new Rectangle(40, 100, gunRecs[gunSelected].Width, gunRecs[gunSelected].Height);
        }

        //Pre: String name of the save file to open
        //Post: None
        //Desc: Open and load in a save file
        private void OpenSave(String saveFile)
        {
            string line;
            string[] data;

            try
            {
                inFile = File.OpenText(saveFile);
                day = Convert.ToInt32(inFile.ReadLine());
                coins = Convert.ToInt32(inFile.ReadLine());
                playerHealth = Convert.ToInt32(inFile.ReadLine());
                line = inFile.ReadLine();
                data = line.Split(',');
                for (int i = 0; i < isGunOwned.Length; i++)
                {
                    isGunOwned[i] = Convert.ToBoolean(data[i]);
                }
                gunSelected = Convert.ToInt32(inFile.ReadLine());
                numEnemies = Convert.ToInt32(inFile.ReadLine());
                line = inFile.ReadLine();
                data = line.Split(',');
                for (int i = 0; i < damageMultiplier.Length; i++)
                {
                    damageMultiplier[i] = (float)Convert.ToDouble(data[i]);
                }
                healthMultiplier = (float)Convert.ToDouble(inFile.ReadLine());
                line = inFile.ReadLine();
                data = line.Split(',');
                for (int i = 0; i < upgradePrice.Length; i++)
                {
                    upgradePrice[i] = Convert.ToInt32(data[i]);
                }
                line = inFile.ReadLine();
                data = line.Split(',');
                for (int i = 0; i < priceMultiplier.Length; i++)
                {
                    priceMultiplier[i] = (float)Convert.ToDouble(data[i]);
                }
                line = inFile.ReadLine();
                data = line.Split(',');
                for (int i = 0; i < numItems.Length; i++)
                {
                    numItems[i] = Convert.ToInt32(data[i]);
                }
                inFile.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            selectedBtnRec = selectBtnRecs[gunSelected];
            gunSelectedRec = new Rectangle(40, 100, gunRecs[gunSelected].Width, gunRecs[gunSelected].Height);
        }

        //Pre: String name of the save file to save to
        //Post: None
        //Desc: Save game in current save file being used
        private void SaveGame(String saveFile)
        {
            dateSaved[selectedSaveNumber] = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            SaveDates();
            try
            {
                outFile = File.CreateText(saveFile);
                outFile.WriteLine(day);
                outFile.WriteLine(coins);
                outFile.WriteLine(playerHealth);
                outFile.WriteLine(isGunOwned[PISTOL] + "," + isGunOwned[SMG] + "," + isGunOwned[RIFLE] + "," + isGunOwned[SHOTGUN]);
                outFile.WriteLine(gunSelected);
                outFile.WriteLine(numEnemies);
                outFile.WriteLine(damageMultiplier[PISTOL] + "," + damageMultiplier[SMG] + "," + damageMultiplier[RIFLE] + "," + damageMultiplier[SHOTGUN]);
                outFile.WriteLine(healthMultiplier);
                outFile.WriteLine(upgradePrice[PISTOL] + "," + upgradePrice[SMG] + "," + upgradePrice[RIFLE] + "," + upgradePrice[SHOTGUN]);
                outFile.WriteLine(priceMultiplier[PISTOL] + "," + priceMultiplier[SMG] + "," + priceMultiplier[RIFLE] + "," + priceMultiplier[SHOTGUN]);
                outFile.WriteLine(numItems[WOOD] + "," + numItems[ROPE] + "," + numItems[GEM]);
                outFile.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        //Pre: None
        //Post: None
        //Desc: Open file 
        private void OpenDates()
        {
            try
            {
                inFile = File.OpenText("SavedDates.txt");
                dateSaved[SAVE1] = inFile.ReadLine();
                dateSaved[SAVE2] = inFile.ReadLine();
                dateSaved[SAVE3] = inFile.ReadLine();
                inFile.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        //Pre: None
        //Post: None
        //Desc: Open file 
        private void SaveDates()
        {
            try
            {
                outFile = File.CreateText("SavedDates.txt");
                outFile.WriteLine(dateSaved[SAVE1]);
                outFile.WriteLine(dateSaved[SAVE2]);
                outFile.WriteLine(dateSaved[SAVE3]);
                outFile.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
