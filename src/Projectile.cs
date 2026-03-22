using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StellarRampage;

/// <summary>
/// Base class for all projectiles (bullets, bombs).
/// </summary>
public abstract class Projectile : Entity
{
    public int  Damage      { get; protected set; }
    /// <summary>True = fired by an enemy, False = fired by the player.</summary>
    public bool EnemyFired  { get; protected set; }

    protected Projectile(Vector2 position, Vector2 velocity, int damage, bool enemyFired)
    {
        Position   = position;
        Velocity   = velocity;
        Damage     = damage;
        EnemyFired = enemyFired;
        Width      = 6;
        Height     = 12;
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        // Destroy when off-screen
        if (Position.Y < -80 || Position.Y > 750 ||
            Position.X < -80 || Position.X > 880)
            Kill();
    }
}
