using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float damage;
    [SerializeField] private float timeToDespawn;
    private Rigidbody2D rb;
    private bool returnToEnemy;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * speed;
        Destroy(gameObject, timeToDespawn);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!returnToEnemy)
        {
            if (other.CompareTag("Player"))
            {
                PlayerController player = other.GetComponent<PlayerController>();
                /*
                 * if(player.parry)
                 * {
                 *     Vector2 oppositeVelocity = -rb.linearVelocity;
                 *     rb.linearVelocity = oppositeVelocity;
                 *     returnToEnemy = true;
                 * }
                 * else
                 * {
                 *     player.TakeDamage();
                 *     Destroy(gameObject);
                 * }
                 */
                //player.TakeDamage(damage);
                Debug.Log("Pum");
                Destroy(gameObject);
            }
        }
        else
        {
            if (other.CompareTag("Enemy"))
            {
                other.GetComponent<EnemyController>().TakeDamage(damage);
                Destroy(gameObject);
            }
        }
    }
}
