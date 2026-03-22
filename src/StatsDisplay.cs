using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StellarRampage;

/// <summary>
/// HUD overlay showing the full ship statistics. Toggled with the H key.
/// Opening it automatically reads all stats aloud via the screen reader.
/// </summary>
public class StatsDisplay
{
    private readonly ShipStats _stats;
    private bool _isOpen = false;

    public bool IsOpen => _isOpen;

    public StatsDisplay(ShipStats stats) => _stats = stats;

    public void Open()
    {
        _isOpen = true;
        SpeakStats();
    }

    public void Close()
    {
        _isOpen = false;
        ScreenReader.Speak("Estadísticas cerradas.", true);
    }

    private void SpeakStats()
    {
        string text =
            "Estadísticas de la nave. " +
            $"Vida: {(int)_stats.CurrentHealth} de {(int)_stats.MaxHealth}. " +
            $"Defensa: {(int)(_stats.Defense * 100)} por ciento. " +
            $"Daño por bala: {_stats.WeaponDamage}. " +
            $"Disparos por segundo: {_stats.FireRate:F1}. " +
            $"Munición: {_stats.CurrentAmmo} de {_stats.MaxAmmo}. " +
            $"Bombas: {_stats.BombsRemaining} de {_stats.MaxBombs}. " +
            $"Escudo: {(_stats.ShieldActive ? "activo" : "listo")}. " +
            $"Energía acumulada: {_stats.UpgradePoints}. " +
            "Presiona H para cerrar.";

        ScreenReader.Speak(text, true);
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font, int sw, int sh)
    {
        if (!_isOpen) return;

        int pw = 320, ph = 290;
        int px = sw - pw - 10, py = 10;

        spriteBatch.Draw(pixel, new Rectangle(px, py, pw, ph), new Color(0, 0, 0, 210));
        DrawBorder(spriteBatch, pixel, px, py, pw, ph, Color.LimeGreen);

        spriteBatch.DrawString(font, "ESTADÍSTICAS", new Vector2(px + 14, py + 10), Color.LimeGreen);

        int y = py + 38;
        const int lineH = 27;

        void Row(string label, string value, Color vc)
        {
            spriteBatch.DrawString(font, label, new Vector2(px + 14, y), Color.LightGray);
            spriteBatch.DrawString(font, value, new Vector2(px + 200, y), vc);
            y += lineH;
        }

        Row("Vida:",          $"{(int)_stats.CurrentHealth}/{(int)_stats.MaxHealth}", Color.LimeGreen);
        Row("Defensa:",       $"{(int)(_stats.Defense * 100)}%",  Color.Cyan);
        Row("Daño:",          $"{_stats.WeaponDamage}",           Color.Yellow);
        Row("Vel. disparo:",  $"{_stats.FireRate:F1}/s",          Color.Orange);
        Row("Munición:",      $"{_stats.CurrentAmmo}/{_stats.MaxAmmo}", Color.White);
        Row("Bombas:",        $"{_stats.BombsRemaining}/{_stats.MaxBombs}", Color.OrangeRed);
        Row("Escudo:",        _stats.ShieldActive ? "ACTIVO" : "Listo",
                              _stats.ShieldActive ? Color.DeepSkyBlue : Color.Gray);
        Row("Energía:",       $"{_stats.UpgradePoints}",          Color.Gold);

        spriteBatch.DrawString(font, "H: cerrar", new Vector2(px + 14, y + 4), Color.DarkGray);
    }

    private static void DrawBorder(SpriteBatch sb, Texture2D px, int x, int y, int w, int h, Color c)
    {
        sb.Draw(px, new Rectangle(x,         y,         w, 2), c);
        sb.Draw(px, new Rectangle(x,         y + h - 2, w, 2), c);
        sb.Draw(px, new Rectangle(x,         y, 2,         h), c);
        sb.Draw(px, new Rectangle(x + w - 2, y, 2,         h), c);
    }
}
