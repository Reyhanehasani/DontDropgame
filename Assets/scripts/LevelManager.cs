using UnityEngine;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance; // برای دسترسی جهانی

    [Header("Balls & Background")]
    public BackgroundManager backgroundManager;
    public GameObject[] ballPrefabs; // 0=فوتبال، 1=بسکتبال، 2=بیسبال، 3=سبز، 4=قرمز، 5=دیفالت
    private GameObject currentBall;

    public int currentLevel = 0;
    public int[] scoreThresholds = { 10, 20 };
    public Transform ballSpawnPoint;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI bestScoreText;
    public GameObject gameOverText;
    public GameObject restartButton;

    [Header("Sound")]
    public AudioClip levelUpSound;
    private AudioSource audioSource;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        LoadLevel(currentLevel);
    }

    public void LoadLevel(int level)
    {
        if (level < 0 || level > scoreThresholds.Length)
        {
            Debug.LogWarning("شماره مرحله معتبر نیست.");
            return;
        }

        currentLevel = level;
        backgroundManager.SetBackground(level);

        if (currentBall != null)
            Destroy(currentBall);

        GameObject ballToSpawn = null;

        if (level < 2)
        {
            ballToSpawn = ballPrefabs[level];
        }
        else
        {
            int selectedBallIndex = PlayerPrefs.GetInt("SelectedBall", -1);
            if (selectedBallIndex >= 3 && selectedBallIndex < ballPrefabs.Length)
            {
                ballToSpawn = ballPrefabs[selectedBallIndex];
            }
            else
            {
                ballToSpawn = ballPrefabs[2]; // بیسبال پیش‌فرض
            }
        }

        currentBall = Instantiate(ballToSpawn, ballSpawnPoint.position, Quaternion.identity);

        BallController ballController = currentBall.GetComponent<BallController>();
        if (ballController != null)
        {
            ballController.scoreText = scoreText;
            ballController.livesText = livesText;
            ballController.bestScoreText = bestScoreText;
            ballController.gameOverText = gameOverText;
            ballController.restartButton = restartButton;
            ballController.levelManager = this;
            ballController.ResetState();
        }
    }

    public void OnScoreChanged(int currentScore)
    {
        if (currentLevel < scoreThresholds.Length && currentScore >= scoreThresholds[currentLevel])
        {
            NextLevel();
        }
    }

    public void NextLevel()
    {
        if (currentLevel + 1 > scoreThresholds.Length)
        {
            Debug.Log("آخرین مرحله است.");
            return;
        }

        if (audioSource != null && levelUpSound != null)
            audioSource.PlayOneShot(levelUpSound);

        LoadLevel(currentLevel + 1);
    }
}
