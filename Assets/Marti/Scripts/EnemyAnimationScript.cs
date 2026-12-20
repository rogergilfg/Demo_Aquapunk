using UnityEngine;

public class EnemyAnimationScript : MonoBehaviour
{
    //Script necesario en el Sprite del enemy para llamar a las funciones dentro de EnemyController desde AnimationEvents

    EnemyController enemy;

    void Start()
    {
        enemy = GetComponentInParent<EnemyController>();
    }

    public void Attack()
    {
        enemy.AttackEvent();
    }

    public void DeathParticles()
    {
        enemy.StartAquathystParticles();
    }
}
