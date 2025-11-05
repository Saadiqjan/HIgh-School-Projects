//Author: Saadiq Shahsamand
//File Name: Explosive.cs
//Project Name: ParticleProject
//Creation Date: Oct. 17 2023
//Modified Date: Oct. 30 2023
//Description: A type of emitter which will always emit an explosion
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
    class Explosive : Emitter
    {
        //Store the min and max particle values as constants
        private const float SCALE_MIN = 0.1f;
        private const float SCALE_MAX = 0.3f;
        private const int LIFE_MIN = 1500;
        private const int LIFE_MAX = 3500;
        private const int ANGLE_MIN = 0;
        private const int ANGLE_MAX = 360;
        private const int SPEED_MIN = 0;
        private const int SPEED_MAX = 850;

        /// <summary>
        /// Create an instance of an explosive emitter
        /// </summary>
        /// <param name="img">image of the particle</param>
        /// <param name="pos">position of the emitter</param>
        /// <param name="numParticles">number of particles to be launched</param>
        public Explosive (Texture2D img, Vector2 pos, int numParticles) : base(null, 0f, pos, numParticles, -1, -1, img, SCALE_MIN, SCALE_MAX, 
            LIFE_MIN, LIFE_MAX, ANGLE_MIN, ANGLE_MAX, SPEED_MIN, SPEED_MAX, Game1.gravity, Particle.BOWLING_BALL, Color.White, true, true)
        {
            //Check if number of particles is less than one or greater than max particles
            if (numParticles > MAX_PARTICLES)
            {
                //Set number of particles to max particles
                numParticles = MAX_PARTICLES;
            }
            else if (numParticles < 1)
            {
                //Set number of particles to 1
                numParticles = 1;
            }

            //Set emitter to active
            emitterState = ACTIVE;
        }

        /// <summary>
        /// Create an instance of an explosive emitter
        /// </summary>
        /// <param name="img">image of the particle</param>
        /// <param name="pos">position of the emitter</param>
        /// <param name="numParticles">number of particles to be launched</param>
        /// <param name="scaleMin">minimum size of particle</param>
        /// <param name="scaleMax">maximum size of particle</param>
        public Explosive(Texture2D img, Vector2 pos, int numParticles, float scaleMin, float scaleMax) : base(null, 0f, pos, numParticles, -1, -1, img, scaleMin, scaleMax,
            LIFE_MIN, LIFE_MAX, ANGLE_MIN, ANGLE_MAX, SPEED_MIN, SPEED_MAX, Game1.gravity, Particle.BOWLING_BALL, Color.White, true, true)
        {
            //Check if number of particles is less than one or greater than max particles
            if (numParticles > MAX_PARTICLES)
            {
                //Set number of particles to max particles
                numParticles = MAX_PARTICLES;
            }
            else if (numParticles < 1)
            {
                //Set number of particles to 1
                numParticles = 1;
            }

            //Set emitter to active
            emitterState = ACTIVE;
        }

        //Pre: gameTime for tracking time, a list of platform objects
        //Post: None
        //Desc: Update the emitter
        public override void Update(GameTime gameTime, List<Platform> platforms)
        {
            //CHeck if emitter is active
            if (emitterState == ACTIVE)
            {
                //Launch all particles
                LaunchAllParticles();

                //Set emitter to dead
                emitterState = DEAD;
            }

            //Update all particles
            UpdateAllParticles(gameTime, platforms);

            //Check if emitter is dead and has no particles
            if (emitterState == DEAD && particles.Count == 0)
            {
                //Set emitter state to done
                emitterState = DONE;
            }
        }

        //Pre: spriteBatch for drawing
        //Post: None
        //Desc: Draw the particles
        public override void Draw(SpriteBatch spriteBatch)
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
        }

        //Pre: None
        //Post: None
        //Desc: Launch all particles
        protected override void LaunchAllParticles()
        {
            //Loop through each particle
            for (int i = 0; i < numParticles; i++)
            {
                //Add a new particle to the particle list
                particles.Add(CreateParticle());

                //Launch the added particle at the emitter's position
                particles[i].Launch(pos);
            }
        }
    }
}
