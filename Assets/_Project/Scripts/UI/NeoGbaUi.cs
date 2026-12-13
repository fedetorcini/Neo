using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Game Boy Advance style UI kit: bitmap font, 9-slice frames, icons and palette, loaded from Resources/NeoUI.
/// The art is drawn by tools/Art/generate_gba_ui.py and imported by NeoGbaUiAuthoring.
/// </summary>
public static class NeoGbaUi
{
    /// <summary>
    /// Canvas units per art pixel on a 1920x1080 reference canvas. 1080 / 6 = 180 virtual rows, so 720p,
    /// 1080p and 1440p screens all draw each art pixel as a whole number of screen pixels.
    /// </summary>
    public const float Px = 6f;
    /// <summary>Half size pixels for long secondary text (objectives, hints).</summary>
    public const float SmallPx = 3f;
    const int FontCellPixels = 11;

    public static readonly Color Ink = Hex("404048");
    public static readonly Color InkShadow = Hex("d0d0c8");
    public static readonly Color InkBlue = Hex("3858b8");
    public static readonly Color InkRed = Hex("c83830");
    public static readonly Color Paper = Hex("f8f8f8");
    public static readonly Color PaperShadow = Hex("182028");
    public static readonly Color Gold = Hex("f8d038");
    public static readonly Color GoldShadow = Hex("6a4a10");
    public static readonly Color HpGreen = Hex("58d080");
    public static readonly Color HpYellow = Hex("f8c030");
    public static readonly Color HpRed = Hex("f05038");
    public static readonly Color EnergyBlue = Hex("40b0f0");

    static Font font;
    static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

    public static Font Font
    {
        get
        {
            if (font == null) font = Resources.Load<Font>("NeoUI/NeoPixelFont");
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return font;
        }
    }

    public static Sprite Sprite(string name)
    {
        if (!sprites.TryGetValue(name, out Sprite sprite) || sprite == null)
        {
            sprite = Resources.Load<Sprite>("NeoUI/" + name);
            sprites[name] = sprite;
        }
        return sprite;
    }

    public static Color Hex(string value) => ColorUtility.TryParseHtmlString("#" + value, out Color color) ? color : Color.magenta;

    public static string Colored(string text, Color color) => "<color=#" + ColorUtility.ToHtmlStringRGB(color) + ">" + text + "</color>";

    public static RectTransform Node(string name, Transform parent, Vector2 position, Vector2 size, params System.Type[] components)
    {
        GameObject obj = new GameObject(name, components);
        RectTransform rect = obj.GetComponent<RectTransform>();
        if (rect == null) rect = obj.AddComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    /// <summary>A 9-slice frame whose border pixels are drawn at <see cref="Px"/> canvas units.</summary>
    public static Image Frame(Transform parent, string sprite, Vector2 position, Vector2 size)
    {
        Image image = Node(sprite, parent, position, size, typeof(Image)).GetComponent<Image>();
        image.sprite = Sprite(sprite);
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 1f / Px;
        image.raycastTarget = false;
        return image;
    }

    /// <summary>Repeats a pattern tile over the whole parent, e.g. menu backgrounds.</summary>
    public static Image Pattern(RectTransform parent, string sprite)
    {
        Image image = Node(sprite, parent, Vector2.zero, Vector2.zero, typeof(Image)).GetComponent<Image>();
        RectTransform rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        image.sprite = Sprite(sprite);
        image.type = Image.Type.Tiled;
        image.pixelsPerUnitMultiplier = 1f / Px;
        image.raycastTarget = false;
        return image;
    }

    public static Image Icon(Transform parent, string sprite, Vector2 position, float pixel = Px)
    {
        Sprite art = Sprite(sprite);
        Vector2 size = art != null ? art.rect.size * pixel : Vector2.one * pixel * 8f;
        Image image = Node(sprite, parent, position, size, typeof(Image)).GetComponent<Image>();
        image.sprite = art;
        image.raycastTarget = false;
        return image;
    }

    /// <summary>Text in the pixel font. <paramref name="pixel"/> is the size of one font pixel in canvas units.</summary>
    public static Text Label(Transform parent, string value, float pixel, Vector2 position, Vector2 size, Color color, Color shadow, TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        Text text = Node("Text", parent, position, size, typeof(Text)).GetComponent<Text>();
        text.font = Font;
        text.fontSize = Mathf.RoundToInt(FontCellPixels * pixel);
        text.text = value;
        text.color = color;
        text.alignment = alignment;
        text.supportRichText = true;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        if (shadow.a > 0f)
        {
            Shadow drop = text.gameObject.AddComponent<Shadow>();
            drop.effectColor = shadow;
            drop.effectDistance = new Vector2(pixel, -pixel);
            drop.useGraphicAlpha = true;
        }
        return text;
    }

    /// <summary>Health colours follow the GBA rule: green above half, yellow above a fifth, red below.</summary>
    public static Color HealthColor(float ratio) => ratio > .5f ? HpGreen : ratio > .2f ? HpYellow : HpRed;

    /// <summary>A framed bar; returns the fill so callers can resize it with <see cref="SetBar"/>.</summary>
    public static Image Bar(Transform parent, Vector2 position, float width, Color color)
    {
        Image frame = Frame(parent, "BarFrame", position, new Vector2(width, 7f * Px));
        Image fill = Node("Fill", frame.transform, Vector2.zero, Vector2.zero, typeof(Image)).GetComponent<Image>();
        RectTransform rect = fill.rectTransform;
        rect.anchorMin = new Vector2(0f, .5f);
        rect.anchorMax = new Vector2(0f, .5f);
        rect.pivot = new Vector2(0f, .5f);
        rect.anchoredPosition = new Vector2(2f * Px, 0f);
        fill.sprite = Sprite("BarFill");
        fill.color = color;
        fill.raycastTarget = false;
        SetBar(fill, 1f);
        return fill;
    }

    public static void SetBar(Image fill, float ratio)
    {
        if (fill == null) return;
        RectTransform frame = (RectTransform)fill.rectTransform.parent;
        float inner = frame.sizeDelta.x - 4f * Px;
        // Snap to whole art pixels so the bar drains one pixel at a time, like on the GBA.
        float width = Mathf.Round(inner * Mathf.Clamp01(ratio) / Px) * Px;
        if (ratio > 0f && width < Px) width = Px;
        fill.rectTransform.sizeDelta = new Vector2(width, 3f * Px);
    }
}
