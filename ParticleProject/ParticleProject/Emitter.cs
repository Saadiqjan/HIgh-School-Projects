//Author: Saadiq Shahsamand
//File Name: Emitter.cs
//Project Name: ParticleProject
//Creation Date: Oct. 17 2023
//Modified Date: Oct. 28 2023
//Description: Emitter will launch and manage particle
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using GameUtility;

namespace ParticleProject
{
    class Emitter
    {
        //Store infinite and max particles
        public const int INFINITE = -1;
        public const int MAX_PARTICLES = 5000;

        //Store the emitter states
        public const int INACTIVE = 0;
        public const int ACTIVE = 1;
        public const int DEAD = 2;
        public const int DONE = 3;
        protected int emitterState = INACTIVE;

        //Store the properties of the emitter
        protected Texture2D emImg;
        protected Rectangle emRec;
        protected float emImgScale;
        protected Vector2 pos;
        protected int launchTimeMin;
        protected int launchTimeMax;

        //Store a list of particles
        protected List<Particle> particles;

        //Store emitter properties
        protected Timer launchTimer;
        protected int numParticles;
        protected int numLaunched;
        protected bool doExplode;
        protected bool isRunning;
        protected bool showLauncher;

        //Store the particles properties
        protected Texture2D partImg;
        protected float scaleMin;
        protected float scaleMax;
        protected int lifeMin;
        protected int lifeMax;
        protected int angleMin;
        protected int angleMax;
        protected int speedMin;
        protected int speedMax;
        protected Vector2 forces;
        protected float reboundScaler;
        protected Color colour;
        protected bool envCollisions;
        protected bool fade;

        /// <summary>
        /// Create an instance of an emitter
        /// </summary>
        /// <param name="img">Image of emitter</param>
        /// <param name="scale">size of emitter</param>
        /// <param name="pos">position of emitter </param>
        /// <param name="numParticles">number of particles to be launched</param>
        /// <param name="launchTimeMin">minimum launch time</param>
        /// <param name="launchTimeMax">maximum launch time</param>
        /// <param name="partImg">image of particle</param>
        /// <param name="scaleMin">minimum size of particle</param>
        /// <param name="scaleMax">maximum size of particle</param>
        /// <param name="lifeMin">minimum lifespan of particle</param>
        /// <param name="lifeMax">maximum lifespan of particle</param>
        /// <param name="angleMin">minum angle of launch</param>
        /// <param name="angleMax">maximum angle of launch</param>
        /// <param name="speedMin">minimum speed of particle</param>
        /// <param name="speedMax">maximum speed of particle</param>
        /// <param name="forces">x and y forces acting on particle</param>
        /// <param name="reboundScaler">how much velocity remains after colliding</param>
        /// <param name="colour">colour of particle</param>
        /// <param name="envCollisions">whether the particle should collide or not</param>
        /// <param name="fade">whether the particle should fade ocvertime or not</param>
        public Emitter(Texture2D img, float scale, Vector2 pos, int numParticles, int launchTimeMin, int launchTimeMax, 
            Texture2D partImg, float scaleMin, float scaleMax, int lifeMin, int lifeMax, int angleMin, int angleMax, 
            int speedMin, int speedMax, Vector2 forces, float reboundScaler, Color colour, bool envCollisions, bool fade)
        {
            //Store entered parameters
            this.emImg = img;
            this.emImgScale = scale;
            this.pos = pos;
            this.numParticles = numParticles;
            this.partImg = partImg;
            this.scaleMin = scaleMin;
            this.scaleMax = scaleMax;
            this.lifeMin = lifeMin;
            this.lifeMax = lifeMax;
            this.angleMin = angleMin;
            this.angleMax = angleMax;
            this.speedMin = speedMin;
            this.speedMax = speedMax;
            this.forces = forces;
            this.reboundScaler = reboundScaler;
            this.colour = colour;
            this.envCollisions = envCollisions;
            this.fade = fade;

            //Check if emitter image is not null
            if (img != null)
            {
                //Create emitter rectangle
                this.emRec = new Rectangle((int)(pos.X - img.Width * scale / 2), (int)(pos.Y - img.Height * scale / 2), (int)(img.Width * scale), (int)(img.Height * scale));
            }

            //Check if launch time minimum or maximum is less than 0
            if (launchTimeMin < 0 || launchTimeMax < 0)
            {
                //Set explosion to true
                doExplode = true;
            }
            else
            {
                //Store launch time parameters
                this.launchTimeMin = launchTimeMin;
                this.launchTimeMax = launchTimeMax; 
            }

            //Randomize a launch time
            launchTimer = new Timer(Game1.rng.NextDouble() * (launchTimeMax - launchTimeMin) + launchTimeMin, true);

            //Initalize particle list
            particles = new List<Particle>();
        }

        //Pre: None
        //Post: Vector2 emitter position
        //Desc: return the position of the emitter
        public Vector2 GetPos()
        {
            return pos;
        }

        //Pre: None
        //Post: Integer state of emitter
        //Desc: Return the current state of the emitter
        public int GetState()
        {
            return emitterState;
        }

        //Pre: Position as a Vector2
        //Post: None
        //Desc: Set the emitter position to the new given one
        public void SetPos(Vector2 newPos)
        {
            pos = newPos;
        }

        //Pre: Integer state
        //Post: None
        //Desc: Change the emitters state
        public void SetState(int state)
        {
            emitterState = state;
        }

        //Pre: None
        //Post: None
        //Desc: Toggle on/off the bool isRunning
        public void ToggleIsRunning()
        {
            isRunning = !isRunning;
        }

        //Pre: None
        //Post: None
        //Desc: Toggle on/off the bool showLauncher
        public void ToggleShowLauncher()
        {
            showLauncher = !showLauncher;
        }

        //Pre: gameTime for tracking time, a list of platform objects
        //Post: None
        //Desc: Update the emitter
        public virtual void Update(GameTime gameTime, List<Platform> platforms)
        {
            //Check if isRunning is true
            if (isRunning && emitterState == ACTIVE)
            {
                //Check if the emitter is active
                if (emitterState == ACTIVE)
                {
                    //Update the launch timer
                    launchTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);

                    //Check if the launch timer has finished
                    if (launchTimer.IsFinished() && !doExplode) // Do explode is false
                    {
                        //Launch a particle
                        LaunchParticle();
                    }
                    else if (launchTimer.IsFinished() && doExplode) // Do explode is true
                    {
                        //Launch all particles
                        LaunchAllParticles();
                    }

                    //Check if the amount launched is equal to the particle amount
                    if (numLaunched == numParticles)
                    {
                        //Set the emitter state to dead
                        emitterState = DEAD;
                    }
                }

                //Update all particles
                UpdateAllParticles(gameTime, platforms);

                //Check if the emitter is dead and there are no particles left in the emitter
                if (emitterState == DEAD && particles.Count == 0)
                {
                    //Set the emitter state to done
                    emitterState = DONE;
                }
            }
        }

        //Pre: spritBatch to draw images
        //Post: None
        //Desc: Draw the emitter and its particles
        public virtual void Draw(SpriteBatch spriteBatch)
        {
            //Check if the emitter is active and has particles
            if (emitterState != INACTIVE && particles.Count > 0)
            {
                //Loop through each particle
                for (int i = 0; i < particles.Count; i++)
                {
                    //Draw the particle
                    particles[i].Draw(spriteBatch);
                }
            }

            //Check if the emitter image is not null
            if (emImg != null)
            {
                //Draw the emitter
                spriteBatch.Draw(emImg, emRec, Color.White);
            }
        }

        //Pre: None
        //Post: New particle
        //Desc: Create and return a new particle
        protected Particle CreateParticle()
        {
            //Randomize values for the particle between given ranges
            float scale = (float)(Game1.rng.NextDouble() * (scaleMax - scaleMin) + scaleMin);
            int lifeSpan = Game1.rng.Next(lifeMin, lifeMax + 1);
            int angle = Game1.rng.Next(angleMin, angleMax + 1);
            float speed = (float)(Game1.rng.NextDouble() * (speedMax - speedMin) + speedMin);

            //Return the new particle
            return new Particle(partImg, scale, lifeSpan, angle, speed, forces, fade, reboundScaler, colour, envCollisions);
        }

        //Pre: None
        //Post: None
        //Desc: Launch a new particle
        protected virtual void LaunchParticle()
        {
            //Check if the amount launched is less than amount particles or if the emitter is infinite
            if (numLaunched < numParticles || numParticles == INFINITE)
            {
                //Add a new particle to the particle list
                particles.Add(CreateParticle());

                //Launch the added particle at the emitters position
                particles[particles.Count - 1].Launch(pos);

                //Randomize a new launch timer
                launchTimer = new Timer(Game1.rng.NextDouble() * (launchTimeMax - launchTimeMin) + launchTimeMin, true);

                //Increment the amount launched
                numLaunched++;
            }
        }

        //Pre: None
        //Post: None
        //Desc: Launch all particles
        protected virtual void LaunchAllParticles()
        {
            //Clamp the number of particles between 1 and max particles
            if (numParticles < 1)
            {
                numParticles = 1;
            }
            else if (numParticles > MAX_PARTICLES)
            {
                numParticles = MAX_PARTICLES;
            }

            //Loop through each particle
            for (int i = 0; i < numParticles; i++)
            {
                //Add a new particle to the particle list
                particles.Add(CreateParticle());

                //Launch the added particle at the emitters position
                particles[i].Launch(pos);
            }

            //Deactivate the launch timer
            launchTimer.Deactivate();
        }

        //Pre: GameTime gameTime, a list of platforms
        //Post: None
        //Desc: Update all particles
        protected virtual void UpdateAllParticles(GameTime gameTime, List<Platform> platforms)
        {
            //Loop through each particle
            for (int i = 0; i < particles.Count; i++)
            {
                //Update the particle
                particles[i].Update(gameTime, platforms);

                //Check if the particle is dead
                if (particles[i].GetState() == Particle.DEAD)
                {
                    //Remove the particle
                    particles.RemoveAt(i);
                }
            }
        }
    }
}
