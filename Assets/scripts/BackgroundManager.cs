using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    public Sprite[] backgrounds; // به ترتیب مراحل
    public SpriteRenderer backgroundRenderer; // آبجکتی که پس‌زمینه توشه

    public void SetBackground(int level)
    {
        if (level >= 0 && level < backgrounds.Length)
        {
            backgroundRenderer.sprite = backgrounds[level];
        }
    }
}
