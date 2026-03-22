using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace StellarRampage;

/// <summary>
/// Controls enemy spawning and scales difficulty the longer the player survives.
/// Spawn rate and enemy count increase over time. Stronger enemy types appear later.
/// </summary>
public class WaveManager
{
    public int   WaveNumber          { get; private set; } = 1;
    /// <summary>Starts at 1.0, grows by 0.3 per minute played.</summary>
    public float DifficultyMultiplier => 1f + (_timePlayed / 60f) * 0.3f;

    private float _timePlayed    = 0f;
    private float _spawnTimer    = 0f;
    private float _spawnInterval = 3f;

    private static readonly Random Rng = new();

    public List<EnemyShip> Tick(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _timePlayed  += dt;
        _spawnTimer  += dt;
        _spawnInterval = Math.Max(0.75f, 3f - _timePlayed / 90f);

        if (_spawnTimer < _spawnInterval)
            return new List<EnemyShip>();

        _spawnTimer = 0f;
        WaveNumber++;
        return SpawnWave();
    }

    private List<EnemyShip> SpawnWave()
    {
        int count = Math.Min(1 + (int)(_timePlayed / 30f), 5);
        var wave  = new List<EnemyShip>(count);

        for (int i = 0; i < count; i++)
        {
            float x = 60 + (float)Rng.NextDouble() * 680f;
            float y = -60 - i * 65f;
            wave.Add(new EnemyShip(new Vector2(x, y), PickType(), DifficultyMultiplier));
        }
        return wave;
    }

    private EnemyType PickType()
    {
        double roll = Rng.NextDouble();
        if (_timePlayed > 120f && roll < 0.05) return EnemyType.Boss;
        if (_timePlayed >  60f && roll < 0.15) return EnemyType.Heavy;
        if (_timePlayed >  30f && roll < 0.30) return EnemyType.Fast;
        return EnemyType.Basic;
    }

    public void Reset()
    {
        WaveNumber    = 1;
        _timePlayed   = 0f;
        _spawnTimer   = 0f;
        _spawnInterval = 3f;
    }
}
