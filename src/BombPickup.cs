using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StellarRampage;

/// <summary>Rare pickup dropped by enemies. Restores one bomb charge.</summary>
public class BombPickup : Entity
{
    public int   BombCount { get; } = 1;
    private float _bobTimer;

    public BombPickup(Vector2 position)
    {
        Position = position;
        Width    = 16;
        Height   = 16;
        Velocity = new Vector2(0f, 26f);
    }

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _bobTimer += dt * 2.5f;
        Position   = new Vector2(
            Position.X,
            Position.Y + Velocity.Y * dt + (float)Math.Sin(_bobTimer) * 0.4f);
        if (Position.Y > 700) Kill();
    }

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        int cx = (int)Position.X;
        int cy = (int)Position.Y;
        spriteBatch.Draw(pixel, new Rectangle(cx - 7, cy - 6, 14, 12), Color.OrangeRed);
        spriteBatch.Draw(pixel, new Rectangle(cx - 5, cy - 4, 10,  8), Color.Orange);
        spriteBatch.Draw(pixel, new Rectangle(cx - 1, cy - 11, 2,  6), Color.SaddleBrown);
    }
}
