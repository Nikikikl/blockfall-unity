using UnityEngine;

[RequireComponent(typeof(Canvas))]
public sealed class BoardFraming : MonoBehaviour
{
    [SerializeField] private Camera boardCamera;

    private Canvas canvas;

    private void Awake()
    {
        canvas = GetComponent<Canvas>();
    }

    private void LateUpdate()
    {
        // Match the HUD at 22 reference pixels per cell as the viewport changes.
        boardCamera.orthographicSize = boardCamera.pixelHeight / (44f * canvas.scaleFactor);
    }
}
