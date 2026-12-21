using UnityEngine;
using UnityEngine.UI;

internal sealed class MenuSnowfall : MonoBehaviour
{
    private const int FlakeCount = 24;
    private readonly RectTransform[] flakes = new RectTransform[FlakeCount];
    private float elapsed;

    private void Awake()
    {
        for (int i = 0; i < flakes.Length; i++)
        {
            var flake = new GameObject("Snow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            var rect = (RectTransform)flake.transform;
            rect.SetParent(transform, false);
            rect.sizeDelta = Vector2.one * (1.5f + i % 3);

            Image image = flake.GetComponent<Image>();
            image.color = new Color(0.73f, 0.9f, 1f, 0.22f + 0.05f * (i % 3));
            image.raycastTarget = false;
            flakes[i] = rect;
        }
    }

    private void Update()
    {
        elapsed = Mathf.Repeat(elapsed + Time.unscaledDeltaTime, 360f);
        for (int i = 0; i < flakes.Length; i++)
        {
            float drift = 5f * Mathf.Sin(elapsed * 0.6f + i);
            float x = (62f + i * 19 % 51) * (i % 2 == 0 ? 1f : -1f) + drift;
            float y = 16f - Mathf.Repeat(i * 29f + elapsed * (9f + i % 4), 210f);
            flakes[i].anchoredPosition = new Vector2(x, y);
        }
    }
}
