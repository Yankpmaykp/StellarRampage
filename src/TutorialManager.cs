using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StellarRampage;

public enum TutorialStep
{
    Welcome              = 0,
    MoveLeft             = 1,
    MoveRight            = 2,
    Shoot                = 3,
    Reload               = 4,
    Shield               = 5,
    Bomb                 = 6,
    UpgradeIntro         = 7,
    StatsIntro           = 8,
    DifficultyExplanation= 9,
    Complete             = 10,
}

/// <summary>
/// Interactive tutorial state machine.
/// Each step displays instructional text (also spoken via SRAL) and blocks
/// progression until the player performs the required action.
/// </summary>
public class TutorialManager
{
    public TutorialStep CurrentStep { get; private set; } = TutorialStep.Welcome;
    public bool IsComplete => CurrentStep == TutorialStep.Complete;

    public string MainText { get; private set; } = "";
    public string SubText  { get; private set; } = "";

    private bool  _stepInitialized = false;
    private float _stepTimer       = 0f;

    // Per-step flags
    private bool _hasMovedLeft     = false;
    private bool _hasMovedRight    = false;
    private bool _upgradeMenuOpened = false;
    private bool _statsViewed       = false;

    // Dummy targets for the shooting step
    private readonly List<EnemyShip> _dummyTargets = new();

    private readonly PlayerShip    _player;
    private readonly UpgradeMenu   _upgradeMenu;
    private readonly StatsDisplay  _statsDisplay;

    private KeyboardState _prevKeys;

    public TutorialManager(PlayerShip player, UpgradeMenu upgradeMenu, StatsDisplay statsDisplay)
    {
        _player       = player;
        _upgradeMenu  = upgradeMenu;
        _statsDisplay = statsDisplay;
    }

    public void Update(GameTime gameTime, List<Bullet> bullets, List<Bomb> bombs)
    {
        if (IsComplete) return;

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _stepTimer += dt;

        if (!_stepInitialized)
        {
            InitStep();
            _stepInitialized = true;
        }

        var keys = Keyboard.GetState();

        // Movement is allowed at all steps (except Welcome)
        if (CurrentStep > TutorialStep.Welcome)
        {
            if (keys.IsKeyDown(Keys.Left))  _player.MoveLeft(gameTime, 800);
            if (keys.IsKeyDown(Keys.Right)) _player.MoveRight(gameTime, 800);
        }

        HandleStep(gameTime, keys, bullets, bombs);

        _player.Update(gameTime);

        // Dummy enemy updates
        foreach (var t in _dummyTargets) t.Update(gameTime);
        _dummyTargets.RemoveAll(t => !t.IsAlive);

        _prevKeys = keys;
    }

    private void HandleStep(GameTime gameTime, KeyboardState keys, List<Bullet> bullets, List<Bomb> bombs)
    {
        switch (CurrentStep)
        {
            // ── Welcome: auto-advance after a few seconds ──────────────────────
            case TutorialStep.Welcome:
                if (_stepTimer >= 4.5f) Advance();
                break;

            // ── Move Left: wait for left arrow ─────────────────────────────────
            case TutorialStep.MoveLeft:
                if (keys.IsKeyDown(Keys.Left)) _hasMovedLeft = true;
                if (_hasMovedLeft && !keys.IsKeyDown(Keys.Left)) Advance();
                break;

            // ── Move Right: wait for right arrow ───────────────────────────────
            case TutorialStep.MoveRight:
                if (keys.IsKeyDown(Keys.Right)) _hasMovedRight = true;
                if (_hasMovedRight && !keys.IsKeyDown(Keys.Right)) Advance();
                break;

            // ── Shoot: wait for Space ──────────────────────────────────────────
            case TutorialStep.Shoot:
                if (keys.IsKeyDown(Keys.Space) && !_prevKeys.IsKeyDown(Keys.Space))
                {
                    var b = _player.TryShoot();
                    if (b != null) { bullets.Add(b); Advance(); }
                }
                break;

            // ── Reload: wait for Down arrow ────────────────────────────────────
            case TutorialStep.Reload:
                if (keys.IsKeyDown(Keys.Down) && !_prevKeys.IsKeyDown(Keys.Down))
                {
                    // Force reload so the animation always plays
                    _player.Weapon.ForceReload();
                    Advance();
                }
                break;

            // ── Shield: wait for Up arrow ──────────────────────────────────────
            case TutorialStep.Shield:
                if (keys.IsKeyDown(Keys.Up) && !_prevKeys.IsKeyDown(Keys.Up))
                {
                    _player.TryActivateShield();
                    Advance();
                }
                break;

            // ── Bomb: wait for Shift + Space ───────────────────────────────────
            case TutorialStep.Bomb:
            {
                bool shift = keys.IsKeyDown(Keys.LeftShift) || keys.IsKeyDown(Keys.RightShift);
                if (shift && keys.IsKeyDown(Keys.Space) && !_prevKeys.IsKeyDown(Keys.Space))
                {
                    // Give a free bomb if the player is out
                    if (_player.Stats.BombsRemaining == 0) _player.Stats.BombsRemaining = 1;
                    var bomb = _player.TryLaunchBomb();
                    if (bomb != null) { bombs.Add(bomb); Advance(); }
                }
                break;
            }

            // ── Upgrade Menu: wait for S, then for Escape to close ─────────────
            case TutorialStep.UpgradeIntro:
                if (_upgradeMenuOpened)
                {
                    // Once the menu has been opened and is now closed, move on
                    if (!_upgradeMenu.IsOpen) Advance();
                }
                else if (keys.IsKeyDown(Keys.S) && !_prevKeys.IsKeyDown(Keys.S))
                {
                    _upgradeMenu.Open();
                    _upgradeMenuOpened = true;
                }
                break;

            // ── Stats: wait for H to open then H again to close ────────────────
            case TutorialStep.StatsIntro:
                if (_statsViewed)
                {
                    if (keys.IsKeyDown(Keys.H) && !_prevKeys.IsKeyDown(Keys.H))
                    {
                        _statsDisplay.Close();
                        Advance();
                    }
                }
                else if (keys.IsKeyDown(Keys.H) && !_prevKeys.IsKeyDown(Keys.H))
                {
                    _statsDisplay.Open();
                    _statsViewed = true;
                }
                break;

            // ── Difficulty explanation: auto-advance ───────────────────────────
            case TutorialStep.DifficultyExplanation:
                if (_stepTimer >= 6f) Advance();
                break;
        }
    }

    private void InitStep()
    {
        _stepTimer = 0f;

        switch (CurrentStep)
        {
            case TutorialStep.Welcome:
                MainText = "¡Bienvenido a Stellar Rampage!";
                SubText  = "Defiende el espacio de la invasión enemiga. Sigue este tutorial interactivo para aprender los controles.";
                Speak(MainText + " " + SubText);
                break;

            case TutorialStep.MoveLeft:
                MainText = "Presiona la flecha IZQUIERDA para mover tu nave.";
                SubText  = "Las flechas izquierda y derecha desplazan tu nave en la pantalla. Esto también determina la posición desde donde disparas.";
                Speak("Paso 1: Movimiento. " + MainText + " " + SubText);
                break;

            case TutorialStep.MoveRight:
                MainText = "¡Bien! Ahora presiona la flecha DERECHA.";
                SubText  = "Mueve tu nave a la derecha para completar este paso.";
                Speak(MainText + " " + SubText);
                break;

            case TutorialStep.Shoot:
                MainText = "Presiona ESPACIO para disparar.";
                SubText  = "Posiciona tu nave debajo de los enemigos y dispara. Aparecerá un enemigo de práctica.";
                Speak("Paso 2: Disparo. " + MainText + " " + SubText);
                // Spawn a slow practice target
                _dummyTargets.Add(new EnemyShip(new Vector2(400, 180), EnemyType.Basic, 0.05f));
                break;

            case TutorialStep.Reload:
                MainText = "Presiona la flecha ABAJO para recargar el arma.";
                SubText  = "Cuando te quedes sin munición o quieras recargar antes, presiona Abajo. La recarga dura unos segundos.";
                Speak("Paso 3: Recarga. " + MainText + " " + SubText);
                break;

            case TutorialStep.Shield:
                MainText = "Presiona la flecha ARRIBA para activar el escudo.";
                SubText  = "El escudo absorbe todo el daño durante varios segundos. Tiene un tiempo de recarga antes de poder usarlo de nuevo.";
                Speak("Paso 4: Escudo. " + MainText + " " + SubText);
                break;

            case TutorialStep.Bomb:
                MainText = "Mantén SHIFT y presiona ESPACIO para lanzar una bomba.";
                SubText  = "La bomba explota al contactar con un enemigo y causa gran daño en área. Tienes pocas, úsalas estratégicamente.";
                Speak("Paso 5: Bomba. " + MainText + " " + SubText);
                break;

            case TutorialStep.UpgradeIntro:
                MainText = "Presiona S para abrir el menú de mejoras.";
                SubText  =
                    "Con la energía que recolectas de enemigos eliminados y bonuses, mejoras tu nave. " +
                    "Disponibles: Defensa (reduce daño recibido), Resistencia (más vida máxima), " +
                    "Velocidad de disparo y Daño de balas. " +
                    "Navega con flechas, mejora con Enter, cierra con Escape.";
                Speak("Paso 6: Mejoras. " + MainText + " " + SubText);
                break;

            case TutorialStep.StatsIntro:
                MainText = "Presiona H para ver las estadísticas de tu nave.";
                SubText  = "Consulta en cualquier momento tu vida, defensa, daño, munición y energía acumulada. Presiona H de nuevo para cerrar.";
                Speak("Paso 7: Estadísticas. " + MainText + " " + SubText);
                break;

            case TutorialStep.DifficultyExplanation:
                MainText = "¡Una última advertencia!";
                SubText  =
                    "Cuanto más tiempo dures, más difícil se vuelve el juego. " +
                    "Los enemigos serán más rápidos, más resistentes y aparecerán en mayor número. " +
                    "Recoge la energía que sueltan para mejorar tu nave y aguantar más. ¡Buena suerte!";
                Speak(MainText + " " + SubText + " El tutorial ha terminado. ¡Que comience la batalla!");
                break;

            case TutorialStep.Complete:
                MainText = "";
                SubText  = "";
                _dummyTargets.Clear();
                break;
        }
    }

    private void Advance()
    {
        CurrentStep       = (TutorialStep)((int)CurrentStep + 1);
        _stepInitialized  = false;
    }

    private static void Speak(string text) => ScreenReader.Speak(text, true);

    // ── Drawing ──────────────────────────────────────────────────────────────

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font, int sw, int sh)
    {
        if (IsComplete) return;

        // Instruction panel at the top
        const int panelH = 130;
        spriteBatch.Draw(pixel, new Rectangle(0, 0, sw, panelH), new Color(0, 0, 0, 210));
        spriteBatch.Draw(pixel, new Rectangle(0, panelH, sw, 2), Color.Cyan);

        // Step counter
        string stepLabel = $"Paso {(int)CurrentStep} / {(int)TutorialStep.Complete}";
        spriteBatch.DrawString(font, stepLabel, new Vector2(sw - 145, 8), Color.DarkGray);

        // Main instruction
        DrawWrapped(spriteBatch, font, MainText, new Vector2(12, 10), Color.Cyan, sw - 160);

        // Sub-text (smaller, lighter)
        DrawWrapped(spriteBatch, font, SubText, new Vector2(12, 46), Color.LightGray, sw - 24);

        // Reload progress bar during Reload step
        if (CurrentStep == TutorialStep.Reload && _player.Weapon.IsReloading)
        {
            float progress = _player.Weapon.ReloadProgress;
            spriteBatch.Draw(pixel, new Rectangle(10, panelH - 14, sw - 20, 8), Color.DarkSlateGray);
            spriteBatch.Draw(pixel, new Rectangle(10, panelH - 14, (int)((sw - 20) * progress), 8), Color.Orange);
            spriteBatch.DrawString(font, "Recargando…", new Vector2(12, panelH - 30), Color.Orange);
        }

        // Dummy targets
        foreach (var t in _dummyTargets) t.Draw(spriteBatch, pixel);
    }

    private static void DrawWrapped(SpriteBatch sb, SpriteFont font, string text, Vector2 pos, Color color, int maxW)
    {
        if (string.IsNullOrEmpty(text)) return;

        string[] words   = text.Split(' ');
        string   line    = "";
        float    y       = pos.Y;
        float    lineH   = font.LineSpacing + 1f;

        foreach (string word in words)
        {
            string test = line.Length == 0 ? word : line + " " + word;
            if (font.MeasureString(test).X > maxW && line.Length > 0)
            {
                sb.DrawString(font, line, new Vector2(pos.X, y), color);
                line = word;
                y   += lineH;
            }
            else line = test;
        }

        if (line.Length > 0) sb.DrawString(font, line, new Vector2(pos.X, y), color);
    }
}
