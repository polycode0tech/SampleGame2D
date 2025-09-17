using UnityEngine;

public class Obstacle : MonoBehaviour
{
    // يتعامل مع كِلا النوعين: Collider عادي أو Trigger
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance?.GameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance?.GameOver();
        }
    }
}
