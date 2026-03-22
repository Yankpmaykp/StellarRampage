using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StellarRampage;

/// <summary>
/// Overlay menu opened with the S key during gameplay.
/// Navigate with arrow keys, purchase with Enter, close with Escape.
/// All actions are announced via the screen reader.
/// </summary>
public class UpgradeMenu
{
    private const int UpgradeCount = 4;

    private readonly UpgradeSystem _system;
    private bool         _isOpen        = false;
    private int          _selectedIndex = 0;
    private KeyboardState _prevKeys;

    public bool IsOpen => _isOpen;

    public UpgradeMenu(UpgradeSystem system) => _system = system;

    public void Open()
    {
        _isOpen        = true;
        _selectedIndex = 0;
        ScreenReader.Speak(
            "Menú de mejoras abierto. " +
            $"Energía disponible: {_system.TotalEnergy}. " +
            "Usa flechas arriba y abajo para navegar, Enter para mejorar, Escape para cerrar.",
            true);
        AnnounceSelected();
    }

    public void Close()
    {
        _isOpen = false;
        ScreenReader.Speak("Menú de mejoras cerrado.", true);
    }

    public void Update(GameTime gameTime)
    {
        if (!_isOpen) return;

        var keys = Keyboard.GetState();

        if (keys.IsKeyDown(Keys.Up) && !_prevKeys.IsKeyDown(Keys.Up))
        {
            _selectedIndex = (_selectedIndex - 1 + UpgradeCount) % UpgradeCount;
            AnnounceSelected();
        }

        if (keys.IsKeyDown(Keys.Down) && !_prevKeys.IsKeyDown(Keys.Down))
        {
            _selectedIndex = (_selectedIndex + 1) % UpgradeCount;
            AnnounceSelected();
        }

        if (keys.IsKeyDown(Keys.Enter) && !_prevKeys.IsKeyDown(Keys.Enter))
            TryPurchase();

        if (keys.IsKeyDown(Keys.Escape) && !_prevKeys.IsKeyDown(Keys.Escape))
            Close();

        _prevKeys = keys;
    }

    private void AnnounceSelected()
    {
        var  type    = (UpgradeType)_selectedIndex;
        int  level   = _system.GetLevel(type);
        int  cost    = _system.GetCost(type);
        bool canBuy  = _system.CanUpgrade(type);
        string avail = canBuy ? "Disponible para mejorar." : "Energía insuficiente.";

        ScreenReader.Speak(
            $"{_system.GetName(type)}. Nivel {level}. " +
            $"{_system.GetDescription(type)}. " +
            $"Costo: {cost} energía. {avail}",
            true);
    }

    private void TryPurchase()
    {
        var type = (UpgradeType)_selectedIndex;
        if (_system.TryUpgrade(type))
            ScreenReader.Speak($"{_system.GetName(type)} mejorada a nivel {_system.GetLevel(type)}.", true);
        else
            ScreenReader.Speak("No tienes suficiente energía.", true);
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font, int sw, int sh)
    {
        if (!_isOpen) return;

        // Dark overlay
        spriteBatch.Draw(pixel, new Rectangle(0, 0, sw, sh), new Color(0, 0, 0, 190));

        // Panel
        int pw = 520, ph = 420;
        int px = (sw - pw) / 2, py = (sh - ph) / 2;
        spriteBatch.Draw(pixel, new Rectangle(px, py, pw, ph), new Color(15, 15, 40, 245));
        DrawBorder(spriteBatch, pixel, px, py, pw, ph, Color.Cyan);

        spriteBatch.DrawString(font, "MEJORAS DE NAVE",        new Vector2(px + 18, py + 12), Color.Cyan);
        spriteBatch.DrawString(font, $"Energía: {_system.TotalEnergy}", new Vector2(px + 18, py + 36), Color.Yellow);

        for (int i = 0; i < UpgradeCount; i++)
        {
            var  type    = (UpgradeType)i;
            int  ry      = py + 70 + i * 78;
            bool sel     = i == _selectedIndex;
            bool canBuy  = _system.CanUpgrade(type);
            int  level   = _system.GetLevel(type);
            int  cost    = _system.GetCost(type);

            var rowBg = sel ? new Color(50, 50, 110, 210) : new Color(25, 25, 55, 160);
            spriteBatch.Draw(pixel, new Rectangle(px + 8, ry, pw - 16, 72), rowBg);

            if (sel) DrawBorder(spriteBatch, pixel, px + 8, ry, pw - 16, 72, Color.Cyan);

            Color nc = sel ? Color.White : Color.LightGray;
            Color cc = canBuy ? Color.LimeGreen : Color.IndianRed;

            spriteBatch.DrawString(font, $"{_system.GetName(type)}  (Nv. {level})", new Vector2(px + 18, ry + 6),  nc);
            spriteBatch.DrawString(font, _system.GetDescription(type),               new Vector2(px + 18, ry + 28), Color.Gray);
            spriteBatch.DrawString(font, cost == int.MaxValue ? "MAX" : $"Costo: {cost}", new Vector2(px + 18, ry + 50), cc);
        }

        spriteBatch.DrawString(font, "↑↓: navegar  |  Enter: mejorar  |  Escape: cerrar",
            new Vector2(px + 14, py + ph - 22), Color.DarkGray);
    }

    private static void DrawBorder(SpriteBatch sb, Texture2D px, int x, int y, int w, int h, Color c)
    {
        sb.Draw(px, new Rectangle(x,         y,         w, 2), c);
        sb.Draw(px, new Rectangle(x,         y + h - 2, w, 2), c);
        sb.Draw(px, new Rectangle(x,         y, 2,         h), c);
        sb.Draw(px, new Rectangle(x + w - 2, y, 2,         h), c);
    }
}
