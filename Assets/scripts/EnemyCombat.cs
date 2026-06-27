using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    private EnemyMovement movement;
    public float behindThreshold = -0.7f;

    void Start()
    {
        movement = GetComponent<EnemyMovement>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        Vector2 enemyDirection = movement.GetDirection();
        Vector2 toPlayer = (collision.transform.position - transform.position).normalized;
        float dot = Vector2.Dot(enemyDirection, toPlayer);

        if (dot < behindThreshold) // ataque por detrás
        {
            Destroy(gameObject);
            if (GameManager.Instance != null)
                GameManager.Instance.EnemyDestroyed();
        }
        else
        {
            if (GameManager.Instance != null)
                GameManager.Instance.GameOver();
        }
    }
}