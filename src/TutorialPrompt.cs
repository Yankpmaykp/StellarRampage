using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StellarRampage;

public class TutorialPrompt
{
    private bool          _selectedYes = true;
    private KeyboardState _prevKeys;
    private MouseState    _prevMouse;

    /// <summary>null = pending, true = yes (tutorial), false = no (skip).</summary>
    public bool? Answer { get; private set; }

    public TutorialPrompt()
    {
        ScreenReader.Speak(
            "Bienvenido a Stellar Rampage. " +
            "¿Quieres hacer el tutorial? " +
            "Presiona flecha derecha para Sí o flecha izquierda para No, luego Enter para confirmar. " +
            "También puedes usar el ratón.",
            true);
    }

    private static (Rectangle yes, Rectangle no) GetButtonRects()
    {
        const int bw = 120, bh = 50, cy = 320;
        return (
            new Rectangle(800 / 2 - bw - 20, cy, bw, bh),
            new Rectangle(800 / 2 + 20,      cy, bw, bh)
        );
    }

    public void Update()
    {
        var keys  = Keyboard.GetState();
        var mouse = Mouse.GetState();

        if (keys.IsKeyDown(Keys.Right) && !_prevKeys.IsKeyDown(Keys.Right))
        {
            _selectedYes = true;
            ScreenReader.Speak("Sí.", false);
        }
        if (keys.IsKeyDown(Keys.Left) && !_prevKeys.IsKeyDown(Keys.Left))
        {
            _selectedYes = false;
            ScreenReader.Speak("No.", false);
        }
        if (keys.IsKeyDown(Keys.Enter) && !_prevKeys.IsKeyDown(Keys.Enter))
            Answer = _selectedYes;

        var (yesRect, noRect) = GetButtonRects();
        bool overYes = yesRect.Contains(mouse.X, mouse.Y);
        bool overNo  = noRect.Contains(mouse.X, mouse.Y);

        if (overYes && !_selectedYes) { _selectedYes = true;  ScreenReader.Speak("Sí.", false); }
        if (overNo  &&  _selectedYes) { _selectedYes = false; ScreenReader.Speak("No.", false); }

        bool clicked = mouse.LeftButton == ButtonState.Pressed &&
                       _prevMouse.LeftButton == ButtonState.Released;
        if (clicked && overYes) Answer = true;
        if (clicked && overNo)  Answer = false;

        _prevKeys  = keys;
        _prevMouse = mouse;
    }

    public void Draw(SpriteBatch sb, Texture2D pixel, SpriteFont font, int sw, int sh)
    {
        sb.Draw(pixel, new Rectangle(0, 0, sw, sh), new Color(0, 0, 20, 245));

        string title = "STELLAR RAMPAGE";
        Vector2 ts = font.MeasureString(title);
        sb.DrawString(font, title, new Vector2((sw - ts.X) / 2f, 180), Color.Cyan);

        string question = "¿Quieres hacer el tutorial?";
        Vector2 qs = font.MeasureString(question);
        sb.DrawString(font, question, new Vector2((sw - qs.X) / 2f, 258), Color.White);

        var (yesRect, noRect) = GetButtonRects();
        DrawButton(sb, pixel, font, yesRect, "Sí",  _selectedYes);
        DrawButton(sb, pixel, font, noRect,  "No",  !_selectedYes);

        string hint = "←  No  |  Sí  →  |  Enter: confirmar";
        Vector2 hs = font.MeasureString(hint);
        sb.DrawString(font, hint, new Vector2((sw - hs.X) / 2f, 400), Color.DarkGray);
    }

    private static void DrawButton(SpriteBatch sb, Texture2D px, SpriteFont font,
        Rectangle r, string label, bool selected)
    {
        Color bg   = selected ? Color.Cyan    : new Color(30, 30, 60);
        Color fg   = selected ? Color.Black   : Color.White;
        Color bord = selected ? Color.White   : Color.SlateGray;

        sb.Draw(px, r, bg);
        sb.Draw(px, new Rectangle(r.X,         r.Y,          r.Width, 2),  bord);
        sb.Draw(px, new Rectangle(r.X,         r.Bottom - 2, r.Width, 2),  bord);
        sb.Draw(px, new Rectangle(r.X,         r.Y,          2, r.Height), bord);
        sb.Draw(px, new Rectangle(r.Right - 2, r.Y,          2, r.Height), bord);

        Vector2 ls = font.MeasureString(label);
        sb.DrawString(font, label,
            new Vector2(r.X + (r.Width - ls.X) / 2f, r.Y + (r.Height - ls.Y) / 2f), fg);
    }
}
