using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public GameObject mainMenuPanel;  // پنل منو که توی Inspector ست می‌کنی

    void Start()
    {
        // بازی رو متوقف کن تا کاربر Start بزنه
        Time.timeScale = 0;

        // منو مطمئن شو فعال هست
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }

    public void StartGame()
    {
        // منو رو مخفی کن
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        // بازی رو ادامه بده
        Time.timeScale = 1;
    }

    public void OpenShop()
    {
        // صحنه فروشگاه رو بارگذاری کن
        SceneManager.LoadScene("ShopScene");
    }
}
