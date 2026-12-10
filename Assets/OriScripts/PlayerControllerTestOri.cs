using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerTestOri : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField] private float currentHealth;
    [SerializeField] private float maxHealth;
    [SerializeField] private float currentAq;    //Aq = mana, lo he puesto por aquatista
    [SerializeField] private float maxAq;
    public bool canMove;

    [Header("Movement")]
    [SerializeField] private float speed;

    private float moveInputX;
    private float moveInputY;

    [Header("Attack")]
    [SerializeField] private GameObject attackCollider; //Provisional
    [Tooltip("Tiempo tras un golpe en el que aún puedes encadenar el siguiente")]
    [SerializeField] private float comboWindow = 0.35f;
    [Tooltip("Pausa al terminar el combo antes de poder atacar de nuevo")]
    [SerializeField] private float endCooldown = 0.3f;

    private int combo;              // 0 = sin combo, 1..3 = golpe actual
    private bool canAttack = true;
    private int currentDamage;      // daño del golpe actual (lo puede leer el collider de ataque)
    private float attackTimer;      // cuenta atrás del golpe activo
    private float comboTimer;       // cuenta atrás de la ventana de combo / cooldown final

    public int CurrentDamage => currentDamage;

    [Header("Other")]
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        canMove = true;
        canAttack = true;
        if (attackCollider != null) attackCollider.SetActive(false);
    }

    void Update()
    {
        //player mira a donde camina (no gira en mitad de un combo)
        if (combo == 0)
        {
            if (moveInputX > 0)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
            else if (moveInputX < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
        }

        // Fase 1: el golpe está activo
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;

            if (attackTimer <= 0f)
            {
                attackCollider.SetActive(false);

                if (combo >= 3)
                {
                    comboTimer = endCooldown;           // combo completo: pequeño cooldown
                }
                else
                {
                    canAttack = true;                   // se puede encadenar el siguiente
                    comboTimer = comboWindow;
                }
            }
        }
        // Fase 2: ventana de combo (o cooldown final)
        else if (comboTimer > 0f)
        {
            comboTimer -= Time.deltaTime;

            if (comboTimer <= 0f)
            {
                combo = 0;          // se acabó el tiempo: reinicia el combo
                canAttack = true;
                canMove = true;
            }
        }
    }

    private void FixedUpdate()
    {
        if (canMove == true)
        {
            rb.linearVelocity = new Vector2(moveInputX * speed, moveInputY * speed);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

    }

    public void OnMove(InputValue value)
    {
        moveInputX = value.Get<Vector2>().x;
        moveInputY = value.Get<Vector2>().y;
    }

    public void OnAttack(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("Attack");

            if (canAttack == true)
            {
                canAttack = false;
                canMove = false;
                combo++;
                comboTimer = 0f;

                switch (combo)
                {
                    case 1:
                        currentDamage = 1;
                        attackTimer = 0.25f;
                        // animator.SetTrigger("Attack1");
                        break;

                    case 2:
                        currentDamage = 1;
                        attackTimer = 0.25f;
                        // animator.SetTrigger("Attack2");
                        break;

                    case 3:
                        currentDamage = 3;      // golpe final, más fuerte y más lento
                        attackTimer = 0.45f;
                        // animator.SetTrigger("Attack3");
                        break;
                }

                attackCollider.SetActive(true);
            }
        }
    }
}
