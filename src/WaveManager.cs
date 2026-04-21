using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace StellarRampage;

/// <summary>
/// Controls enemy spawning, difficulty scaling, formation selection, and boss events.
/// </summary>
public class WaveManager
{
    public int   WaveNumber          { get; private set; } = 1;
    public float DifficultyMultiplier => 1f + (_timePlayed / 60f) * 0.3f;

    private float _timePlayed     = 0f;
    private float _spawnTimer     = 0f;
    private float _spawnInterval  = 3f;
    private float _nextBossTime   = 180f;   // first boss at 3 minutes

    private static readonly Random Rng = new();

    private enum Formation { Scatter, LineHorizontal, VShape, Swarm, Pincer }

    public List<EnemyShip> Tick(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _timePlayed   += dt;
        _spawnTimer   += dt;
        _spawnInterval = Math.Max(0.75f, 3f - _timePlayed / 90f);

        // Scheduled boss event (independent of normal spawn timer)
        if (_timePlayed >= _nextBossTime)
        {
            _nextBossTime += 150f;
            WaveNumber++;
            ScreenReader.Speak("¡Un jefe se aproxima! ¡Prepárate!", true);
            return new List<EnemyShip>
            {
                new EnemyShip(new Vector2(400f, -80f), EnemyType.Boss, DifficultyMultiplier)
            };
        }

        if (_spawnTimer < _spawnInterval)
            return new List<EnemyShip>();

        _spawnTimer = 0f;
        WaveNumber++;
        return SpawnFormationWave();
    }

    private List<EnemyShip> SpawnFormationWave()
    {
        float d = DifficultyMultiplier;

        return PickFormation() switch
        {
            Formation.LineHorizontal => SpawnLine(d),
            Formation.VShape         => SpawnVShape(d),
            Formation.Swarm          => SpawnSwarm(d),
            Formation.Pincer         => SpawnPincer(d),
            _                        => SpawnScatter(d),
        };
    }

    // ── Formations ────────────────────────────────────────────────────────────

    private List<EnemyShip> SpawnScatter(float d)
    {
        int count = Math.Min(1 + (int)(_timePlayed / 30f), 5);
        var wave  = new List<EnemyShip>(count);
        for (int i = 0; i < count; i++)
        {
            float x = 60 + (float)Rng.NextDouble() * 680f;
            float y = -60 - i * 65f;
            wave.Add(new EnemyShip(new Vector2(x, y), PickType(), d));
        }
        return wave;
    }

    private List<EnemyShip> SpawnLine(float d)
    {
        int count = 3 + Rng.Next(3);   // 3–5
        var wave  = new List<EnemyShip>(count);
        float spacing = 680f / (count + 1);
        for (int i = 0; i < count; i++)
        {
            float x = 60 + spacing * (i + 1);
            wave.Add(new EnemyShip(new Vector2(x, -60f), PickType(), d));
        }
        return wave;
    }

    private List<EnemyShip> SpawnVShape(float d)
    {
        // 5-enemy V pointing upward (they descend toward player)
        float[] xs = { 160f, 270f, 400f, 530f, 640f };
        float[] ys = { -40f, -100f, -160f, -100f, -40f };
        var wave = new List<EnemyShip>(5);
        for (int i = 0; i < 5; i++)
            wave.Add(new EnemyShip(new Vector2(xs[i], ys[i]), PickType(), d));
        return wave;
    }

    private List<EnemyShip> SpawnSwarm(float d)
    {
        int count = 6 + Rng.Next(3);   // 6–8 basic enemies
        var wave  = new List<EnemyShip>(count);
        for (int i = 0; i < count; i++)
        {
            float x = 60 + (float)Rng.NextDouble() * 680f;
            float y = -40 - i * 50f;
            wave.Add(new EnemyShip(new Vector2(x, y), EnemyType.Basic, d * 0.85f));
        }
        return wave;
    }

    private List<EnemyShip> SpawnPincer(float d)
    {
        // Two heavy enemies flanking from opposite sides
        return new List<EnemyShip>
        {
            new EnemyShip(new Vector2(80f,  -60f), EnemyType.Heavy, d),
            new EnemyShip(new Vector2(720f, -60f), EnemyType.Heavy, d),
        };
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private Formation PickFormation()
    {
        if (_timePlayed < 45f)  return Formation.Scatter;
        if (_timePlayed < 90f)  return Rng.NextDouble() < 0.5 ? Formation.Scatter : Formation.LineHorizontal;
        if (_timePlayed < 120f)
        {
            double r = Rng.NextDouble();
            return r < 0.33 ? Formation.Scatter : r < 0.66 ? Formation.LineHorizontal : Formation.VShape;
        }
        if (_timePlayed < 150f)
        {
            double r = Rng.NextDouble();
            return r < 0.25 ? Formation.Scatter
                 : r < 0.50 ? Formation.LineHorizontal
                 : r < 0.75 ? Formation.VShape
                 : Formation.Swarm;
        }
        double roll = Rng.NextDouble();
        return roll < 0.20 ? Formation.Scatter
             : roll < 0.40 ? Formation.LineHorizontal
             : roll < 0.60 ? Formation.VShape
             : roll < 0.80 ? Formation.Swarm
             : Formation.Pincer;
    }

    private EnemyType PickType()
    {
        double roll = Rng.NextDouble();
        if (_timePlayed >  90f && roll < 0.10) return EnemyType.Shooter;
        if (_timePlayed >  60f && roll < 0.20) return EnemyType.Heavy;
        if (_timePlayed >  30f && roll < 0.35) return EnemyType.Fast;
        return EnemyType.Basic;
    }

    public void Reset()
    {
        WaveNumber    = 1;
        _timePlayed   = 0f;
        _spawnTimer   = 0f;
        _spawnInterval = 3f;
        _nextBossTime  = 180f;
    }
}
