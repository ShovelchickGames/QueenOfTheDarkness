// 261203_code
// 261203_documentation

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using QueenOfTheDarkness.Data;

namespace QueenOfTheDarkness.Scenes;

/// <summary>
/// The game title, its lines of words, each centred above the next, with a sound as it appears. The Play button follows
/// after a pause, or at once on a click.
/// </summary>
internal sealed class TitleScene : IScene
{
    private readonly GraphicsDevice _device;
    private readonly Func<IScene> _next;
    private readonly TitleSettings _settings;
    private readonly SpriteBatch _sprites;
    // The words are trimmed to their letters and drawn at their relative sizes
    // (see Game/TitleScreen/TitleScreenArt.json), so one scale applies to all of them.
    private readonly Texture2D[] _words;
    private readonly Texture2D _playButton;
    private readonly SoundEffect? _appearanceSound;
    private bool _hasDrawnTitle;
    private TimeSpan _time;

    /// <summary>Loads the title screen.</summary>
    /// <param name="device">The graphics device to draw with.</param>
    /// <param name="data">The loader for the AppData files.</param>
    /// <param name="next">Makes the screen that Play leads to.</param>
    public TitleScene(GraphicsDevice device, GameData data, Func<IScene> next)
    {
        _device = device;
        _next = next;
        _settings = data.Load<TitleSettings>("Game/TitleScreen/TitleScreen.json");
        _sprites = new SpriteBatch(device);
        _words = [.. _settings.WordImages.Select(image => data.LoadTexture(device, image))];
        _playButton = data.LoadTexture(device, _settings.PlayButton.Image);
        if (_settings.AppearanceSound is { } sound)
            _appearanceSound = data.LoadSound(sound);
    }

    /// <inheritdoc/>
    public IScene Update(TimeSpan elapsed, SceneInput input)
    {
        _time += elapsed;
        if (input.Clicked)
        {
            // An early click only brings up the button; it takes another to press it.
            if (!ButtonShown)
                _time = TimeSpan.FromSeconds(_settings.PlayButton.DelaySeconds);
            else if (Arrange().Button.Contains(input.Pointer))
                return _next();
        }

        return this;
    }

    /// <summary>True once the Play button has appeared.</summary>
    private bool ButtonShown => _time >= TimeSpan.FromSeconds(_settings.PlayButton.DelaySeconds);

    // Where the title and the button go in the current window.
    /// <summary>Works out where the title and the button go in the current window.</summary>
    /// <returns>The title's scale, top and word gap, and the button's area.</returns>
    private (float Scale, float Top, float Gap, Rectangle Button) Arrange()
    {
        Viewport view = _device.Viewport;
        float gap = (float)_words.Average(word => word.Height) * _settings.WordGapFraction;
        float blockHeight = _words.Sum(word => word.Height) + gap * (_words.Length - 1);
        // The height limit only takes effect in a window much wider than 16:9.
        float scale = Math.Min(view.Width * _settings.WidestWordWidthFraction / _words.Max(word => word.Width),
            view.Height * _settings.MaxHeightFraction / blockHeight);
        float top = (view.Height - blockHeight * scale) / 2;

        PlayButtonSettings button = _settings.PlayButton;
        float titleBottom = top + blockHeight * scale;
        float space = view.Height - titleBottom;
        float height = Math.Min(view.Height * button.HeightFraction, space * button.MaxSpaceFraction);
        float width = height * _playButton.Width / _playButton.Height;
        var bounds = new Rectangle((int)((view.Width - width) / 2), (int)(titleBottom + (space - height) / 2),
            (int)width, (int)height);
        return (scale, top, gap, bounds);
    }

    /// <inheritdoc/>
    public void Draw()
    {
        Viewport view = _device.Viewport;
        (float scale, float top, float gap, Rectangle button) = Arrange();

        _device.Clear(_settings.BackgroundColor);
        _sprites.Begin(samplerState: SamplerState.LinearClamp);
        float y = top;
        foreach (Texture2D word in _words)
        {
            DrawCentred(word, y, scale);
            y += (word.Height + gap) * scale;
        }

        if (ButtonShown)
            DrawCentred(_playButton, button.Y, (float)button.Height / _playButton.Height);

        _sprites.End();

        if (!_hasDrawnTitle)
        {
            _hasDrawnTitle = true;
            _appearanceSound?.Play();
        }

        void DrawCentred(Texture2D image, float y, float imageScale) => _sprites.Draw(image,
            new Vector2((view.Width - image.Width * imageScale) / 2, y), null, Color.White, 0,
            Vector2.Zero, imageScale, SpriteEffects.None, 0);
    }

    // The textures and sound belong to GameData.
    /// <inheritdoc/>
    public void Dispose() => _sprites.Dispose();
}
