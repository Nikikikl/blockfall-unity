using UnityEngine;

internal sealed class GhostPiecePreview
{
    private const float Opacity = 0.85f;

    private readonly GameObject root;
    private readonly Sprite outline;
    private readonly SpriteRenderer[] blocks = new SpriteRenderer[4];

    internal GhostPiecePreview(Transform owner, Sprite outline)
    {
        this.outline = outline;

        // Keep the visuals outside the active piece so its children remain the real blocks.
        root = new GameObject("GhostPiece");
        root.transform.SetParent(owner, true);
        root.SetActive(false);

        for (int i = 0; i < blocks.Length; i++)
        {
            var block = new GameObject("GhostBlock");
            block.transform.SetParent(root.transform, false);
            blocks[i] = block.AddComponent<SpriteRenderer>();
        }
    }

    internal void Refresh(PieceMovement piece)
    {
        if (!piece || piece.transform.childCount != blocks.Length)
        {
            Hide();
            return;
        }

        int distance = piece.GetDropDistance();
        if (distance == 0)
        {
            Hide();
            return;
        }

        Vector3 offset = Vector3.down * distance;
        for (int i = 0; i < blocks.Length; i++)
        {
            Transform source = piece.transform.GetChild(i);
            if (!source.TryGetComponent(out SpriteRenderer renderer) ||
                !renderer.enabled || !source.gameObject.activeInHierarchy || !renderer.sprite)
            {
                Hide();
                return;
            }

            SpriteRenderer block = blocks[i];
            block.transform.SetPositionAndRotation(source.position + offset, source.rotation);
            block.transform.localScale = source.lossyScale;
            block.sprite = outline ? outline : renderer.sprite;
            block.sharedMaterial = renderer.sharedMaterial;
            block.flipX = renderer.flipX;
            block.flipY = renderer.flipY;
            block.sortingLayerID = renderer.sortingLayerID;
            block.sortingOrder = renderer.sortingOrder - 1;

            Color color = renderer.color;
            color.a *= Opacity;
            block.color = color;
        }

        root.SetActive(true);
    }

    internal void Hide()
    {
        if (root)
        {
            root.SetActive(false);
        }
    }
}
