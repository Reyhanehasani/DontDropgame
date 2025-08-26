using UnityEngine;
using TMPro;

public class BallController : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip hitWallSound;
    public AudioClip loseLifeSound;
    public AudioClip gameOverSound;

    private AudioSource audioSource;
    private Rigidbody2D rb;

    [Header("UI Elements")]
    public GameObject restartButton;
    public GameObject gameOverText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI bestScoreText; // ⭐️ جدید

    [Header("Game Settings")]
    public int score = 0;
    public int lives = 3;
    public float powerMultiplier = 5f;

    private Vector2 touchStart;
    private bool isGameOver = false;

    [Header("References")]
    public LevelManager levelManager;

    void Awake()
    {
        if (!TryGetComponent(out rb))
            Debug.LogError("Rigidbody2D not found on Ball!");

        if (!TryGetComponent(out audioSource))
            Debug.LogWarning("AudioSource component not found on Ball.");
    }

    void Start()
    {
        ResetUIAndState();
        LoadBestScore(); // ⭐️ لود امتیاز برتر هنگام شروع
    }

    void Update()
    {
        if (isGameOver) return;
        HandleTouch();
    }

    void HandleTouch()
    {
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
            touchStart = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (Input.GetMouseButtonUp(0))
        {
            Vector2 touchEnd = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            ApplyForceFromDrag(touchEnd - touchStart);
        }
#else
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
                touchStart = Camera.main.ScreenToWorldPoint(touch.position);

            else if (touch.phase == TouchPhase.Ended)
            {
                Vector2 touchEnd = Camera.main.ScreenToWorldPoint(touch.position);
                ApplyForceFromDrag(touchEnd - touchStart);
            }
        }
#endif
    }

    void ApplyForceFromDrag(Vector2 dragVector)
    {
        if (rb == null) return;

        rb.AddForce(dragVector * powerMultiplier, ForceMode2D.Impulse);
        AddScore(1);
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();

        levelManager?.OnScoreChanged(score);

        CheckBestScore(); // ⭐️ بررسی و ذخیره‌سازی
    }

    public void LoseLife()
    {
        lives--;
        PlaySound(loseLifeSound);
        UpdateUI();

        if (lives <= 0)
            GameOver();
        else
            ResetBall();
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";

        if (livesText != null)
            livesText.text = $"Lives: {lives}";
    }

    public void ResetBall()
    {
        if (rb == null) return;

        transform.position = new Vector3(0, 5, 0);
        rb.velocity = Vector2.zero;
    }

    void GameOver()
    {
        PlaySound(gameOverSound);
        isGameOver = true;

        if (rb != null)
            rb.velocity = Vector2.zero;

        gameOverText?.SetActive(true);
        restartButton?.SetActive(true);
    }

    public void ResetState()
    {
        score = 0;
        lives = 3;
        isGameOver = false;

        ResetUIAndState();
    }

    private void ResetUIAndState()
    {
        UpdateUI();
        ResetBall();
        gameOverText?.SetActive(false);
        restartButton?.SetActive(false);
        LoadBestScore(); // ⭐️ نمایش امتیاز برتر
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
            PlaySound(hitWallSound);
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    // ⭐️ ذخیره‌سازی و نمایش امتیاز برتر
    void CheckBestScore()
    {
        int best = PlayerPrefs.GetInt("BestScore", 0);
        if (score > best)
        {
            PlayerPrefs.SetInt("BestScore", score);
            PlayerPrefs.Save();
            ShowBestScore(score);
        }
    }

    void LoadBestScore()
    {
        int best = PlayerPrefs.GetInt("BestScore", 0);
        ShowBestScore(best);
    }

    void ShowBestScore(int best)
    {
        if (bestScoreText != null)
            bestScoreText.text = $"Best: {best}";
    }
}
