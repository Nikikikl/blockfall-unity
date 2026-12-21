using UnityEngine;

public class BoardGrid : MonoBehaviour
{
    private const int Columns = 10;
    private const int Rows = 20;
    private const float LineWidth = 0.05f;

    [SerializeField] private Sprite auroraSprite;

    private static readonly Color GridColor = new Color(0.19f, 0.29f, 0.38f);
    private Sprite lineSprite;

    private void Start()
    {
        Debug.Assert(
            transform.position == Vector3.zero &&
            transform.rotation == Quaternion.identity &&
            transform.lossyScale == Vector3.one,
            "BoardGrid requires zero world position and rotation, and a scale of one.");

        lineSprite = Sprite.Create(
            Texture2D.whiteTexture,
            new Rect(0, 0, 1, 1),
            new Vector2(0.5f, 0.5f),
            1f,
            0,
            SpriteMeshType.FullRect);

        if (auroraSprite)
        {
            CreateSurface("Aurora", Vector2.zero, new Vector2(70f, 36f), auroraSprite, Color.white, -12);
        }

        CreateSurface("Ice rim", Vector2.zero, new Vector2(10.55f, 20.55f),
            lineSprite, new Color(0.34f, 0.64f, 0.76f), -11);
        CreateSurface("Recess", Vector2.zero, new Vector2(10.24f, 20.24f),
            lineSprite, new Color(0.13f, 0.29f, 0.40f), -10);
        CreateSurface("Well", Vector2.zero, new Vector2(Columns, Rows),
            lineSprite, new Color(0.045f, 0.085f, 0.15f), -9);

        for (int column = 0; column <= Columns; column++)
        {
            CreateLine(
                "Vertical " + column,
                new Vector2(column - Columns / 2f, 0),
                new Vector2(LineWidth, Rows));
        }

        for (int row = 0; row <= Rows; row++)
        {
            CreateLine(
                "Horizontal " + row,
                new Vector2(0, row - Rows / 2f),
                new Vector2(Columns, LineWidth));
        }
    }

    private void CreateLine(string lineName, Vector2 position, Vector2 size)
    {
        CreateSurface(lineName, position, size, lineSprite, GridColor, 0);
    }

    private void CreateSurface(
        string surfaceName, Vector2 position, Vector2 size, Sprite sprite, Color color, int order)
    {
        GameObject line = new GameObject(surfaceName);
        line.transform.SetParent(transform, false);
        line.transform.localPosition = new Vector3(position.x, position.y, 0);
        Vector3 spriteSize = sprite.bounds.size;
        line.transform.localScale = new Vector3(size.x / spriteSize.x, size.y / spriteSize.y, 1);

        SpriteRenderer renderer = line.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = order;
    }

    private void OnDestroy()
    {
        Destroy(lineSprite);
    }
}
