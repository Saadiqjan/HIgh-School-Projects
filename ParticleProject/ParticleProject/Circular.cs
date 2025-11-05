//Author: Saadiq Shahsamand
//File Name: Circular.cs
//Project Name: ParticleProject
//Creation Date: Oct. 24 2023
//Modified Date: Oct. 28 2023
//Description: An emitter that launches at random positions within a circle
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
    class Circular : Emitter
    {
        //Store the max radius a circle can have
        private const int MAX_RADIUS = 200;

        //Store graphics device
        GraphicsDevice gd;

        //Store the launch circle
        GameCircle launchCirc;

        //Store the circle colour
        Color circColour;

        /// <summary>
        /// Create an instance of a circular emitter
        /// </summary>
        /// <param name="pos">position of launch circle</param>
        /// <param name="numParticles">number of particles to be launched</param>
        /// <param name="launchTimeMin">minimum launch time</param>
        /// <param name="launchTimeMax">maximum launch time</param>
        /// <param name="partImg">image of particle</param>
        /// <param name="scaleMin">minimum size of particle</param>
        /// <param name="scaleMax">maximum size of particle</param>
        /// <param name="lifeMin">minimum lifespan of particle</param>
        /// <param name="lifeMax">maximum lifespan of particle</param>
        /// <param name="angleMin">minimum launch angle of particle</param>
        /// <param name="angleMax">maximum launch angle of particle</param>
        /// <param name="speedMin">minimum speed of particle</param>
        /// <param name="speedMax">maximum speed of particle</param>
        /// <param name="forces">x and y forces acting on particle</param>
        /// <param name="reboundScaler">how much velocity remains after colliding</param>
        /// <param name="partColour">colour of particle</param>
        /// <param name="envCollisions">whether particle should collide or not</param>
        /// <param name="fade">whether particle should fade overtime or not</param>
        /// <param name="launchAreaRadius">radius of launch circle</param>
        /// <param name="gd">Graphics Device used to create, draw and update launch circle</param>
        /// <param name="circColour">colour of circle</param>
        /// <param name="showLauncher">whether launcher should be drawn or not</param>
        public Circular(Vector2 pos, int numParticles, int launchTimeMin, int launchTimeMax, Texture2D partImg,
            float scaleMin, float scaleMax, int lifeMin, int lifeMax, int angleMin, int angleMax, int speedMin, int speedMax, Vector2 forces,
            float reboundScaler, Color partColour, bool envCollisions, bool fade, int launchAreaRadius, GraphicsDevice gd, 
            Color circColour, bool showLauncher) : base(null, 0f, pos, numParticles, launchTimeMin, launchTimeMax, partImg, scaleMin, 
                scaleMax, lifeMin, lifeMax, angleMin, angleMax, speedMin, speedMax, forces, reboundScaler, partColour, envCollisions, fade)
        {
            //Store parameters
            this.gd = gd;
            this.circColour = circColour;
            this.showLauncher = showLauncher;

            //Check if radius is less than one or greater than max radius
            if (launchAreaRadius > MAX_RADIUS)
            {
                //Set radius to max radius
                launchAreaRadius = MAX_RADIUS;
            }
            else if (launchAreaRadius < 1)
            {
                //Set radius to one
                launchAreaRadius = 1;
            }

            //Create launch circle
            launchCirc = new GameCircle(gd, pos, launchAreaRadius);
        }

        //Pre: None
        //Post: Vector launch position
        //Desc: Randomize a position within the launch circle
        public Vector2 GetLaunchPos()
        {
            //Randomize an angle
            double angle = (Game1.rng.NextDouble() * (2 * Math.PI));

            //Randomize a hypotenuse length between 0 and the radius
            int hypotenuse = Game1.rng.Next(0, launchCirc.GetRadius() + 1);

            //Determine the position of the hypotenuse relative to the circle centre
            double opposite = hypotenuse * Math.Sin(angle);
            double adjacent = hypotenuse * Math.Cos(angle);

            //Return the actual position
            return new Vector2(launchCirc.GetCentre().X + (int)adjacent, launchCirc.GetCentre().Y + (int)opposite);
        }

        //Pre: Vector2 position
        //Post: None
        //Desc: change the position of the launch circle
        public void SetLaunchPos(Vector2 pos)
        {
            //Translate the circle to the new position
            launchCirc.TranslateTo((int)pos.X, (int)pos.Y);
        }

        //Pre: SpriteBatch to draw images
        //Post: None
        //Desc: Draw the launcher and its particles
        public override void Draw(SpriteBatch spriteBatch)
        {
            //Check if showLauncher is true
            if (showLauncher)
            {
                //Draw the launch circle
                launchCirc.Draw(spriteBatch, circColour * 0.5f);
            }

            //Call the base class draw method
            base.Draw(spriteBatch);
        }

        //Pre: None
        //Post: None
        //Desc: Launch the particle
        protected override void LaunchParticle()
        {
            //Add a new particle to the particle list
            particles.Add(CreateParticle());

            //Launch particle at a random position in launch circle
            particles[particles.Count - 1].Launch(GetLaunchPos());

            //Create a new randomized launch timer
            launchTimer = new Timer(Game1.rng.NextDouble() * (launchTimeMax - launchTimeMin) + launchTimeMin, true);

            //Increment amount launched
            numLaunched++;
        }

        //Pre: None
        //Post: None
        //Desc: Launch all particles
        protected override void LaunchAllParticles()
        {
            //Clamp number of particles between 1 and max particles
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

                //Launch particle at a random position in launch circle
                particles[i].Launch(GetLaunchPos());
            }

            //Deactivate launch timer
            launchTimer.Deactivate();
        }
    }
}
