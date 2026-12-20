using UnityEngine;
using UnityEngine.InputSystem;

public class PieceMovement : MonoBehaviour
{
    private GameManager gameManager;
    private float softDropInterval = 0.1f;
    private float fallTimer = 0f;
    private bool isLocked = false;
    [SerializeField] private Vector3 rotationPivot = Vector3.zero;

    public bool IsLocked
    {
        get { return isLocked; }
    }
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }
    private bool CanMove(Vector3 direction)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Vector3 newPosition = transform.GetChild(i).position + direction;

            Vector2Int cell = new Vector2Int(
                Mathf.FloorToInt(newPosition.x + 5),
                Mathf.FloorToInt(newPosition.y + 10)
            );

            if (!gameManager.IsCellFree(cell))
            {
                return false;
            }
        }

        return true;
    }

    internal int GetDropDistance()
    {
        if (!this || isLocked || !isActiveAndEnabled || !gameManager ||
            transform.childCount == 0 || !CanMove(Vector3.zero))
        {
            return 0;
        }

        int distance = 0;
        while (distance < gameManager.BoardHeight && CanMove(Vector3.down * (distance + 1)))
        {
            distance++;
        }

        return distance;
    }

    private void TryRotate(float angle)
    {
        Quaternion rotation = Quaternion.Euler(0, 0, angle);

        Vector3 pivot = transform.TransformPoint(rotationPivot);

        int[] kickOffsets = { 0, -1, 1, -2, 2, -3, 3 };

        foreach (int kick in kickOffsets)
        {
            bool canRotate = true;

            foreach (Transform block in transform)
            {
                Vector3 offset = block.position - pivot;

                Vector3 newPosition =
                    pivot +
                    rotation * offset +
                    Vector3.right * kick;

                Vector2Int cell = new Vector2Int(
                    Mathf.FloorToInt(newPosition.x + 5),
                    Mathf.FloorToInt(newPosition.y + 10)
                );

                if (!gameManager.IsCellFree(cell))
                {
                    canRotate = false;
                    break;
                }
            }

            if (canRotate)
            {
                transform.RotateAround(pivot, Vector3.forward, angle);
                transform.position += Vector3.right * kick;
                return;
            }
        }
    }
    void Update()
    {
        if (isLocked || !gameManager.CanUpdateGameplay)
        {
            return;
        }

        if (Keyboard.current != null &&
            Keyboard.current.xKey.wasPressedThisFrame)
        {
            TryRotate(-90f);
        }
        else if (Keyboard.current != null &&
            Keyboard.current.zKey.wasPressedThisFrame)
        {
            TryRotate(90f);
        }

        float currentInterval = gameManager.FallInterval;

        if (Keyboard.current != null &&
            Keyboard.current.downArrowKey.isPressed)
        {
            currentInterval = softDropInterval;
        }

        fallTimer += Time.deltaTime;

        if (fallTimer >= currentInterval && CanMove(Vector3.down))
        {
            transform.position += Vector3.down;
            fallTimer = 0f;
        }

        if (!CanMove(Vector3.down))
        {
            isLocked = true;
            return;
        }

        if (Keyboard.current != null &&
            Keyboard.current.leftArrowKey.wasPressedThisFrame &&
            CanMove(Vector3.left))
        {
            transform.position += Vector3.left;
        }

        if (Keyboard.current != null &&
            Keyboard.current.rightArrowKey.wasPressedThisFrame &&
            CanMove(Vector3.right))
        {
            transform.position += Vector3.right;
        }

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            transform.position += Vector3.down * GetDropDistance();
            isLocked = true;
        }
    }
}
