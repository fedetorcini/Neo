using UnityEngine;
using UnityEngine.UI;

/// <summary>Tiny UI animations in whole art pixels, running on unscaled time so they work while the game is paused.</summary>
public sealed class NeoGbaMotion : MonoBehaviour
{
    public enum Kind { Bob, Blink, Flipbook }

    public Kind kind;
    public float speed = 3f;
    public Sprite[] frames;

    RectTransform rect;
    Graphic graphic;
    Vector2 origin;

    void Awake()
    {
        rect = (RectTransform)transform;
        graphic = GetComponent<Graphic>();
    }

    void Start() => origin = rect.anchoredPosition;

    void Update()
    {
        int step = Mathf.FloorToInt(Time.unscaledTime * speed);
        bool phase = step % 2 == 1;
        if (kind == Kind.Bob) rect.anchoredPosition = origin + (phase ? Vector2.down * NeoGbaUi.Px : Vector2.zero);
        else if (kind == Kind.Blink && graphic != null) graphic.enabled = !phase;
        else if (kind == Kind.Flipbook && graphic is Image image && frames != null && frames.Length > 0)
            image.sprite = frames[step % frames.Length];
    }
}
