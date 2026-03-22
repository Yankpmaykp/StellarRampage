using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StellarRampage;

/// <summary>
/// Energy orb dropped by killed enemies. Player collects it to gain upgrade points.
/// </summary>
public class EnergyPickup : Entity
{
    public int EnergyValue { get; private set; }

    private float _bobTimer = 0f;

    public EnergyPickup(Vector2 position, int energyValue = 25)
    {
        Position    = position;
        EnergyValue = energyValue;
        Velocity    = new Vector2(0, 28f);
        Width       = 14;
        Height      = 14;
    }

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _bobTimer += dt * 2.5f;
        Position   = new Vector2(
            Position.X,
            Position.Y + Velocity.Y * dt + (float)Math.Sin(_bobTimer) * 0.25f);

        if (Position.Y > 700) Kill();
    }

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        int s  = Width / 2;
        int cx = (int)Position.X;
        int cy = (int)Position.Y;

        // Diamond / plus shape in cyan
        spriteBatch.Draw(pixel, new Rectangle(cx - s, cy - 2, s * 2, 4), Color.Cyan);
        spriteBatch.Draw(pixel, new Rectangle(cx - 2, cy - s, 4, s * 2), Color.Cyan);
        spriteBatch.Draw(pixel, new Rectangle(cx - s / 2, cy - s / 2, s, s), new Color(100, 255, 255, 220));
    }
}
