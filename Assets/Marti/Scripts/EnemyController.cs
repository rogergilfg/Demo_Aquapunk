using System.Collections;
using Unity.Hierarchy;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyController : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField]
    private float currentHealth;
    [SerializeField]
    private float maxHealth;
    private bool death;

    [Header("Movement")]
    [SerializeField]
    private float runSpeed;
    [SerializeField]
    private float walkSpeed;
    private Vector2 playerPos;
    private Vector2 selfPos;
    [SerializeField]
    private float stopingDistance;
    [SerializeField]
    private float slowingDistance;
    [SerializeField]
    private float updateInterval = 0.3f;

    [Header("Combat")]
    [SerializeField] private float attackTime; //Duración de la animación de ataque
    [SerializeField] private GameObject attackCollider;
    [SerializeField] private float waitAfterRetreat = 1f;
    [SerializeField] private float maxRetreatTime = 2f; // Por si choca con algo
    private bool repositioning;

    [Header("Other")]
    private Rigidbody2D rb;
    private GameObject player;
    private bool playerDetected;
    private bool attacking;
    private Coroutine followCoroutine;
    private float distanceToPlayer;
    private LevelManager lM;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        lM = FindAnyObjectByType<LevelManager>();
        attackCollider.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (death || !playerDetected)
        {
            return;
        }

        playerPos = new Vector2(player.transform.position.x, player.transform.position.y);
        selfPos = new Vector2(transform.position.x, transform.position.y);

        if (playerPos.x > transform.position.x)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (playerPos.x < transform.position.x)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        distanceToPlayer = (selfPos - playerPos).magnitude;

        if (repositioning)
        {
            return;
        }

        if (distanceToPlayer <= stopingDistance)
        {
            rb.linearVelocity = new Vector2(0, 0);
            if (followCoroutine != null)
            {
                StopCoroutine(followCoroutine);
                followCoroutine = null;
            }

            if (gameObject.CompareTag("MeleeEnemy"))
            {
                if (lM.meleeEnemiesAttacking <  lM.maxMeleeEnemiesAttacking && attacking == false)
                {
                    StartCoroutine(AttackCoroutine());
                    //Debug.Log(lM.meleeEnemiesAttacking);

                }
            }
            else if (gameObject.CompareTag("RangedEnemy"))
            {
                if(lM.rangedEnemiesAttacking < lM.maxRangedEnemiesAttacking && attacking == false)
                {

                }
            }

            return;
        }

        if (followCoroutine == null)
        {
            followCoroutine = StartCoroutine(FollowingPlayerCoroutine());
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (death)
        {
            return;
        }

        if (other.gameObject.tag == "Player" && playerDetected == false)
        {
            Debug.Log("Player detected");
            player = other.gameObject;
            DetectPlayer();
            playerDetected = true;
        }
    }

    private void DetectPlayer()
    {
         followCoroutine = StartCoroutine(FollowingPlayerCoroutine());
    }

    /*private void FollowPlayer()
    {
        if (distanceToPlayer > stopingDistance)
        {
            Vector2 direction = (playerPos - selfPos).normalized;
            rb.linearVelocity = direction * speed;
        }
    }*/

    private IEnumerator FollowingPlayerCoroutine()
    {
        var wait = new WaitForSeconds(updateInterval);

        while (true)
        {
            if (!attacking)
            {
                Vector2 toPlayer = (Vector2)player.transform.position - rb.position;
                float distance = toPlayer.magnitude; 

                if (distance <= stopingDistance)
                {
                    rb.linearVelocity = Vector2.zero;
                }
                else
                {
                    // Velocidad máxima para no pasarse de la distancia antes del próximo tick
                    //float arriveSpeed = (distance - stopingDistance) / updateInterval;
                    if(distanceToPlayer <= slowingDistance)
                    {
                        rb.linearVelocity = toPlayer.normalized * walkSpeed;
                    }
                    else
                    {
                        rb.linearVelocity = toPlayer.normalized * runSpeed;
                    }
                }
            }

            yield return wait;
        }
    }

    private IEnumerator AttackCoroutine() //Mientras no tengamos enemigos con animaciones, se tendría que sustituir por animation events
    {
        attacking = true;
        if (gameObject.CompareTag("MeleeEnemy"))
        {
            lM.meleeEnemiesAttacking += 1;
        }
        else if (gameObject.CompareTag("RangedEnemy"))
        {
            lM.rangedEnemiesAttacking += 1;
        }
        Attack(); //Se tendria que activar la animación
        yield return new WaitForSeconds(attackTime);
        Attack(); //Se tendría que quitar cuando esté puesta la animación
        attacking = false;
        if (gameObject.CompareTag("MeleeEnemy"))
        {
            lM.meleeEnemiesAttacking -= 1;
            StartCoroutine(RetreatCoroutine());
        }
        else if (gameObject.CompareTag("RangedEnemy"))
        {
            lM.rangedEnemiesAttacking -= 1;
        }
    }

    public void Attack() //Se tendría que llamar en Animation Event
    {
        if(attackCollider.activeSelf == false)
        {
            attackCollider.SetActive(true);
        }
        else
        {
            attackCollider.SetActive(false);
        }
    }

    public void TakeDamage(float _damage)
    {
        currentHealth -= _damage;
        if (currentHealth <= 0)
        {
            //Animación de muelto
            Debug.Log("enemigo muelto");
            Die();

        }
        else
        {
            //Animación de hit
            Debug.Log("enemigo golpeado");
        }
    }

    private void Die()
    {
        death = true;
        StopAllCoroutines();
        if (attacking)
        {
            if (CompareTag("MeleeEnemy")) lM.meleeEnemiesAttacking--;
            else if (CompareTag("RangedEnemy")) lM.rangedEnemiesAttacking--;
            attacking = false;
        }
        if (repositioning)
        {
            repositioning = false;
        }
        attackCollider.SetActive(false);
        rb.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().isTrigger = true;
    }

    private IEnumerator RetreatCoroutine()
    {
        repositioning = true;

        float timer = 0;
        while(distanceToPlayer < slowingDistance && timer < maxRetreatTime)
        {
            Vector2 direction = (selfPos - playerPos).normalized;
            rb.linearVelocity = direction * walkSpeed;
            timer += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(waitAfterRetreat);
        repositioning = false;
    }

    //Visualizar collider de ataque
    private void OnDrawGizmos()
    {
        if (!attackCollider.activeSelf) return;

        Gizmos.color = Color.red;
        Transform t = attackCollider.transform;
        Gizmos.matrix = t.localToWorldMatrix;

        BoxCollider2D col = attackCollider.GetComponent<BoxCollider2D>();
        Gizmos.DrawWireCube(col.offset, col.size);

    }





    /* IEnumerator FollowingPlayerCoroutine()
     {
         while (true)
         {
             if (playerPos != null && attacking == false)
             {
                 selfPos = new Vector2(transform.position.x, transform.position.y);
                 playerPos = new Vector2(player.transform.position.x, player.transform.position.y);

                 FollowPlayer();
             }
             yield return new WaitForSeconds(0.3f);
         }
     }*/

}






























    //N <3