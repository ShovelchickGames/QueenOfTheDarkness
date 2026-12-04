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
    // (see Game/TitleScreen/TitleScreenArt.json), with a separate scale for the header.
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
    private (float HeaderScale, float HeaderTop, float HeaderGap, float TitleScale, float TitleTop,
        float TitleGap, Rectangle Button) Arrange()
    {
        Viewport view = _device.Viewport;
        int headerCount = Math.Clamp(_settings.HeaderWordCount, 0, _words.Length);
        Texture2D[] header = _words[..headerCount];
        Texture2D[] title = _words[headerCount..];
        float headerScale = 1, headerTop = 0, headerGap = 0, titleScale = 1, titleTop = 0, titleGap = 0;
        if (header.Length > 0)
        {
            headerGap = (float)header.Average(word => word.Height) * _settings.WordGapFraction;
            float headerHeight = header.Sum(word => word.Height) + headerGap * (header.Length - 1);
            headerScale = Math.Min(view.Width * _settings.HeaderWidthFraction / header.Max(word => word.Width),
                view.Height * _settings.HeaderMaxHeightFraction / headerHeight);
            headerTop = view.Height * _settings.HeaderTopFraction;
        }

        if (title.Length > 0)
        {
            titleGap = (float)title.Average(word => word.Height) * _settings.WordGapFraction;
            float titleHeight = title.Sum(word => word.Height) + titleGap * (title.Length - 1);
            float titleAreaTop = 0;
            if (header.Length > 0)
            {
                titleAreaTop = headerTop + header.Sum(word => word.Height) * headerScale
                    + headerGap * (header.Length - 1) * headerScale
                    + view.Height * _settings.HeaderTitleGapFraction;
            }
            float titleAreaHeight = Math.Max(0, view.Height - titleAreaTop);
            titleScale = Math.Min(view.Width * _settings.WidestWordWidthFraction / title.Max(word => word.Width),
                titleAreaHeight * _settings.MaxHeightFraction / titleHeight);
            // Centred in the window, but never up into the header.
            titleTop = Math.Max(titleAreaTop, (view.Height - titleHeight * titleScale) / 2);
        }

        PlayButtonSettings button = _settings.PlayButton;
        float titleBottom = titleTop + (title.Sum(word => word.Height) + titleGap * Math.Max(0, title.Length - 1)) * titleScale;
        float space = view.Height - titleBottom;
        float height = Math.Min(view.Height * button.HeightFraction, space * button.MaxSpaceFraction);
        float width = height * _playButton.Width / _playButton.Height;
        var bounds = new Rectangle((int)((view.Width - width) / 2), (int)(titleBottom + (space - height) / 2),
            (int)width, (int)height);
        return (headerScale, headerTop, headerGap, titleScale, titleTop, titleGap, bounds);
    }

    /// <inheritdoc/>
    public void Draw()
    {
        Viewport view = _device.Viewport;
        (float headerScale, float headerTop, float headerGap, float titleScale, float titleTop,
            float titleGap, Rectangle button) = Arrange();

        _device.Clear(_settings.BackgroundColor);
        _sprites.Begin(samplerState: SamplerState.LinearClamp);
        DrawLines(_words[..Math.Clamp(_settings.HeaderWordCount, 0, _words.Length)], headerTop, headerGap, headerScale);
        DrawLines(_words[Math.Clamp(_settings.HeaderWordCount, 0, _words.Length)..], titleTop, titleGap, titleScale);

        if (ButtonShown)
            DrawCentred(_playButton, button.Y, (float)button.Height / _playButton.Height);

        _sprites.End();

        if (!_hasDrawnTitle)
        {
            _hasDrawnTitle = true;
            _appearanceSound?.Play();
        }

        void DrawLines(Texture2D[] lines, float top, float gap, float imageScale)
        {
            float y = top;
            foreach (Texture2D word in lines)
            {
                DrawCentred(word, y, imageScale);
                y += (word.Height + gap) * imageScale;
            }
        }

        void DrawCentred(Texture2D image, float y, float imageScale) => _sprites.Draw(image,
            new Vector2((view.Width - image.Width * imageScale) / 2, y), null, Color.White, 0,
            Vector2.Zero, imageScale, SpriteEffects.None, 0);
    }

    // The textures and sound belong to GameData.
    /// <inheritdoc/>
    public void Dispose() => _sprites.Dispose();
}
