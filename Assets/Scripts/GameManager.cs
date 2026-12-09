/*****************************************************
- This script is attached to the Game Manager
- Its purpose is to track survival time, manage UI,
- and spawn obstacles at random locations on start and
- every 10 seconds during gameplay.
 *
- [Your Name]
- [Current Date] v1.0
 *****************************************************/

using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI Settings")]
    [SerializeField] private UIDocument uiDocument;
    public float scoreMultiplier = 1f;

    [Header("Obstacle Spawning")]
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private int initialObstacleCount = 4;
    [SerializeField] private float spawnInterval = 10f;
    [SerializeField] private Vector2 spawnRangeX = new Vector2(-8f, 8f);
    [SerializeField] private Vector2 spawnRangeY = new Vector2(-4f, 4f);
    [SerializeField] private float safeRadiusFromPlayer = 2.5f;

    public static bool gameOver;

    private float elapsedTime = 0f;
    private float spawnTimer = 0f;
    private int score = 0;
    private Label scoreText;
    private VisualElement gameOverContainer;
    private Transform playerTransform;

    void Start()
    {
        gameOver = false;

        // Find the player so we don't spawn an obstacle directly on top of them
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            playerTransform = player.transform;
        }

        // Automatically find the UIDocument if not assigned
        if (uiDocument == null)
        {
            uiDocument = FindFirstObjectByType<UIDocument>();
        }

        if (uiDocument != null)
        {
            VisualElement root = uiDocument.rootVisualElement;

            scoreText = root.Q<Label>("scoreLabel");
            if (scoreText == null)
            {
                scoreText = new Label("Score: 0");
                scoreText.style.position = Position.Absolute;
                scoreText.style.top = 20;
                scoreText.style.alignSelf = Align.Center;
                scoreText.style.fontSize = 28;
                scoreText.style.color = Color.white;
                scoreText.style.unityFontStyleAndWeight = FontStyle.Bold;
                root.Add(scoreText);
            }

            gameOverContainer = new VisualElement();
            gameOverContainer.style.position = Position.Absolute;
            gameOverContainer.style.left = 0;
            gameOverContainer.style.right = 0;
            gameOverContainer.style.top = 0;
            gameOverContainer.style.bottom = 0;
            gameOverContainer.style.justifyContent = Justify.Center;
            gameOverContainer.style.alignItems = Align.Center;
            gameOverContainer.style.backgroundColor = new Color(0f, 0f, 0f, 0.75f);
            gameOverContainer.style.display = DisplayStyle.None;

            Label gameOverLabel = new Label("GAME OVER");
            gameOverLabel.style.fontSize = 48;
            gameOverLabel.style.color = Color.white;
            gameOverLabel.style.unityFontStyleAndWeight = FontStyle.Bold;

            Button restartButton = new Button(RestartGame);
            restartButton.text = "Play Again";
            restartButton.style.fontSize = 24;
            restartButton.style.marginTop = 20;
            restartButton.style.paddingLeft = 20;
            restartButton.style.paddingRight = 20;
            restartButton.style.paddingTop = 10;
            restartButton.style.paddingBottom = 10;

            gameOverContainer.Add(gameOverLabel);
            gameOverContainer.Add(restartButton);
            root.Add(gameOverContainer);
        }

        // Spawn initial randomized obstacles when the game starts
        for (int i = 0; i < initialObstacleCount; i++)
        {
            SpawnRandomObstacle();
        }
    }

    void Update()
    {
        if (!gameOver)
        {
            // Update score
            elapsedTime += Time.deltaTime;
            score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
            if (scoreText != null)
            {
                scoreText.text = "Score: " + score;
            }

            // Spawn a new obstacle every 10 seconds
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                SpawnRandomObstacle();
                spawnTimer = 0f;
            }
        }
        else if (gameOverContainer != null && gameOverContainer.style.display == DisplayStyle.None)
        {
            gameOverContainer.style.display = DisplayStyle.Flex;
        }
    }

    private void SpawnRandomObstacle()
    {
        if (obstaclePrefab == null) return;

        Vector2 randomPos = Vector2.zero;

        // Try up to 15 times to find a spot away from the player
        for (int attempt = 0; attempt < 15; attempt++)
        {
            float randomX = Random.Range(spawnRangeX.x, spawnRangeX.y);
            float randomY = Random.Range(spawnRangeY.x, spawnRangeY.y);
            randomPos = new Vector2(randomX, randomY);

            if (playerTransform == null || Vector2.Distance(randomPos, playerTransform.position) >= safeRadiusFromPlayer)
            {
                break;
            }
        }

        Instantiate(obstaclePrefab, randomPos, Quaternion.identity);
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}