using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StellarRampage;

/// <summary>
/// Abstract base for every visible game object.
/// </summary>
public abstract class Entity
{
    public Vector2 Position { get; set; }
    public Vector2 Velocity { get; set; }
    public int Width  { get; protected set; }
    public int Height { get; protected set; }
    public bool IsAlive { get; protected set; } = true;

    public Rectangle Bounds => new Rectangle(
        (int)Position.X - Width  / 2,
        (int)Position.Y - Height / 2,
        Width,
        Height);

    public virtual void Update(GameTime gameTime)
    {
        Position += Velocity * (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

    public abstract void Draw(SpriteBatch spriteBatch, Texture2D pixel);

    public bool CollidesWith(Entity other) => Bounds.Intersects(other.Bounds);

    public virtual void Kill() => IsAlive = false;
}
