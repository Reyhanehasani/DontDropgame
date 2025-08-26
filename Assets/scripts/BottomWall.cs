using UnityEngine;

public class BottomWall : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            Debug.Log("توپ افتاد! بازی تموم شد.");
            // اینجا بعداً Lives یا Game Over اضافه می‌کنی
        }
    }
}
