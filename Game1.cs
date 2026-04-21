using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace StellarRampage;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch           _spriteBatch = null!;
    // 1×1 white pixel used to draw all coloured shapes
    private Texture2D  _pixel = null!;
    private SpriteFont _font  = null!;

    private GameManager    _gameManager = null!;
    private KeyboardState  _prevKeys;

    private const int ScreenWidth  = 800;
    private const int ScreenHeight = 600;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth  = ScreenWidth,
            PreferredBackBufferHeight = ScreenHeight,
        };

        Content.RootDirectory = "Content";
        IsMouseVisible        = true;
        Window.Title          = "Stellar Rampage";
    }

    protected override void Initialize()
    {
        ScreenReader.Initialize();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // 1×1 white pixel — used by every entity for primitive drawing
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });

        _font = Content.Load<SpriteFont>("Fonts/GameFont");

        _gameManager = new GameManager(ScreenWidth, ScreenHeight);
    }
    protected override void Update(GameTime gameTime)
    {
        var keys = Keyboard.GetState();
        if (keys.IsKeyDown(Keys.Escape) && !_prevKeys.IsKeyDown(Keys.Escape) && !_gameManager.IsMenuOpen)
        {
            ScreenReader.Uninitialize();
            Exit();
        }
        _prevKeys = keys;
        _gameManager.Update(gameTime);
        base.Update(gameTime);
    }
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();
        _gameManager.Draw(_spriteBatch, _pixel, _font);
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    protected override void UnloadContent()
    {
        ScreenReader.Uninitialize();
        base.UnloadContent();
    }
}
