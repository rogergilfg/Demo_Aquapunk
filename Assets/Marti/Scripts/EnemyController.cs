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
    [SerializeField] private float damage;
    [SerializeField] private bool isRanged;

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
    [SerializeField] private float maxY;
    [SerializeField] private float minY;
    [SerializeField] private Collider2D detectionCollider;
    [SerializeField] private Collider2D attackCollider;
    private bool canMove;
    [SerializeField] private float stunTime;

    [Header("Combat")]
    [SerializeField] private float attackTime; //Duración de la animación de ataque
    [SerializeField] private GameObject attackColliderObject;
    [SerializeField] private float waitAfterRetreat = 1f;
    [SerializeField] private float maxRetreatTime = 2f; // Por si choca con algo
    private bool repositioning;
    [SerializeField] private GameObject projectile;
    [SerializeField] private Transform projectileSpawn;

    [Header("Other")]
    private Rigidbody2D rb;
    private GameObject player;
    private bool playerDetected;
    private bool attacking;
    private Coroutine followCoroutine;
    private float distanceToPlayer;
    private LevelManager lM;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        lM = FindAnyObjectByType<LevelManager>();
        attackColliderObject.SetActive(false);
        canMove = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (death || !playerDetected)
        {
            return;
        }

        //Giro y límite de movimiento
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

        if (rb.position.y > maxY)
        {
            rb.position = new Vector2(rb.position.x, maxY);
            if (rb.linearVelocityY > 0) rb.linearVelocityY = 0;
        }
        else if (rb.position.y < minY)
        {
            rb.position = new Vector2(rb.position.x, minY);
            if (rb.linearVelocityY < 0) rb.linearVelocityY = 0;
        }

        distanceToPlayer = (selfPos - playerPos).magnitude;

        if (repositioning)
        {
            return;
        }

        //Ataque
        if (distanceToPlayer <= stopingDistance)
        {
            rb.linearVelocity = new Vector2(0, 0);
            if (followCoroutine != null)
            {
                StopCoroutine(followCoroutine);
                followCoroutine = null;
                animator.SetBool("isRunning", false);
                animator.SetBool("isWalking", false);
            }

            if (!isRanged)
            {
                if (lM.meleeEnemiesAttacking <  lM.maxMeleeEnemiesAttacking && attacking == false && canMove == true)
                {
                    StartCoroutine(AttackCoroutine());
                    //Debug.Log(lM.meleeEnemiesAttacking);

                }
            }
            else if (isRanged)
            {
                if(lM.rangedEnemiesAttacking < lM.maxRangedEnemiesAttacking && attacking == false && canMove == true)
                {
                    StartCoroutine(AttackCoroutine());
                }
            }

            return;
        }

        //Reactivación del movimiento tras atacar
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

        //Detección del collider de visión
        if (detectionCollider.IsTouching(other))
        {
            if (other.gameObject.tag == "Player" && playerDetected == false)
            {
                Debug.Log("Player detected");
                player = other.gameObject;
                DetectPlayer();
                playerDetected = true;
            }
        }

        //Detección del collider 
        if (attackCollider.IsTouching(other))
        {
            if(other.gameObject.tag == "Player")
            {
                Debug.Log("Ahí te di mamarracho");
            }
        }
    }

    private void DetectPlayer()
    {
        followCoroutine = StartCoroutine(FollowingPlayerCoroutine());
        StartCoroutine(AimToPlayerCoroutine());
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
            //Si no está atacando, se mueve hacia el player
            if (!attacking && canMove)
            {
                Vector2 toPlayer = (Vector2)player.transform.position - rb.position;
                float distance = toPlayer.magnitude; 

                if (distance <= stopingDistance)
                {
                    rb.linearVelocity = Vector2.zero;
                }
                else
                {
                    if(distanceToPlayer <= slowingDistance)
                    {
                        rb.linearVelocity = toPlayer.normalized * walkSpeed;
                        animator.SetBool("isWalking", true);
                        animator.SetBool("isRunning", false);
                    }
                    else
                    {
                        rb.linearVelocity = toPlayer.normalized * runSpeed;
                        animator.SetBool("isRunning", true);
                        animator.SetBool("isWalking", false);
                    }
                }
            }

            yield return wait;
        }
    }

    private IEnumerator AimToPlayerCoroutine()
    {
        var wait = new WaitForSeconds(updateInterval);

        while (true)
        {
            //Los enemigos a distancia siempre apuntan al player
            if (projectileSpawn != null)
            {
                Vector2 direction = (Vector2)player.transform.position - (Vector2)projectileSpawn.position;
                projectileSpawn.right = direction;
            }

            yield return wait;
        }
    }

    private IEnumerator AttackCoroutine() //Mientras no tengamos enemigos con animaciones, se tendría que sustituir por animation events
    {
        attacking = true;
        if (!isRanged)
        {
            lM.meleeEnemiesAttacking += 1;
        }
        else if (isRanged)
        {
            lM.rangedEnemiesAttacking += 1;
        }
        Attack(); //Se tendria que activar la animación
        yield return new WaitForSeconds(attackTime);
        Attack(); //Se tendría que quitar cuando esté puesta la animación
        attacking = false;
        if (!isRanged)
        {
            lM.meleeEnemiesAttacking -= 1;
            StartCoroutine(RetreatCoroutine());
        }
        else if (isRanged)
        {
            lM.rangedEnemiesAttacking -= 1;
        }
    }

    public void Attack() //Se tendría que llamar en Animation Event
    {
        if (!isRanged)
        {
           if(attackColliderObject.activeSelf == false)
            {
                attackColliderObject.SetActive(true);
            }
            else
            {
                attackColliderObject.SetActive(false);
            }
        }
        else if (isRanged)
        {
            Instantiate(projectile, projectileSpawn.position, projectileSpawn.rotation);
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
            if (!isRanged) lM.meleeEnemiesAttacking--;
            else if (isRanged) lM.rangedEnemiesAttacking--;
            attacking = false;
        }
        if (repositioning)
        {
            repositioning = false;
        }
        attackColliderObject.SetActive(false);
        rb.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().isTrigger = true;
    }

    private IEnumerator RetreatCoroutine()
    {
        repositioning = true;
        animator.SetBool("isWalking", true);
        animator.SetBool("isRunning", false);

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
        animator.SetBool("isWalking", false);
        animator.SetBool("isRunning", false);
    }

    public void GetStunned()
    {
        StopAllCoroutines();
        canMove = false;
        attacking = false;
        repositioning = false;
        Invoke("StopStun", stunTime);
    }

    public void StopStun()
    {
        canMove = true;
    }

    //Visualizar collider de ataque
    private void OnDrawGizmos()
    {
        if (!attackColliderObject.activeSelf) return;

        Gizmos.color = Color.red;
        Transform t = attackColliderObject.transform;
        Gizmos.matrix = t.localToWorldMatrix;

        BoxCollider2D col = attackColliderObject.GetComponent<BoxCollider2D>();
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