// 261204_code
// 261204_documentation

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using QueenOfTheDarkness.Data;

namespace QueenOfTheDarkness.Scenes;

/// <summary>Makes the picture of a card's back, so that the pile of the deck can be drawn with each card at its own angle.</summary>
internal static class DeckBack
{
    /// <summary>Draws a card's back into a texture: a rounded card with an outline and an inner border.</summary>
    /// <param name="device">The graphics device.</param>
    /// <param name="style">The colours and measures of the back.</param>
    /// <param name="width">The card's width in design pixels.</param>
    /// <param name="height">The card's height in design pixels.</param>
    /// <param name="radius">The corner radius in design pixels.</param>
    /// <param name="scale">How many texture pixels each design pixel is, so the picture stays sharp when drawn larger.</param>
    /// <returns>The texture, which is <c>width * scale</c> by <c>height * scale</c> pixels.</returns>
    public static Texture2D Create(GraphicsDevice device, DeckStyle style, int width, int height, int radius, int scale)
    {
        int w = width * scale, h = height * scale;
        var pixels = new Color[w * h];
        float r = radius * scale, edge = style.EdgeWidth * scale, inset = style.Inset * scale;
        var centre = new Vector2(w / 2f, h / 2f);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                var p = new Vector2(x + .5f, y + .5f);
                // Distance to the rounded card's edge: negative inside.
                float outer = RoundedDistance(p, centre, w / 2f, h / 2f, r);
                float body = Cover(-outer);
                if (body <= 0)
                    continue;

                Color color = style.Back;
                color = Mix(color, style.Edge, Cover(outer + edge));
                float innerEdge = RoundedDistance(p, centre, w / 2f - inset, h / 2f - inset, Math.Max(1, r - inset / 2f));
                color = Mix(color, style.Pattern, Cover(scale / 2f - MathF.Abs(innerEdge)));

                // Premultiplied, as the sprite batch blends.
                pixels[y * w + x] = color * body;
            }
        }

        var texture = new Texture2D(device, w, h);
        texture.SetData(pixels);
        return texture;
    }

    /// <summary>How much of a pixel lies on the inside of an edge that is this far from its middle (one pixel wide soft edge).</summary>
    private static float Cover(float distanceInside) => Math.Clamp(distanceInside + .5f, 0, 1);

    private static Color Mix(Color under, Color over, float amount) =>
        Color.Lerp(under, new Color(over.R, over.G, over.B, (byte)255), amount * over.A / 255f);

    /// <summary>The signed distance from a point to a rounded rectangle centred on a point: negative inside.</summary>
    private static float RoundedDistance(Vector2 p, Vector2 centre, float halfWidth, float halfHeight, float radius)
    {
        Vector2 q = new(MathF.Abs(p.X - centre.X) - (halfWidth - radius), MathF.Abs(p.Y - centre.Y) - (halfHeight - radius));
        return Vector2.Max(q, Vector2.Zero).Length() + MathF.Min(MathF.Max(q.X, q.Y), 0) - radius;
    }
}
