using UnityEngine;

public class EnemyAnimationScript : MonoBehaviour
{
    //Script necesario en el Sprite del enemy para llamar a las funciones dentro de EnemyController desde AnimationEvents
    [SerializeField] private AudioClip swordDraw;
    [SerializeField] private AudioClip gunPickUp;
    [SerializeField] private AudioClip[] steps;
    [SerializeField] private float stepsVolume = 0.1f;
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

    public void PlaySwordDraw()
    {
        AudioManager.instance.PlaySFX(swordDraw, transform.position, 0.1f);
    }

    public void PlayGunPickUp()
    {
        AudioManager.instance.PlaySFX(gunPickUp, transform.position, 0.5f);
    }

    public void PlaySteps(int stepIndex)
    {
        AudioManager.instance.PlaySFX(steps[stepIndex - 1], transform.position, stepsVolume);
    }
}
