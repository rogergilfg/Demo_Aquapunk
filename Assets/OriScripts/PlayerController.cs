using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField]
    private float currentHealth;
    [SerializeField]
    private float maxHealth;
    [SerializeField]
    private float currentAq;    //Aq = mana, lo he puesto por aquatista
    [SerializeField]
    private float maxAq;
    public bool canMove;
    

    [Header("Movement")]
    [SerializeField]
    private float speed;

    private float moveInputX;
    private float moveInputY;

    [Header("Attack")]
    [SerializeField]
    private GameObject attackCollider; //Provisional

    [SerializeField] 
    private float comboWindow = 0.35f;      //Tiempo en el que puedes encadenar el siguiente
    [SerializeField] 
    private float endCooldown = 0.3f;       //Pausa al terminar el combo antes de poder atacar de nuevo

    private int combo;
    private bool canAttack = true;
    [SerializeField]
    private float damage = 10f;
    [SerializeField]
    private float currentDamage;
    [SerializeField]
    private float attackTimer;
    [SerializeField]
    private float comboTimer;

    [SerializeField]
    private float timerAttack1;
    [SerializeField]
    private float timerAttack2;
    [SerializeField]
    private float timerAttack3;

    [Header("Skills")]
    [SerializeField]
    private float costeSkill1;
    [SerializeField]
    private bool boost;
    [SerializeField]
    private float damageBoost;
    [SerializeField]
    private float durationSkill1;
    [SerializeField]
    private float cooldownSkill1;
    [SerializeField]
    private float extraAttackTime; //Tiempo que ralentiza los ataques, equilibrado



    [SerializeField]
    private float costeSkill2;




    [Header("Other")]
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        canMove = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (combo == 0)
        {
            //player mira a donde camina
            if (moveInputX > 0)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
            else if (moveInputX < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
        }


        // Pegando
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;

            if (attackTimer <= 0f)
            {
                attackCollider.SetActive(false);

                if (combo >= 3)
                {
                    comboTimer = endCooldown;           // combo completo pequeño cooldown
                }
                else
                {
                    canAttack = true;                   // se puede encadenar el siguiente
                    comboTimer = comboWindow;
                }
            }
        }
        // Ventana de combo pa encadenar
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


        //cooldown de la skill 1
        if (boost == true)
        {
            cooldownSkill1 -= Time.deltaTime;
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
            //Tiempos Provisionales, se tendrá que ver con la animación
               
            if (canAttack == true)
            { 
                
                canAttack = false;
                canMove = false;
                combo++;

                switch (combo)
                {
                case 1:
                    currentDamage = damage + 3;
                        if (boost == false)
                        {

                            attackTimer = timerAttack1;
                            Debug.Log("Attack1");

                        }
                        else if (boost == true)
                        {
                            currentDamage += damageBoost;
                            attackTimer = timerAttack1 + extraAttackTime;
                            Debug.Log("Attack1Boosted");

                        }

                        break;

                case 2:
                    currentDamage = damage + 5;
                        if (boost == false)
                        {
                            attackTimer = timerAttack2;
                            Debug.Log("Attack2");

                        }
                        else if (boost == true)
                        {
                            currentDamage += damageBoost;
                            attackTimer = timerAttack2 + extraAttackTime;
                            Debug.Log("Attack2Boosted");

                        }

                        break;

                    case 3:
                    currentDamage = damage + 10;
                        if (boost == false)
                        {
                            attackTimer = timerAttack3;
                            Debug.Log("Attack3");

                        }
                        else if (boost == true)
                        {
                            currentDamage += damageBoost;
                            attackTimer = timerAttack3 + extraAttackTime;
                            Debug.Log("Attack3Boosted");

                        }

                        break;
                }
                attackCollider.SetActive(true);

            }
        }
    }

    private void OnSkill1(InputValue value)
    {
        if (value.isPressed)
        {
            if (cooldownSkill1 > 0)
            {
                Debug.Log("Skill1 en cooldown");
                return;
            }
            else if (boost == true)
            {
                Debug.Log("Ya tienes el boost activo");
                return;
            }
            else if (currentAq < costeSkill1)
            {
                Debug.Log("No tienes suficiente Aq");
                return;
            }
            else 
            {
                currentAq -= costeSkill1;
                boost = true;
                Debug.Log("Skill1");
                
            }


        }
    }

    private void OnSkill2(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("Skill2");
        }
    }

   
}




























