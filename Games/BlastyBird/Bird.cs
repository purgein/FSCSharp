using FSCSharp;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Numerics;
using System.Text;

namespace BlastyBird
{
    public class Bird : VisibleGameObject
    {
        #region Constructors
        public Bird(Vector2 location)
        {
            Location = location;
            var tilesTexture = Raylib.LoadTexture("Resources/BirdTiles.png");

            var frames = new List<Vector2>();
            for (var y = 134; y <= 290; y += 150)
            {
                for (var x = 115; x <= 495; x += 190)
                {
                    frames.Add(new Vector2(x, y));
                }
            }
            var size = new Vector2(166, 115);
            Body = new AnimatedTilesSprite(tilesTexture, frames.ToArray(), size, 0.1f, 0.5f);
            Body.StartAnimation(true);
            //Body = new AnimatedTilesSprite(texture, 0.5f);

        }
        #endregion

        #region Overrides
        public override void Update(float delta)
        {
            YVelocity += 15;
            if (Game.KeyboardManager.IsKeyPressed(KeyboardKey.Space)) YVelocity = -500;

            Location = Location.Move(Go.Down, YVelocity * delta);
        }

        public override void Draw(float delta)
        {
            //Body.DrawAllTiles();
            Body.DrawAnimation(Location, delta);
        }
        #endregion

        #region Properties
        public Vector2 Location { get; set; }
        public AnimatedTilesSprite Body { get; set; }

        public float YVelocity { get; set; }
        #endregion
    }
}
