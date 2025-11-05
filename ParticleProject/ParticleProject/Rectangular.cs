//Author: Saadiq Shahsamand
//File Name: Rectangular.cs
//Project Name: ParticleProject
//Creation Date: Oct. 24 2023
//Modified Date: Oct. 28 2023
//Description: An emitter that launches at random positions within a rectangle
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
    class Rectangular : Emitter
    {
        //Store max dimensions
        private const int MAX_DIMENSION = 400;

        //Store graphics device
        GraphicsDevice gd;

        //Store launch rectangle
        GameRectangle launchRec;

        //Store launch rectangle colour
        Color recColour;

        /// <summary>
        /// Create an instance of a rectangular emitter
        /// </summary>
        /// <param name="pos">position of emitter</param>
        /// <param name="numParticles">number of particles to be launched</param>
        /// <param name="launchAreaWidth">width of launch rectangle</param>
        /// <param name="launchAreaHeight">height of launch rectangle</param>
        /// <param name="gd">Grpahics Device to create, draw and update rectangle</param>
        /// <param name="recColour">colour of rectangle</param>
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
        /// <param name="showLauncher">whether to draw the rectangle launcher or not</param>
        public Rectangular(Vector2 pos, int numParticles, int launchAreaWidth, int launchAreaHeight,GraphicsDevice gd, Color recColour, 
            int launchTimeMin, int launchTimeMax, Texture2D partImg, float scaleMin, float scaleMax, int lifeMin, int lifeMax, int angleMin, 
            int angleMax, int speedMin, int speedMax, Vector2 forces, float reboundScaler, Color partColour, bool envCollisions, bool fade, 
            bool showLauncher) : base(null, 0f, pos, numParticles, launchTimeMin, launchTimeMax, partImg, scaleMin, scaleMax, lifeMin, 
                lifeMax, angleMin, angleMax, speedMin, speedMax, forces, reboundScaler, partColour, envCollisions, fade)
        {
            //Store parameters
            this.gd = gd;
            this.recColour = recColour;
            this.showLauncher = showLauncher;

            //Check if width is greater than max diemnsion or less than one
            if (launchAreaWidth > MAX_DIMENSION)
            {
                //Set width to max dimension
                launchAreaWidth = MAX_DIMENSION;
            }
            else if (launchAreaWidth < 1)
            {
                //Set width to 1
                launchAreaWidth = 1;
            }

            //Check if height is greater than max diemnsion or less than one
            if (launchAreaHeight > MAX_DIMENSION)
            {
                //Set height to max dimension
                launchAreaHeight = MAX_DIMENSION;
            }
            else if (launchAreaHeight < 1)
            {
                //Set height to one
                launchAreaHeight = 1;
            }

            //Create launch rectangle
            launchRec = new GameRectangle(gd, (int)(pos.X - launchAreaWidth / 2), (int)(pos.Y - launchAreaHeight / 2), launchAreaWidth, launchAreaHeight);
        }

        //Pre: None
        //Post: Vector position
        //Desc: Return a randomized launch position within the launch rectangle
        public Vector2 GetLaunchPos()
        {
            return new Vector2(Game1.rng.Next(launchRec.Left, launchRec.Right + 1), Game1.rng.Next(launchRec.Top, launchRec.Bottom + 1));
        }

        //Pre: Vector2 position
        //Post: None
        //Desc: Change the launch rectangle position 
        public void SetLaunchPos(Vector2 pos)
        {
            //Translate launch rectangle to given position
            launchRec.TranslateTo((int)pos.X, (int)pos.Y);
        }

        //Pre: spritebatch to draw 
        //Post: None
        //Desc: Draw the launch rectangle and its particles
        public override void Draw(SpriteBatch spriteBatch)
        {
            //Check if showLauncher is true
            if (showLauncher)
            {
                //Draw the launch rectangle
                launchRec.Draw(spriteBatch, recColour * 0.5f, true);
            }

            //Call the base class draw method
            base.Draw(spriteBatch);
        }

        //Pre: None
        //Post: None
        //Desc: Launch a particle
        protected override void LaunchParticle()
        {
            //Add a new particle to the particle list
            particles.Add(CreateParticle());

            //Launch the new particle at a random position in the launch rectangle
            particles[particles.Count - 1].Launch(GetLaunchPos());

            //Randomize a new launch timer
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

            //Loop thorugh each particle
            for (int i = 0; i < numParticles; i++)
            {
                //Add a new particle to the particle list
                particles.Add(CreateParticle());

                //Launch the new particle at a random position in the launch rectangle
                particles[i].Launch(GetLaunchPos());
            }

            //Deactivate launch timer
            launchTimer.Deactivate();
        }
    }
}
