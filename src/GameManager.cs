using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StellarRampage;

public enum GameState { Tutorial, Playing, GameOver }

/// <summary>
/// Central orchestrator: owns all game objects, systems and game-state logic.
/// Call Update() and Draw() once per frame from Game1.
/// </summary>
public class GameManager
{
    public GameState State { get; private set; } = GameState.Tutorial;
    public int       Score { get; private set; } = 0;

    // ── Game objects ──────────────────────────────────────────────────────────
    private PlayerShip          _player          = null!;
    private readonly List<EnemyShip>    _enemies = new();
    private readonly List<Bullet>       _bullets = new();
    private readonly List<Bomb>         _bombs   = new();
    private readonly List<EnergyPickup> _pickups = new();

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

        // Upgrade menu has highest priority — it blocks everything else
        if (_upgradeMenu.IsOpen)
        {
            _upgradeMenu.Update(gameTime);
            _prevKeys = keys;
            return;
        }

        switch (State)
        {
            case GameState.Tutorial: UpdateTutorial(gameTime, keys); break;
            case GameState.Playing:  UpdatePlaying(gameTime, keys);  break;
            case GameState.GameOver: UpdateGameOver(keys);           break;
        }

        _prevKeys = keys;
    }

    // ── Tutorial state ────────────────────────────────────────────────────────

    private void UpdateTutorial(GameTime gameTime, KeyboardState keys)
    {
        _tutorial.Update(gameTime, _bullets, _bombs);
        TickProjectiles(gameTime);

        if (_tutorial.IsComplete)
        {
            // Clear tutorial leftovers and start the actual game
            _bullets.Clear();
            _bombs.Clear();
            _enemies.Clear();
            State = GameState.Playing;
            ScreenReader.Speak("¡La batalla comienza! ¡Buena suerte!", true);
        }
    }

    // ── Playing state ─────────────────────────────────────────────────────────

    private void UpdatePlaying(GameTime gameTime, KeyboardState keys)
    {
        // — Input — — — — — — — — — — — — — — — — — — — — — — — — — — — — — —
        if (keys.IsKeyDown(Keys.Left))  _player.MoveLeft(gameTime, _sw);
        if (keys.IsKeyDown(Keys.Right)) _player.MoveRight(gameTime, _sw);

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
                ScreenReader.Speak($"Escudo en recarga: {_player.Shield.RemainingCooldown:F0} segundos.", false);
        }

        if (keys.IsKeyDown(Keys.S) && !_prevKeys.IsKeyDown(Keys.S))
        {
            _upgradeMenu.Open();
            return; // next Update will be caught by the menu guard above
        }

        if (keys.IsKeyDown(Keys.H) && !_prevKeys.IsKeyDown(Keys.H))
        {
            if (_statsDisplay.IsOpen) _statsDisplay.Close();
            else                      _statsDisplay.Open();
        }

        // — Player — — — — — — — — — — — — — — — — — — — — — — — — — — — — — —
        _player.Update(gameTime);

        // — Enemies — — — — — — — — — — — — — — — — — — — — — — — — — — — — —
        _enemies.AddRange(_waveManager.Tick(gameTime));

        foreach (var e in _enemies)
        {
            e.Update(gameTime);
            if (e.ShouldFire()) _bullets.Add(e.CreateBullet());
            if (e.IsAlive && e.CollidesWith(_player))
            {
                _player.TakeDamage(25f);
                e.Kill();
            }
        }
        _enemies.RemoveAll(e => !e.IsAlive);

        // — Projectiles — — — — — — — — — — — — — — — — — — — — — — — — — — —
        TickProjectiles(gameTime);
        ResolveBulletCollisions();
        ResolveBombCollisions();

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

        // — Game over check — — — — — — — — — — — — — — — — — — — — — — — — —
        if (!_player.Stats.IsAlive)
        {
            State = GameState.GameOver;
            ScreenReader.Speak(
                $"Has sido derrotado. Puntuación final: {Score}. Presiona Enter para reiniciar.",
                true);
        }
    }

    // ── Game-over state ───────────────────────────────────────────────────────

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
        Score = 0;
        BuildObjects();          // recreate everything fresh
        State = GameState.Playing;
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

            if (!bullet.EnemyFired)          // player's bullet → hits enemies
            {
                foreach (var enemy in _enemies)
                {
                    if (!enemy.IsAlive) continue;
                    if (!bullet.CollidesWith(enemy)) continue;

                    enemy.TakeDamage(bullet.Damage);
                    bullet.Kill();
                    if (!enemy.IsAlive) OnEnemyKilled(enemy);
                    break;
                }
            }
            else                             // enemy's bullet → hits player
            {
                if (!_player.Shield.IsActive && bullet.CollidesWith(_player))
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
                if (!enemy.IsAlive) continue;
                if (!bomb.CollidesWith(enemy)) continue;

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
        if (Rng.NextDouble() < 0.75)
            _pickups.Add(new EnergyPickup(enemy.Position, enemy.EnergyDrop));
    }

    // ── Draw ──────────────────────────────────────────────────────────────────

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font)
    {
        // World objects (always visible)
        foreach (var p in _pickups)  p.Draw(spriteBatch, pixel);
        foreach (var e in _enemies)  e.Draw(spriteBatch, pixel);
        foreach (var b in _bullets)  b.Draw(spriteBatch, pixel);
        foreach (var b in _bombs)    b.Draw(spriteBatch, pixel);
        _player.Draw(spriteBatch, pixel);

        // Tutorial overlay (draws its own text panel and dummy targets)
        if (State == GameState.Tutorial)
            _tutorial.Draw(spriteBatch, pixel, font, _sw, _sh);

        // HUD (always drawn during Tutorial and Playing)
        if (State != GameState.GameOver)
            DrawHUD(spriteBatch, pixel, font);

        // Upgrade menu overlay
        if (_upgradeMenu.IsOpen)
            _upgradeMenu.Draw(spriteBatch, pixel, font, _sw, _sh);

        // Stats overlay
        if (_statsDisplay.IsOpen)
            _statsDisplay.Draw(spriteBatch, pixel, font, _sw, _sh);

        // Game over overlay
        if (State == GameState.GameOver)
            DrawGameOver(spriteBatch, pixel, font);
    }

    private void DrawHUD(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font)
    {
        int y = _sh - 22;

        // Health bar
        float hpRatio = _player.Stats.CurrentHealth / _player.Stats.MaxHealth;
        spriteBatch.Draw(pixel, new Rectangle(8, y, 180, 14), Color.DarkRed);
        spriteBatch.Draw(pixel, new Rectangle(8, y, (int)(180 * hpRatio), 14), Color.LimeGreen);
        spriteBatch.DrawString(font, $"HP {(int)_player.Stats.CurrentHealth}/{(int)_player.Stats.MaxHealth}",
            new Vector2(10, y - 1), Color.White);

        // Ammo
        string ammo = _player.Weapon.IsReloading
            ? $"Recargando… {(int)(_player.Weapon.ReloadProgress * 100)}%"
            : $"Mun: {_player.Weapon.Ammo}/{_player.Weapon.MaxAmmo}";
        spriteBatch.DrawString(font, ammo, new Vector2(200, y), Color.Yellow);

        // Bombs
        spriteBatch.DrawString(font, $"Bombas: {_player.Stats.BombsRemaining}", new Vector2(380, y), Color.OrangeRed);

        // Score
        spriteBatch.DrawString(font, $"Pts: {Score}", new Vector2(500, y), Color.White);

        // Energy
        spriteBatch.DrawString(font, $"Energía: {_player.Stats.UpgradePoints}", new Vector2(640, y), Color.Cyan);

        // Shield indicator
        if (_player.Shield.IsActive)
            spriteBatch.DrawString(font, "ESCUDO ACTIVO", new Vector2(340, _sh - 42), Color.DeepSkyBlue);
        else if (_player.Shield.IsOnCooldown)
            spriteBatch.DrawString(font, $"Escudo: {_player.Shield.RemainingCooldown:F1}s",
                new Vector2(340, _sh - 42), Color.SlateGray);

        // Wave indicator (Playing only)
        if (State == GameState.Playing)
            spriteBatch.DrawString(font, $"Oleada {_waveManager.WaveNumber}", new Vector2(8, _sh - 42), Color.DimGray);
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
