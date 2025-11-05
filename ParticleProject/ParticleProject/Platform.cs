//Author: Saadiq Shahsamand
//File Name: Platform.cs
//Project Name: ParticleProject
//Creation Date: Oct. 17 2023
//Modified Date: Oct. 17 2023
//Description: An object that particles can collide with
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
    class Platform
    {
        //Store the platforms
        private Texture2D img;
        private Rectangle rec;
        private Rectangle[] blockRecs;

        /// <summary>
        /// Create an instance of a platform
        /// </summary>
        /// <param name="blockImg">Image of the block</param>
        /// <param name="numBricks">Number of bricks</param>
        /// <param name="scale">size of blocks</param>
        /// <param name="x">X coordinate of platform</param>
        /// <param name="y">Y coordinate of platform</param>
        /// <param name="isHorizontal">whether the platform should be horizontal or not</param>
        public Platform(Texture2D blockImg, int numBricks, float scale, int x, int y, bool isHorizontal)
        {
            //Store the blocks
            img = blockImg;
            blockRecs = new Rectangle[Math.Max(1,numBricks)];

            //Store the block dimensions
            int width = (int)(img.Width * scale);
            int height = (int)(img.Height * scale);

            for (int i = 0; i < numBricks; i++)
            {
                blockRecs[i] = new Rectangle(x + (width * i * (isHorizontal ? 1 : 0)),  //Add on to x for each block if it is horizontal
                                             y + (height * i * (isHorizontal ? 0 : 1)), //Add on to y for each block if it is not horizontal
                                             width, height);
            }

            rec = new Rectangle(x, y, 
                                blockRecs[numBricks - 1].Right - blockRecs[0].Left,   //width = Right side of last block - Left side of first block
                                blockRecs[numBricks - 1].Bottom - blockRecs[0].Top);  //height = Bottom side of last block - Top side of first block
        }

        //Pre: None
        //Post: Rectangle of platform
        //Desc: Return the platforms rectangle
        public Rectangle GetBoundingBox()
        {
            return rec;
        }

        //Pre: Spritebatch to draw
        //Post: None
        //Desc: Draw the platforms
        public void Draw(SpriteBatch spriteBatch)
        {
            //Loop through each block
            for (int i = 0; i < blockRecs.Length; i++)
            {
                //Draw the block
                spriteBatch.Draw(img, blockRecs[i], Color.White);
            }
        }
    }
}
