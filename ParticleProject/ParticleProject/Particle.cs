//Author: Saadiq Shahsamand
//File Name: Particle.cs
//Project Name: ParticleProject
//Creation Date: Oct. 17 2023
//Modified Date: Oct. 30 2023
//Description: An individual unit of a larger system of elements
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
    class Particle
    {
        //Store the particle states
        public const int INACTIVE = 0;
        public const int ACTIVE = 1;
        public const int DEAD = 2;

        //Store rebound scalers
        public const float RUBBER_BALL = 0.8f;
        public const float BOWLING_BALL = 0.3f;
        public const float SPLAT_BALL = 0.1f;

        //Store particle attributes
        private Texture2D img;
        private Rectangle rec;
        private Vector2 pos;
        private float scale = 1f;
        private int lifeSpan;
        private Timer lifeTimer;
        private float angle;
        private Vector2 vel;
        private Vector2 forces;
        private float reboundScaler;
        private Color colour;
        private bool envCollisions;
        private int state;
        private float opacity;
        private bool fade;

        //Store speed tolerance
        private float speedTolerance = 0.005f;

        /// <summary>
        /// Create an instance of a particle
        /// </summary>
        /// <param name="img">particle image</param>
        /// <param name="scale">particle size</param>
        /// <param name="lifeSpan">particle lifespan</param>
        /// <param name="angle">particle launch angle</param>
        /// <param name="speed">particle speed</param>
        /// <param name="forces">x and y forces acting on particle</param>
        /// <param name="fade">whether particle should fade overtime or not</param>
        /// <param name="reboundScaler">how much velocity remains after collision</param>
        /// <param name="colour">colour of particle</param>
        /// <param name="envCollisions">should particle collide</param>
        public Particle(Texture2D img, float scale, int lifeSpan, int angle, float speed, Vector2 forces, bool fade, float reboundScaler, Color colour, bool envCollisions)
        {
            //Store the particle attributes
            this.img = img;
            this.scale = scale;
            this.rec = new Rectangle(0, 0, (int)(img.Width * scale), (int)(img.Height * scale));
            this.lifeSpan = lifeSpan;
            this.lifeTimer = new Timer(lifeSpan, false);
            this.angle = MathHelper.ToRadians(angle);
            this.vel = new Vector2((float)(speed * Math.Cos(this.angle)), -(float)(speed * Math.Sin(this.angle)));
            this.forces = forces;
            this.fade = fade;
            this.reboundScaler = reboundScaler;
            this.colour = colour;
            this.envCollisions = envCollisions;

            //Set the particle state to inactive
            this.state = INACTIVE;

            //Set the particle opacity to 1
            this.opacity = 1f;
        }
        
        //Pre: gameTime for tracking time, a list of platform objects
        //Post: None
        //Desc: Update the particle
        public void Update(GameTime gameTime, List<Platform> platforms)
        { 
            //Check if particle is in an active state
            if (state == ACTIVE)
            {
                //Update the life timer of the particle
                lifeTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);

                //Check if the life timer is active or finished
                if (lifeTimer.IsActive())
                {
                    //If fade is true adjust the particles opacity relative to its lifespan
                    if (fade) opacity = lifeTimer.GetTimeRemainingInt() / (float)lifeSpan;

                    //Add forces acting on the particle to its velocity
                    vel += forces;

                    //Translate the particle
                    Translate(vel * (float)gameTime.ElapsedGameTime.TotalSeconds);

                    //Check if particle collisions is true and the platforms list is not empty
                    if (envCollisions && platforms != null)
                    {
                        //Loop through each platform
                        for (int i = 0; i < platforms.Count; i++)
                        {
                            //Test the platform against the particle to see if they collide
                            if (platforms[i].GetBoundingBox().Intersects(rec))
                            {
                                //Check which side of the particle collided with the platform
                                if (platforms[i].GetBoundingBox().Contains(rec.Center.X, rec.Bottom)) //Bottom collision
                                {
                                    //Adjust the particles position so that it is on top of the platform
                                    rec.Y = platforms[i].GetBoundingBox().Top - rec.Height;
                                    pos.Y = platforms[i].GetBoundingBox().Top - rec.Height;

                                    //Adjust the particles velocity in the Y direction
                                    vel.Y *= -1 * reboundScaler;
                                }
                                else if (platforms[i].GetBoundingBox().Contains(rec.Center.X, rec.Top)) //Top collision
                                {
                                    //Adjust the particles position so that it is under the platform
                                    rec.Y = platforms[i].GetBoundingBox().Bottom + rec.Height;
                                    pos.Y = platforms[i].GetBoundingBox().Bottom + rec.Height;

                                    //Adjust the particles velocity in the Y direction
                                    vel.Y = vel.Y * -1 * reboundScaler;
                                }                                                          
                                else if (platforms[i].GetBoundingBox().Contains(rec.Left, rec.Center.Y)) //Left collison
                                {
                                    //Adjust the particles position so that it is on the right of the platform
                                    rec.X = platforms[i].GetBoundingBox().Right + rec.Width;
                                    pos.X = platforms[i].GetBoundingBox().Right + rec.Width;

                                    //Adjust the particles velocity in the X direction
                                    vel.X = vel.X * -1 * reboundScaler;
                                }
                                else if (platforms[i].GetBoundingBox().Contains(rec.Right, rec.Center.Y)) //Right collision
                                {
                                    //Adjust the particles position so that iti is on the left of the platform
                                    rec.X = platforms[i].GetBoundingBox().Left - rec.Width;
                                    pos.X = platforms[i].GetBoundingBox().Left - rec.Width;

                                    //Adjust the particles velocity in the X direction
                                    vel.X = vel.X * -1 * reboundScaler;
                                }
                            }
                        }
                    }

                    //Stop the particle when it's velocity goes below the tolerance
                    if (Math.Abs(vel.X) < speedTolerance && Math.Abs(vel.Y) < speedTolerance)
                    {
                        vel = Vector2.Zero;
                        forces = Vector2.Zero;
                    }
                }
                else if (lifeTimer.IsFinished()) 
                {
                    //Set the particles state to dead
                    state = DEAD;
                }
            }
        }

        //Pre: gameTime for tracking time, a list of platform objects, bool on whether particle explodes on impact or not
        //Post: None
        //Desc: Update the particle
        public void Update(GameTime gameTime, List<Platform> platforms, bool ExplodeOnCollision)
        {
            //Check if particle is in an active state
            if (state == ACTIVE)
            {
                //Update the life timer of the particle
                lifeTimer.Update(gameTime.ElapsedGameTime.TotalMilliseconds);

                //Check if the life timer is active or finished
                if (lifeTimer.IsActive())
                {
                    //If fade is true adjust the particles opacity relative to its lifespan
                    if (fade) opacity = lifeTimer.GetTimeRemainingInt() / (float)lifeSpan;

                    //Add forces acting on the particle to its velocity
                    vel += forces;

                    //Translate the particle
                    Translate(vel * (float)gameTime.ElapsedGameTime.TotalSeconds);

                    //Check if particle collisions is true and the platforms list is not empty
                    if (envCollisions && platforms != null)
                    {
                        //Loop through each platform
                        for (int i = 0; i < platforms.Count; i++)
                        {
                            //Test the platform against the particle to see if they collide
                            if (platforms[i].GetBoundingBox().Intersects(rec))
                            {
                                //Check which side of the particle collided with the platform
                                if (platforms[i].GetBoundingBox().Contains(rec.Center.X, rec.Bottom)) //Bottom collision
                                {
                                    //Adjust the particles position so that it is on top of the platform
                                    rec.Y = platforms[i].GetBoundingBox().Top - rec.Height;
                                    pos.Y = platforms[i].GetBoundingBox().Top - rec.Height;

                                    //Adjust the particles velocity in the Y direction
                                    vel.Y *= -1 * reboundScaler;
                                }
                                else if (platforms[i].GetBoundingBox().Contains(rec.Center.X, rec.Top)) //Top collision
                                {
                                    //Adjust the particles position so that it is under the platform
                                    rec.Y = platforms[i].GetBoundingBox().Bottom + rec.Height;
                                    pos.Y = platforms[i].GetBoundingBox().Bottom + rec.Height;

                                    //Adjust the particles velocity in the Y direction
                                    vel.Y = vel.Y * -1 * reboundScaler;
                                }
                                else if (platforms[i].GetBoundingBox().Contains(rec.Left, rec.Center.Y)) //Left collison
                                {
                                    //Adjust the particles position so that it is on the right of the platform
                                    rec.X = platforms[i].GetBoundingBox().Right + rec.Width;
                                    pos.X = platforms[i].GetBoundingBox().Right + rec.Width;

                                    //Adjust the particles velocity in the X direction
                                    vel.X = vel.X * -1 * reboundScaler;
                                }
                                else if (platforms[i].GetBoundingBox().Contains(rec.Right, rec.Center.Y)) //Right collision
                                {
                                    //Adjust the particles position so that iti is on the left of the platform
                                    rec.X = platforms[i].GetBoundingBox().Left - rec.Width;
                                    pos.X = platforms[i].GetBoundingBox().Left - rec.Width;

                                    //Adjust the particles velocity in the X direction
                                    vel.X = vel.X * -1 * reboundScaler;
                                }

                                //Check if particle should explode on collision
                                if (ExplodeOnCollision)
                                {
                                    //Set particle state to dead
                                    state = DEAD;
                                }
                            }
                        }
                    }

                    //Stop the particle when it's velocity goes below the tolerance
                    if (Math.Abs(vel.X) < speedTolerance && Math.Abs(vel.Y) < speedTolerance)
                    {
                        vel = Vector2.Zero;
                        forces = Vector2.Zero;
                    }
                }
                else if (lifeTimer.IsFinished())
                {
                    //Set the particles state to dead
                    state = DEAD;
                }
            }
        }

        //Pre: spritBatch to draw images
        //Post: None
        //Desc: Draw the particle
        public void Draw(SpriteBatch spriteBatch)
        {
            //Check if the particle is active and that it isnt fully transparent
            if (state == ACTIVE && opacity > 0)
            {
                //Draw the particle
                spriteBatch.Draw(img, rec, colour * opacity);
            }
        }

        //Pre: the change in position as a Vector2
        //Post: None
        //Desc: Translate the particle
        private void Translate(Vector2 deltaVel)
        {
            //Update the particle's position
            pos += deltaVel;

            //Update the particle's rectangle
            rec.X = (int)pos.X - rec.Width / 2;
            rec.Y = (int)pos.Y - rec.Height / 2;
        }


        //Pre: a Vector2 position
        //Post: None
        //Desc: Set the particles position
        private void SetPosition(Vector2 pos)
        {
            //Change the particle's position
            this.pos = pos;

            //Update the particle's rectangle
            rec.X = (int)this.pos.X - rec.Width / 2;
            rec.Y = (int)this.pos.Y - rec.Height / 2;
        }

        //Pre: None
        //Post: Vector2 of the particle position
        //Desc: return the particles current position
        public Vector2 GetPosition()
        {
            return pos;
        }

        //Pre: a starting position
        //Post: None
        //Desc: Launch the particle from the given position
        public void Launch(Vector2 startPos)
        {
            //Check if the particle's state is inactive
            if (state == INACTIVE)
            {
                //Activate the particle and set it at the given position
                state = ACTIVE;
                SetPosition(startPos);
                lifeTimer.Activate();
            }
        }

        //Pre: None
        //Post: the integer state of the particle
        //Desc: return the state of the particle
        public int GetState()
        {
            return state;
        }
    }
}
