//Author: Saadiq Shahsamand
//File Name: Meteor.cs
//Project Name: ParticleProject
//Creation Date: Oct. 26 2023
//Modified Date: Oct. 30 2023
//Description: An emitter that launches particles followed by an emitter trail and will explode on collision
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
    class Meteor : Rectangular
    {
        //Store emitter lists
        private List<Explosive> explosives;
        private List<Emitter> trailEmitters;

        //Store particle images
        private Texture2D explodePartImg;
        private Texture2D trailPartImg;

        //Store minimum and maximum parts
        private int minParts;
        private int maxParts;

        //Store minimum and maximum trail particle scale
        float explodePartScaleMin;
        float explodePartScaleMax;
        float trailPartScaleMin;
        float trailPartScaleMax;

        /// <summary>
        /// Create an instance of a meteor emitter
        /// </summary>
        /// <param name="pos">position of emitter</param>
        /// <param name="numParticles">number of particles to be launched</param>
        /// <param name="launchAreaWidth">width of launch rectangle</param>
        /// <param name="launchAreaHeight">height of launch rectangle</param>
        /// <param name="gd">Graphics Device to create, draw and update launch rectangle</param>
        /// <param name="minParts">minimum number of particles in explosion</param>
        /// <param name="maxParts">maximum number of particles in explosion</param>
        /// <param name="launchTimeMin">minimum launch time</param>
        /// <param name="launchTimeMax">maximum launch time</param>
        /// <param name="partImg">image of particle</param>
        /// <param name="explodePartImg">image of explosion particle</param>
        /// <param name="trailPartImg">image of trail particle</param>
        /// <param name="scaleMin">minmum size of particle</param>
        /// <param name="scaleMax">maximum size of particle</param>
        /// <param name="explodePartScaleMin">minimum size of explosion particle</param>
        /// <param name="explodePartScaleMax">maximum size of explosion particle</param>
        /// <param name="trailPartScaleMin">minimum size of trail particle</param>
        /// <param name="trailPartScaleMax">maximum size of trail particle</param>
        /// <param name="lifeMin">minimum lifespan of particle</param>
        /// <param name="lifeMax">maximum lifespan of particle</param>
        /// <param name="angleMin">minimum launch anle</param>
        /// <param name="angleMax">maximum launxh angle</param>
        /// <param name="speedMin">minimum speed of particle</param>
        /// <param name="speedMax">maximum speed of particle</param>
        /// <param name="forces">x and y forces acting on particle</param>
        /// <param name="reboundScaler">how much velocity remains after collision</param>
        /// <param name="partColour">colour of particle</param>
        /// <param name="envCollisions">whether particles should collide or not</param>
        /// <param name="fade">whether particles should fade overtime or not</param>
        /// <param name="showLauncher">whether launch rectangle should be drawn or not</param>
        public Meteor(Vector2 pos, int numParticles, int launchAreaWidth, int launchAreaHeight, GraphicsDevice gd, int minParts, 
            int maxParts,int launchTimeMin, int launchTimeMax, Texture2D partImg, Texture2D explodePartImg, Texture2D trailPartImg, float scaleMin, 
            float scaleMax, float explodePartScaleMin, float explodePartScaleMax, float trailPartScaleMin, float trailPartScaleMax, int lifeMin, 
            int lifeMax, int angleMin, int angleMax, int speedMin, int speedMax, Vector2 forces, float reboundScaler, Color partColour, bool envCollisions, 
            bool fade, bool showLauncher) : base(pos, numParticles, launchAreaWidth, launchAreaHeight, gd, Color.White, launchTimeMin, launchTimeMax, partImg, 
                scaleMin, scaleMax, lifeMin, lifeMax, angleMin, angleMax, speedMin, speedMax, forces, reboundScaler, partColour, envCollisions, fade, showLauncher)
        {
            //Initailize lists of emitters
            explosives = new List<Explosive>();
            trailEmitters = new List<Emitter>();

            //Store parameters
            this.minParts = minParts;
            this.maxParts = maxParts;
            this.explodePartScaleMin = explodePartScaleMin;
            this.explodePartScaleMax = explodePartScaleMax;
            this.trailPartScaleMin = trailPartScaleMin;
            this.trailPartScaleMax = trailPartScaleMax;
            this.explodePartImg = explodePartImg;
            this.trailPartImg = trailPartImg;
        }

        //Pre: gameTime, list of platforms
        //Post: None
        //Desc: Update the emitters and their particles
        public override void Update(GameTime gameTime, List<Platform> platforms)
        {
            //Call base class update method
            base.Update(gameTime, platforms);

            //Check if emitter should be running
            if (isRunning)
            {
                //Loop through each trail emitter
                for (int i = 0; i < trailEmitters.Count; i++)
                {
                    //Update the emitter
                    trailEmitters[i].Update(gameTime, platforms);
                }

                //Loop through each explosive
                for (int i = 0; i < explosives.Count; i++)
                {
                    //Update the explosive emitter
                    explosives[i].Update(gameTime, platforms);
                }
            }
        }

        //Pre: spriteBatch to draw
        //Post: None
        //Desc: Draw the emitters and their particles
        public override void Draw(SpriteBatch spriteBatch)
        {
            //Loop through each trail emitter
            for (int i = 0; i < trailEmitters.Count; i++)
            {
                //Draw the emitter
                trailEmitters[i].Draw(spriteBatch);
            }

            //Call the base class draw method
            base.Draw(spriteBatch);  

            //Loop through each explosive
            for (int i = 0; i < explosives.Count; i++)
            {
                //Draw the explosive emitter
                explosives[i].Draw(spriteBatch);
            }
        }

        //Pre: None
        //Post: None
        //Desc: Launch a particle
        protected override void LaunchParticle()
        {
            //Call the base class method for launching a particle
            base.LaunchParticle();

            //Create a new emitter at the particle's position
            trailEmitters.Add(new Emitter(null, 0f, particles[particles.Count - 1].GetPosition(), Emitter.INFINITE, 10, 25,
                trailPartImg, trailPartScaleMin, trailPartScaleMax, 500, 550, 70, 110, 0, 50, -Game1.gravity, Particle.RUBBER_BALL, colour, true, true));

            //Set the emitter to active and toggle isRunning
            trailEmitters[particles.Count - 1].SetState(Emitter.ACTIVE);
            trailEmitters[particles.Count - 1].ToggleIsRunning();
        }

        //Pre: GameTime gameTime, a list of platforms
        //Post: None
        //Desc: Update all particles
        protected override void UpdateAllParticles(GameTime gameTime, List<Platform> platforms)
        {
            //Loop through each particle
            for (int i = 0; i < particles.Count; i++)
            {
                //Update the particle 
                particles[i].Update(gameTime, platforms, true);

                //Set the trail emitters position to the position of the particle
                trailEmitters[i].SetPos(particles[i].GetPosition());

                //Check if the particle is dead
                if (particles[i].GetState() == Particle.DEAD)
                {
                    //Randomize a number of particles
                    int numParts = Game1.rng.Next(minParts, maxParts + 1);

                    //Creat a new explosive emitter
                    explosives.Add(new Explosive(explodePartImg, particles[i].GetPosition(), numParts, explodePartScaleMin, explodePartScaleMax));

                    //Remove the trail emitter
                    trailEmitters.RemoveAt(i);

                    //Remove the particle
                    particles.RemoveAt(i);
                }
            }
        }
    }
}
