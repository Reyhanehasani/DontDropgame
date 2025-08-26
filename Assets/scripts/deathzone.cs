using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            BallController controller = collision.GetComponent<BallController>();
            if (controller != null)
            {
                controller.LoseLife();
            }
        }
    }
}
