using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;

    public Button buyDefaultBallButton;      
    public Button selectDefaultBallButton;

    public Button buyGreenBallButton;
    public Button selectGreenBallButton;

    public Button buyRedBallButton;
    public Button selectRedBallButton;

    [Header("Prices (با امتیاز)")]
    public int defaultBallPrice = 0;
    public int greenBallPrice = 0;
    public int redBallPrice = 0;

    void Start()
    {
        // دیفالت همیشه مال کاربره
        PlayerPrefs.SetInt("DefaultBallOwned", 1);

        if (!PlayerPrefs.HasKey("SelectedBall"))
            PlayerPrefs.SetInt("SelectedBall", 5); // دیفالت

        // اتصال دکمه‌ها
        // دیفالت فقط Select داره
        selectDefaultBallButton.onClick.AddListener(() => SelectBall(5));

        buyGreenBallButton.onClick.AddListener(() => BuyBall(3));
        selectGreenBallButton.onClick.AddListener(() => SelectBall(3));

        buyRedBallButton.onClick.AddListener(() => BuyBall(4));
        selectRedBallButton.onClick.AddListener(() => SelectBall(4));

        UpdateScoreUI();
        UpdateAllBallsUI();
    }

    public void BuyBall(int ballIndex)
    {
        int score = PlayerPrefs.GetInt("BestScore", 0); // خرید با امتیاز برتر
        int price = GetPrice(ballIndex);

        if (score >= price)
        {
            PlayerPrefs.SetInt(GetBallOwnedKey(ballIndex), 1);

            UpdateScoreUI();
            UpdateAllBallsUI();
        }
        else
        {
            Debug.Log("❌ امتیاز کافی نیست.");
        }
    }

    public void SelectBall(int ballIndex)
    {
        bool owned = PlayerPrefs.GetInt(GetBallOwnedKey(ballIndex), 0) == 1;

        if (owned)
        {
            PlayerPrefs.SetInt("SelectedBall", ballIndex);
            UpdateAllBallsUI();
        }
    }

    int GetPrice(int ballIndex)
    {
        return ballIndex switch
        {
            5 => defaultBallPrice,
            3 => greenBallPrice,
            4 => redBallPrice,
            _ => 0
        };
    }

    string GetBallOwnedKey(int ballIndex)
    {
        return ballIndex switch
        {
            5 => "DefaultBallOwned",
            3 => "GreenBallOwned",
            4 => "RedBallOwned",
            _ => ""
        };
    }

    public void UpdateScoreUI()
    {
        int score = PlayerPrefs.GetInt("BestScore", 0);
        if (scoreText != null)
            scoreText.text = $"Best Score: {score}";
    }

    void UpdateAllBallsUI()
    {
        // دیفالت همیشه Owned → فقط دکمه Select
        UpdateBallUI(5, null, selectDefaultBallButton);

        // توپ‌های قابل خرید
        UpdateBallUI(3, buyGreenBallButton, selectGreenBallButton);
        UpdateBallUI(4, buyRedBallButton, selectRedBallButton);
    }

    void UpdateBallUI(int ballIndex, Button buyBtn, Button selectBtn)
    {
        bool owned = PlayerPrefs.GetInt(GetBallOwnedKey(ballIndex), ballIndex == 5 ? 1 : 0) == 1;
        int selectedBall = PlayerPrefs.GetInt("SelectedBall", 5);

        if (buyBtn != null)
            buyBtn.gameObject.SetActive(!owned);

        if (selectBtn != null)
        {
            TextMeshProUGUI btnText = selectBtn.GetComponentInChildren<TextMeshProUGUI>();

            if (owned)
            {
                selectBtn.gameObject.SetActive(true);

                if (selectedBall == ballIndex)
                {
                    selectBtn.interactable = false;
                    if (btnText != null) btnText.text = "Selected ✅";
                }
                else
                {
                    selectBtn.interactable = true;
                    if (btnText != null) btnText.text = "Select";
                }
            }
            else
            {
                selectBtn.gameObject.SetActive(false);
            }
        }
    }

    public void BackToMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }
}
