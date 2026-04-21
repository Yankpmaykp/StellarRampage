using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StellarRampage;

/// <summary>
/// Central orchestrator: owns all game objects, systems and game-state logic.
/// Call Update() and Draw() once per frame from Game1.
/// </summary>
public class GameManager
{
    private readonly GameStateMachine _sm             = new();
    private readonly TutorialPrompt   _tutorialPrompt = new();

    public GameState State      => _sm.State;
    /// <summary>True when a menu or pre-tutorial screen is active (blocks Escape-to-exit in Game1).</summary>
    public bool      IsMenuOpen => _sm.IsInMenu || _sm.State == GameState.PreTutorial;
    public int       Score { get; private set; } = 0;

    // ── Game objects ──────────────────────────────────────────────────────────
    private PlayerShip               _player      = null!;
    private readonly List<EnemyShip>  _enemies     = new();
    private readonly List<Bullet>     _bullets     = new();
    private readonly List<Bomb>       _bombs       = new();
    private readonly List<EnergyPickup> _pickups   = new();
    private readonly List<Laser>      _lasers      = new();
    private readonly List<BombPickup> _bombPickups = new();

    // ── Systems ───────────────────────────────────────────────────────────────
    private UpgradeSystem   _upgradeSystem = null!;
    private UpgradeMenu     _upgradeMenu   = null!;
    private StatsDisplay    _statsDisplay  = null!;
    private WaveManager     _waveManager   = null!;
    private TutorialManager _tutorial      = null!;

    // ── Screen ────────────────────────────────────────────────────────────────
    private readonly int _sw, _sh;

    private KeyboardState _prevKeys;
    private static readonly Random Rng = new();

    public GameManager(int screenWidth, int screenHeight)
    {
        _sw = screenWidth;
        _sh = screenHeight;
        BuildObjects();
    }

    // ── Initialization ────────────────────────────────────────────────────────

    private void BuildObjects()
    {
        _player        = new PlayerShip(new Vector2(_sw / 2f, _sh - 80));
        _upgradeSystem = new UpgradeSystem(_player.Stats, _player.Weapon);
        _upgradeMenu   = new UpgradeMenu(_upgradeSystem);
        _statsDisplay  = new StatsDisplay(_player.Stats);
        _waveManager   = new WaveManager();
        _tutorial      = new TutorialManager(_player, _upgradeMenu, _statsDisplay);
    }

    // ── Update ────────────────────────────────────────────────────────────────

    public void Update(GameTime gameTime)
    {
        var keys = Keyboard.GetState();

        // Pre-tutorial yes/no prompt
        if (_sm.State == GameState.PreTutorial)
        {
            _tutorialPrompt.Update();
            if      (_tutorialPrompt.Answer == true)  _sm.Fire(GameTrigger.AcceptTutorial);
            else if (_tutorialPrompt.Answer == false) _sm.Fire(GameTrigger.SkipTutorial);
            _prevKeys = keys;
            return;
        }

        // Upgrade menu blocks everything (including during Tutorial step)
        if (_upgradeMenu.IsOpen)
        {
            _upgradeMenu.Update(gameTime);
            if (!_upgradeMenu.IsOpen && _sm.State == GameState.UpgradeMenu)
                _sm.Fire(GameTrigger.CloseUpgradeMenu);
            _prevKeys = keys;
            return;
        }

        // Stats display
        if (_sm.State == GameState.StatsDisplay)
        {
            bool close = (keys.IsKeyDown(Keys.H)     && !_prevKeys.IsKeyDown(Keys.H)) ||
                         (keys.IsKeyDown(Keys.Escape) && !_prevKeys.IsKeyDown(Keys.Escape));
            if (close) { _statsDisplay.Close(); _sm.Fire(GameTrigger.CloseStats); }
            _prevKeys = keys;
            return;
        }

        switch (_sm.State)
        {
            case GameState.Tutorial: UpdateTutorial(gameTime, keys); break;
            case GameState.Playing:  UpdatePlaying(gameTime, keys);  break;
            case GameState.GameOver: UpdateGameOver(keys);           break;
        }
        _prevKeys = keys;
    }

    // ── Tutorial ──────────────────────────────────────────────────────────────

    private void UpdateTutorial(GameTime gameTime, KeyboardState keys)
    {
        _tutorial.Update(gameTime, _bullets, _bombs);
        TickProjectiles(gameTime);
        if (_tutorial.IsComplete)
        {
            _bullets.Clear();
            _bombs.Clear();
            _enemies.Clear();
            _sm.Fire(GameTrigger.StartGame);
            ScreenReader.Speak("¡La batalla comienza! ¡Buena suerte!", true);
        }
    }

    // ── Playing ───────────────────────────────────────────────────────────────

    private void UpdatePlaying(GameTime gameTime, KeyboardState keys)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // — Movement (dash overrides normal movement) — — — — — — — — — — — — —
        if (_player.Dodge.IsActive)
        {
            float dx = _player.Dodge.GetDashVelocityX() * dt;
            _player.Position = new Vector2(
                Math.Clamp(_player.Position.X + dx, _player.Width / 2f, _sw - _player.Width / 2f),
                _player.Position.Y);
        }
        else
        {
            if (keys.IsKeyDown(Keys.Left))  _player.MoveLeft(gameTime, _sw);
            if (keys.IsKeyDown(Keys.Right)) _player.MoveRight(gameTime, _sw);
        }

        // — Dodge (Z + movement direction) — — — — — — — — — — — — — — — — — —
        if (keys.IsKeyDown(Keys.Z) && !_prevKeys.IsKeyDown(Keys.Z))
        {
            float dir = keys.IsKeyDown(Keys.Left)  ? -1f
                      : keys.IsKeyDown(Keys.Right) ?  1f : 0f;
            if (dir != 0f)
            {
                bool ok = _player.TryDodge(dir);
                if (!ok) ScreenReader.Speak($"Esquiva en recarga: {_player.Dodge.RemainingCooldown:F0}s.", false);
                else     ScreenReader.Speak("¡Esquiva!", false);
            }
        }

        // — Weapons — — — — — — — — — — — — — — — — — — — — — — — — — — — — —
        if (keys.IsKeyDown(Keys.Space) && !_prevKeys.IsKeyDown(Keys.Space))
        {
            bool shift = keys.IsKeyDown(Keys.LeftShift) || keys.IsKeyDown(Keys.RightShift);
            if (shift)
            {
                var bomb = _player.TryLaunchBomb();
                if (bomb != null) _bombs.Add(bomb);
                else ScreenReader.Speak("Sin bombas.", false);
            }
            else
            {
                var bullet = _player.TryShoot();
                if (bullet != null) _bullets.Add(bullet);
                else if (_player.Weapon.IsReloading)
                    ScreenReader.Speak("Recargando.", false);
            }
        }
        if (keys.IsKeyDown(Keys.Down) && !_prevKeys.IsKeyDown(Keys.Down))
            _player.TryReload();

        if (keys.IsKeyDown(Keys.Up) && !_prevKeys.IsKeyDown(Keys.Up))
        {
            bool ok = _player.TryActivateShield();
            if (!ok && _player.Shield.IsOnCooldown)
                ScreenReader.Speak($"Escudo en recarga: {_player.Shield.RemainingCooldown:F0}s.", false);
        }

        if (keys.IsKeyDown(Keys.S) && !_prevKeys.IsKeyDown(Keys.S))
        {
            _upgradeMenu.Open();
            _sm.Fire(GameTrigger.OpenUpgradeMenu);
            return;
        }

        if (keys.IsKeyDown(Keys.H) && !_prevKeys.IsKeyDown(Keys.H))
        {
            _statsDisplay.Open();
            _sm.Fire(GameTrigger.OpenStats);
        }

        // — Player — — — — — — — — — — — — — — — — — — — — — — — — — — — — — —
        _player.Update(gameTime);

        // — Enemies — — — — — — — — — — — — — — — — — — — — — — — — — — — — —
        _enemies.AddRange(_waveManager.Tick(gameTime));

        foreach (var e in _enemies)
        {
            e.Update(gameTime);

            // Penalty for enemies that slip past the bottom
            if (e.ReachedBottom && !_player.Shield.IsActive && !_player.Dodge.IsActive)
            {
                _player.TakeDamage(30f);
                ScreenReader.Speak("¡Nave enemiga escapó! ¡Daño recibido!", false);
            }

            if (e.IsAlive && e.CollidesWith(_player)
                && !_player.Shield.IsActive && !_player.Dodge.IsActive)
            {
                _player.TakeDamage(25f);
                e.Kill();
            }

            var atk = e.PollAttack();
            switch (atk)
            {
                case AttackType.Bullet:
                    _bullets.Add(e.CreateBullet());
                    break;
                case AttackType.Spread:
                    _bullets.AddRange(e.CreateBulletSpread());
                    ScreenReader.Speak("¡Lluvia de balas!", false);
                    break;
                case AttackType.Laser:
                    _lasers.Add(new Laser(e.Position.X, e.LaserDamage, _sh));
                    ScreenReader.Speak("¡Rayo enemigo! ¡Esquiva!", false);
                    break;
            }
        }
        _enemies.RemoveAll(e => !e.IsAlive);

        // — Projectiles & lasers — — — — — — — — — — — — — — — — — — — — — — —
        TickProjectiles(gameTime);
        ResolveBulletCollisions();
        ResolveBombCollisions();

        foreach (var laser in _lasers)
        {
            laser.Update(gameTime);
            if (laser.TryHitPlayer(_player) && !_player.Shield.IsActive && !_player.Dodge.IsActive)
                _player.TakeDamage(laser.Damage);
        }
        _lasers.RemoveAll(l => !l.IsAlive);

        // — Pickups — — — — — — — — — — — — — — — — — — — — — — — — — — — — —
        foreach (var p in _pickups)
        {
            p.Update(gameTime);
            if (p.IsAlive && p.CollidesWith(_player))
            {
                _upgradeSystem.AddEnergy(p.EnergyValue);
                p.Kill();
                ScreenReader.Speak($"Energía recogida: {p.EnergyValue}.", false);
            }
        }
        _pickups.RemoveAll(p => !p.IsAlive);

        foreach (var bp in _bombPickups)
        {
            bp.Update(gameTime);
            if (bp.IsAlive && bp.CollidesWith(_player))
            {
                _player.Stats.BombsRemaining =
                    Math.Min(_player.Stats.BombsRemaining + bp.BombCount, _player.Stats.MaxBombs);
                bp.Kill();
                ScreenReader.Speak("¡Bomba extra recogida!", false);
            }
        }
        _bombPickups.RemoveAll(bp => !bp.IsAlive);

        // — Game over — — — — — — — — — — — — — — — — — — — — — — — — — — — —
        if (!_player.Stats.IsAlive)
        {
            _sm.Fire(GameTrigger.PlayerDied);
            ScreenReader.Speak(
                $"Has sido derrotado. Puntuación final: {Score}. Presiona Enter para reiniciar.",
                true);
        }
    }

    // ── Game-over ─────────────────────────────────────────────────────────────

    private void UpdateGameOver(KeyboardState keys)
    {
        if (keys.IsKeyDown(Keys.Enter) && !_prevKeys.IsKeyDown(Keys.Enter))
            Restart();
    }

    private void Restart()
    {
        _enemies.Clear();
        _bullets.Clear();
        _bombs.Clear();
        _pickups.Clear();
        _lasers.Clear();
        _bombPickups.Clear();
        Score = 0;
        BuildObjects();
        _sm.Fire(GameTrigger.Restart);
        ScreenReader.Speak("¡Juego reiniciado! ¡Buena suerte!", true);
    }

    // ── Collision helpers ─────────────────────────────────────────────────────

    private void TickProjectiles(GameTime gameTime)
    {
        foreach (var b in _bullets) b.Update(gameTime);
        foreach (var b in _bombs)   b.Update(gameTime);
        _bullets.RemoveAll(b => !b.IsAlive);
        _bombs.RemoveAll(b => !b.IsAlive);
    }

    private void ResolveBulletCollisions()
    {
        foreach (var bullet in _bullets)
        {
            if (!bullet.IsAlive) continue;

            if (!bullet.EnemyFired)
            {
                // Try to intercept a breakable enemy bullet first
                bool intercepted = false;
                foreach (var other in _bullets)
                {
                    if (!other.IsAlive || !other.EnemyFired || !other.IsBreakable) continue;
                    if (!bullet.CollidesWith(other)) continue;
                    bullet.Kill();
                    other.Kill();
                    ScreenReader.Speak("¡Proyectil destruido!", false);
                    intercepted = true;
                    break;
                }
                if (intercepted) continue;

                foreach (var enemy in _enemies)
                {
                    if (!enemy.IsAlive || !bullet.CollidesWith(enemy)) continue;
                    enemy.TakeDamage(bullet.Damage);
                    bullet.Kill();
                    if (!enemy.IsAlive) OnEnemyKilled(enemy);
                    break;
                }
            }
            else
            {
                if (!_player.Shield.IsActive && !_player.Dodge.IsActive
                    && bullet.CollidesWith(_player))
                {
                    _player.TakeDamage(bullet.Damage);
                    bullet.Kill();
                }
            }
        }
    }

    private void ResolveBombCollisions()
    {
        foreach (var bomb in _bombs)
        {
            if (!bomb.IsAlive) continue;
            foreach (var enemy in _enemies)
            {
                if (!enemy.IsAlive || !bomb.CollidesWith(enemy)) continue;
                ExplodeBomb(bomb);
                bomb.Kill();
                break;
            }
        }
    }

    private void ExplodeBomb(Bomb bomb)
    {
        ScreenReader.Speak("¡Bomba!", false);
        foreach (var enemy in _enemies)
        {
            if (!enemy.IsAlive) continue;
            float dist = Vector2.Distance(bomb.Position, enemy.Position);
            if (dist > bomb.ExplosionRadius) continue;
            float mult = 1f - dist / bomb.ExplosionRadius * 0.5f;
            enemy.TakeDamage((int)(bomb.Damage * mult));
            if (!enemy.IsAlive) OnEnemyKilled(enemy);
        }
    }

    private void OnEnemyKilled(EnemyShip enemy)
    {
        Score += enemy.ScoreValue;
        double roll = Rng.NextDouble();
        if (roll < 0.06)
            _bombPickups.Add(new BombPickup(enemy.Position));
        else if (roll < 0.75)
            _pickups.Add(new EnergyPickup(enemy.Position, enemy.EnergyDrop));
    }

    // ── Draw ──────────────────────────────────────────────────────────────────

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font)
    {
        if (_sm.State == GameState.PreTutorial)
        {
            _tutorialPrompt.Draw(spriteBatch, pixel, font, _sw, _sh);
            return;
        }

        // Lasers drawn first (behind ships)
        foreach (var l in _lasers) l.Draw(spriteBatch, pixel);

        foreach (var p  in _pickups)     p.Draw(spriteBatch, pixel);
        foreach (var bp in _bombPickups) bp.Draw(spriteBatch, pixel);
        foreach (var e  in _enemies)     e.Draw(spriteBatch, pixel);
        foreach (var b  in _bullets)     b.Draw(spriteBatch, pixel);
        foreach (var b  in _bombs)       b.Draw(spriteBatch, pixel);
        _player.Draw(spriteBatch, pixel);

        if (_sm.State == GameState.Tutorial)
            _tutorial.Draw(spriteBatch, pixel, font, _sw, _sh);

        if (_sm.State != GameState.GameOver)
            DrawHUD(spriteBatch, pixel, font);

        if (_sm.State == GameState.UpgradeMenu || _upgradeMenu.IsOpen)
            _upgradeMenu.Draw(spriteBatch, pixel, font, _sw, _sh);

        if (_sm.State == GameState.StatsDisplay)
            _statsDisplay.Draw(spriteBatch, pixel, font, _sw, _sh);

        if (_sm.State == GameState.GameOver)
            DrawGameOver(spriteBatch, pixel, font);
    }

    private void DrawHUD(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font)
    {
        int y = _sh - 22;

        // Health bar
        float hpRatio = _player.Stats.CurrentHealth / _player.Stats.MaxHealth;
        spriteBatch.Draw(pixel, new Rectangle(8, y, 180, 14), Color.DarkRed);
        spriteBatch.Draw(pixel, new Rectangle(8, y, (int)(180 * hpRatio), 14), Color.LimeGreen);
        spriteBatch.DrawString(font,
            $"HP {(int)_player.Stats.CurrentHealth}/{(int)_player.Stats.MaxHealth}",
            new Vector2(10, y - 1), Color.White);

        // Ammo
        string ammo = _player.Weapon.IsReloading
            ? $"Recargando… {(int)(_player.Weapon.ReloadProgress * 100)}%"
            : $"Mun: {_player.Weapon.Ammo}/{_player.Weapon.MaxAmmo}";
        spriteBatch.DrawString(font, ammo, new Vector2(200, y), Color.Yellow);

        // Bombs
        spriteBatch.DrawString(font, $"Bombas: {_player.Stats.BombsRemaining}",
            new Vector2(380, y), Color.OrangeRed);

        // Score
        spriteBatch.DrawString(font, $"Pts: {Score}", new Vector2(500, y), Color.White);

        // Energy
        spriteBatch.DrawString(font, $"Energía: {_player.Stats.UpgradePoints}",
            new Vector2(640, y), Color.Cyan);

        // Shield status
        if (_player.Shield.IsActive)
            spriteBatch.DrawString(font, "ESCUDO ACTIVO",
                new Vector2(340, _sh - 42), Color.DeepSkyBlue);
        else if (_player.Shield.IsOnCooldown)
            spriteBatch.DrawString(font, $"Escudo: {_player.Shield.RemainingCooldown:F1}s",
                new Vector2(340, _sh - 42), Color.SlateGray);

        // Dodge status
        if (_player.Dodge.IsActive)
            spriteBatch.DrawString(font, "¡ESQUIVANDO!",
                new Vector2(550, _sh - 42), Color.Gold);
        else if (_player.Dodge.IsOnCooldown)
            spriteBatch.DrawString(font, $"Esquiva: {_player.Dodge.RemainingCooldown:F1}s",
                new Vector2(550, _sh - 42), Color.SlateGray);

        // Wave
        if (_sm.State == GameState.Playing)
            spriteBatch.DrawString(font, $"Oleada {_waveManager.WaveNumber}",
                new Vector2(8, _sh - 42), Color.DimGray);

        // Boss health bar (prominent, at the top)
        var boss = _enemies.Find(e => e.Type == EnemyType.Boss && e.IsAlive);
        if (boss != null)
        {
            float ratio = boss.Health / boss.MaxHealth;
            spriteBatch.Draw(pixel, new Rectangle(100, 8, 600, 16), Color.DarkRed);
            spriteBatch.Draw(pixel, new Rectangle(100, 8, (int)(600 * ratio), 16),
                new Color(180, 0, 200));
            string bossText = $"JEFE: {(int)boss.Health}/{(int)boss.MaxHealth}";
            Vector2 bs = font.MeasureString(bossText);
            spriteBatch.DrawString(font, bossText,
                new Vector2(400 - bs.X / 2f, 9), Color.White);
        }
    }

    private void DrawGameOver(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font)
    {
        spriteBatch.Draw(pixel, new Rectangle(0, 0, _sw, _sh), new Color(0, 0, 0, 190));

        Vector2 Center(string s) =>
            new Vector2((_sw - font.MeasureString(s).X) / 2f, 0);

        spriteBatch.DrawString(font, "GAME OVER",
            Center("GAME OVER") with { Y = _sh / 2 - 60 }, Color.Red);
        spriteBatch.DrawString(font, $"Puntuación final: {Score}",
            Center($"Puntuación final: {Score}") with { Y = _sh / 2 - 20 }, Color.White);
        spriteBatch.DrawString(font, "Presiona Enter para reiniciar",
            Center("Presiona Enter para reiniciar") with { Y = _sh / 2 + 30 }, Color.LightGray);
    }
}
