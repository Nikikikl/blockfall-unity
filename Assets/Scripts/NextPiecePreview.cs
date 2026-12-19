using UnityEngine;
using UnityEngine.UI;

public class NextPiecePreview : MonoBehaviour
{
    [SerializeField] private float blockSize = 20f;

    private RectTransform previewRoot;

    public void Show(GameObject prefab)
    {
        Clear();

        if (prefab == null || prefab.transform.childCount == 0)
        {
            return;
        }

        Vector2 min = new Vector2(
            float.PositiveInfinity, float.PositiveInfinity);

        Vector2 max = new Vector2(
            float.NegativeInfinity, float.NegativeInfinity);

        foreach (Transform block in prefab.transform)
        {
            Vector2 position = block.localPosition;

            min = Vector2.Min(min, position);
            max = Vector2.Max(max, position);
        }

        Vector2 center = (min + max) / 2f;

        GameObject root = new GameObject(
            "PreviewShape", typeof(RectTransform));

        previewRoot = root.GetComponent<RectTransform>();
        previewRoot.SetParent(transform, false);

        previewRoot.anchorMin = new Vector2(0.5f, 0.5f);
        previewRoot.anchorMax = new Vector2(0.5f, 0.5f);
        previewRoot.sizeDelta = Vector2.zero;
        previewRoot.anchoredPosition = new Vector2(0, -14f);

        foreach (Transform block in prefab.transform)
        {
            SpriteRenderer renderer =
                block.GetComponent<SpriteRenderer>();

            if (renderer == null)
            {
                continue;
            }

            GameObject previewBlock = new GameObject(
                "PreviewBlock", typeof(RectTransform),
                typeof(Image));

            previewBlock.transform.SetParent(
                previewRoot, false);

            Image image = previewBlock.GetComponent<Image>();

            image.sprite = renderer.sprite;
            image.color = renderer.color;
            image.raycastTarget = false;

            RectTransform rect = image.rectTransform;

            rect.sizeDelta = Vector2.one * (blockSize - 1f);

            rect.anchoredPosition =
                ((Vector2)block.localPosition - center)
                * blockSize;
        }
    }

    public void Clear()
    {
        if (previewRoot != null)
        {
            previewRoot.gameObject.SetActive(false);
            Destroy(previewRoot.gameObject);
            previewRoot = null;
        }
    }
}