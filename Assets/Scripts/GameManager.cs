
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    private const int LinesPerLevel = 10;
    private const float BaseFallInterval = 1f;
    private const float FallIntervalMultiplier = 0.85f;
    private const float MinimumFallInterval = 0.1f;
    private const string HighScoreKey = "BlockFall.HighScore";

    public enum GameState
    {
        Playing,
        Paused,
        GameOver,
        MainMenu
    }

    [SerializeField] private GameObject menuEmblem;
    [SerializeField] private GameObject menuTagline;
    [SerializeField] private IceClearEffect lineClearEffect;
    [SerializeField] private Sprite landingOutline;
    [SerializeField] private GameObject[] piecePrefabs;
    [SerializeField] private NextPiecePreview nextPiecePreview;
    [SerializeField] private GameObject pauseButton;
    [SerializeField] private GameObject lifecycleOverlay;
    [SerializeField] private TMP_Text lifecycleTitle;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private GameObject resumeButton;
    [SerializeField] private GameObject restartButton;
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject mainMenuButton;
    [SerializeField] private GameObject gameplayHud;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text linesText;
    private SevenBagRandomizer randomizer;
    private GhostPiecePreview ghostPreview;
    private GameObject nextPiecePrefab;
    private PieceMovement activePiece;
    private bool[,] occupiedCells = new bool[10, 20];
    private Transform[,] placedBlocks = new Transform[10, 20];
    private Transform placedBlocksParent;
    private int score = 0;
    private int highScore;
    private bool highScoreNeedsSave;

    private int resumedFrame = -1;

    public GameState State { get; private set; } = GameState.MainMenu;
    internal int BoardHeight => occupiedCells.GetLength(1);
    public int TotalLinesCleared { get; private set; }
    public int Level => 1 + TotalLinesCleared / LinesPerLevel;
    public float FallInterval => Mathf.Max(
        MinimumFallInterval,
        BaseFallInterval * Mathf.Pow(FallIntervalMultiplier, Level - 1));

    // Both updates skip the resume frame so the pause toggle cannot also move a piece.
    public bool CanUpdateGameplay =>
        State == GameState.Playing && Time.frameCount != resumedFrame;

    void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLInput.captureAllKeyboardInput = false;
#endif
        highScore = Mathf.Max(0, PlayerPrefs.GetInt(HighScoreKey, 0));
        placedBlocksParent = new GameObject("PlacedBlocks").transform;
        placedBlocksParent.SetParent(transform, false);
        ghostPreview = new GhostPiecePreview(transform, landingOutline);
        RefreshHud();
        RefreshLifecycleUI();
    }

    private bool CanSpawnPiece(GameObject prefab, Vector3 spawnPosition)
    {
        foreach (Transform block in prefab.transform)
        {
            Vector3 worldPosition = spawnPosition + block.localPosition;

            Vector2Int cell = WorldToCell(worldPosition);

            if (!IsCellFree(cell))
            {
                return false;
            }
        }

        return true;
    }

    private GameObject DrawNextPrefab()
    {
        return piecePrefabs[randomizer.DrawIndex()];
    }

    private bool ValidatePiecePrefabs()
    {
        if (piecePrefabs == null || piecePrefabs.Length == 0)
        {
            Debug.LogError("No piece prefabs assigned!");
            return false;
        }

        if (piecePrefabs.Length != SevenBagRandomizer.PieceCount)
        {
            Debug.LogError("Assign exactly seven piece prefabs to GameManager.");
            return false;
        }

        for (int i = 0; i < piecePrefabs.Length; i++)
        {
            GameObject prefab = piecePrefabs[i];
            if (prefab == null)
            {
                Debug.LogError("Piece prefab is missing!");
                return false;
            }

            for (int j = 0; j < i; j++)
            {
                if (piecePrefabs[j] == prefab)
                {
                    Debug.LogError("Assign each piece prefab only once in GameManager.");
                    return false;
                }
            }
        }

        return true;
    }

    private void SpawnPiece()
    {
        if (State != GameState.Playing || !ValidatePiecePrefabs())
        {
            return;
        }

        randomizer ??= new SevenBagRandomizer(new System.Random());

        if (nextPiecePrefab == null)
        {
            nextPiecePrefab = DrawNextPrefab();
        }

        GameObject selectedPrefab = nextPiecePrefab;

        float highestBlockY = float.NegativeInfinity;
        float minX = float.PositiveInfinity;
        float maxX = float.NegativeInfinity;

        foreach (Transform block in selectedPrefab.transform)
        {
            highestBlockY = Mathf.Max(
                highestBlockY, block.localPosition.y);

            minX = Mathf.Min(
                minX, block.localPosition.x);

            maxX = Mathf.Max(
                maxX, block.localPosition.x);
        }

        float centerX = (minX + maxX) / 2f;

        Vector3 spawnPosition = new Vector3(
            Mathf.Floor(-centerX),
            9.5f - highestBlockY,
            0
        );

        if (!CanSpawnPiece(selectedPrefab, spawnPosition))
        {
            EndGame();
            return;
        }

        GameObject piece = Instantiate(
            selectedPrefab,
            spawnPosition,
            Quaternion.identity);

        activePiece = piece.GetComponent<PieceMovement>();

        nextPiecePrefab = DrawNextPrefab();

        if (nextPiecePreview != null)
        {
            nextPiecePreview.Show(nextPiecePrefab);
        }
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (State == GameState.Playing)
            {
                PauseGame();
            }
            else if (State == GameState.Paused)
            {
                ResumeGame();
            }
        }

        if (!CanUpdateGameplay)
        {
            return;
        }

        if (activePiece != null && activePiece.IsLocked)
        {
            RegisterPiece(activePiece);
            CheckFullRows();
            activePiece = null;
            SpawnPiece();
        }
    }

    private void LateUpdate()
    {
        ghostPreview?.Refresh(activePiece);
    }

    private void OnDisable()
    {
        ghostPreview?.Hide();
    }

    public void PauseGame()
    {
        if (State == GameState.Playing)
        {
            State = GameState.Paused;
            RefreshLifecycleUI();
        }
    }

    public void ResumeGame()
    {
        if (isActiveAndEnabled && State == GameState.Paused)
        {
            resumedFrame = Time.frameCount;
            State = GameState.Playing;
            RefreshLifecycleUI();
        }
    }

    public void RestartGame()
    {
        if (State == GameState.Paused || State == GameState.GameOver)
        {
            ResetSession();
            PlayGame();
        }
    }

    public void PlayGame()
    {
        if (!isActiveAndEnabled || State != GameState.MainMenu)
        {
            return;
        }

        resumedFrame = Time.frameCount;
        State = GameState.Playing;
        RefreshLifecycleUI();
        SpawnPiece();
    }

    public void ReturnToMainMenu()
    {
        if (State == GameState.Paused || State == GameState.GameOver)
        {
            ResetSession();
            RefreshLifecycleUI();
        }
    }

    private void ResetSession()
    {
        State = GameState.MainMenu;
        SaveHighScore();
        if (activePiece != null)
        {
            activePiece.gameObject.SetActive(false);
            Destroy(activePiece.gameObject);
        }

        foreach (Transform block in placedBlocksParent)
        {
            block.gameObject.SetActive(false);
            Destroy(block.gameObject);
        }

        System.Array.Clear(occupiedCells, 0, occupiedCells.Length);
        System.Array.Clear(placedBlocks, 0, placedBlocks.Length);
        activePiece = null;
        nextPiecePrefab = null;
        randomizer = null;
        ghostPreview.Hide();
        nextPiecePreview.Clear();
        score = 0;
        TotalLinesCleared = 0;
        RefreshHud();
    }

    private void EndGame()
    {
        if (State != GameState.Playing)
        {
            return;
        }

        State = GameState.GameOver;
        Debug.Log("Game Over!");
        SaveHighScore();

        if (nextPiecePreview != null)
        {
            nextPiecePreview.Clear();
        }

        RefreshLifecycleUI();
    }

    private void RefreshLifecycleUI()
    {
        bool isPlaying = State == GameState.Playing;
        if (!isPlaying)
        {
            lineClearEffect?.Hide();
        }

        bool isPaused = State == GameState.Paused;
        bool isMenu = State == GameState.MainMenu;
        gameplayHud.SetActive(!isMenu);
        pauseButton.SetActive(isPlaying);
        lifecycleOverlay.SetActive(!isPlaying);
        resumeButton.SetActive(isPaused);
        restartButton.SetActive(isPaused || State == GameState.GameOver);
        playButton.SetActive(isMenu);
        menuEmblem.SetActive(isMenu);
        menuTagline.SetActive(isMenu);
        mainMenuButton.SetActive(!isMenu && !isPlaying);
        finalScoreText.gameObject.SetActive(isMenu || State == GameState.GameOver);
        lifecycleTitle.text = isMenu ? "Tesselumi" : isPaused ? "PAUSED" : "GAME OVER";
        finalScoreText.text = isMenu ? "High score: " + highScore : "Final score: " + score;
    }

    private Vector2Int WorldToCell(Vector3 position)
    {
        int x = Mathf.FloorToInt(position.x + 5);
        int y = Mathf.FloorToInt(position.y + 10);

        return new Vector2Int(x, y);
    }

    private void RegisterPiece(PieceMovement piece)
    {
        while (piece.transform.childCount > 0)
        {
            Transform block = piece.transform.GetChild(0);

            Vector2Int cell = WorldToCell(block.position);

            occupiedCells[cell.x, cell.y] = true;
            placedBlocks[cell.x, cell.y] = block;

            block.SetParent(placedBlocksParent);
        }

        Destroy(piece.gameObject);
    }

    public bool IsCellFree(Vector2Int cell)
    {
        if (cell.x < 0 || cell.x >= 10 ||
            cell.y < 0 || cell.y >= 20)
        {
            return false;
        }

        return !occupiedCells[cell.x, cell.y];
    }

    private bool IsRowFull(int row)
    {
        for (int x = 0; x < 10; x++)
        {
            if (!occupiedCells[x, row])
            {
                return false;
            }
        }

        return true;
    }

    private void CheckFullRows()
    {
        int clearedRows = 0;

        for (int y = 0; y < 20; y++)
        {
            if (IsRowFull(y))
            {
                ClearRow(y);
                MoveRowsDown(y);
                clearedRows++;
                y--;
            }
        }

        if (clearedRows > 0)
        {
            TotalLinesCleared += clearedRows;
            AddScore(clearedRows);
        }
    }

    private void ClearRow(int row)
    {
        for (int x = 0; x < 10; x++)
        {
            if (placedBlocks[x, row] != null)
            {
                Destroy(placedBlocks[x, row].gameObject);
                placedBlocks[x, row] = null;
            }

            occupiedCells[x, row] = false;
        }

        lineClearEffect?.Play(row);
    }

    private void MoveRowsDown(int clearedRow)
    {
        for (int y = clearedRow + 1; y < 20; y++)
        {
            for (int x = 0; x < 10; x++)
            {
                if (placedBlocks[x, y] != null)
                {
                    placedBlocks[x, y].position += Vector3.down;

                    placedBlocks[x, y - 1] = placedBlocks[x, y];
                    occupiedCells[x, y - 1] = true;

                    placedBlocks[x, y] = null;
                    occupiedCells[x, y] = false;
                }
            }
        }
    }

    private void AddScore(int clearedRows)
    {
        switch (clearedRows)
        {
            case 1:
                score += 100;
                break;

            case 2:
                score += 300;
                break;

            case 3:
                score += 500;
                break;

            case 4:
                score += 800;
                break;
        }

        if (score > highScore)
        {
            highScore = score;
            highScoreNeedsSave = true;
            SaveHighScore();
        }

        RefreshHud();
    }

    private void RefreshHud()
    {
        scoreText.text = "<size=14>SCORE</size>\n" + score;
        highScoreText.text = "<size=14>HIGH SCORE</size>\n" + highScore;
        levelText.text = "<size=14>LEVEL</size>\n" + Level;
        linesText.text = "<size=14>LINES</size>\n" + TotalLinesCleared;
    }

    private void SaveHighScore()
    {
        if (!highScoreNeedsSave)
        {
            return;
        }

        try
        {
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }
        catch (PlayerPrefsException)
        {
            Debug.LogWarning("High score storage is unavailable. The record remains visible for this visit.");
        }

        highScoreNeedsSave = false;
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            PauseGame();
            SaveHighScore();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            PauseGame();
        }
    }

    private void OnApplicationQuit()
    {
        SaveHighScore();
    }
}
