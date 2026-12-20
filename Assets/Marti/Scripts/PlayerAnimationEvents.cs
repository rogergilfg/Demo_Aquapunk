using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private PlayerController player;

    [Header("Audio")]
    [SerializeField] private AudioClip step1;
    [SerializeField] private AudioClip step2;
    [SerializeField] private AudioClip hitHurt;
    [SerializeField] private AudioClip punch1;
    [SerializeField] private AudioClip punch2;
    [SerializeField] private AudioClip kick;
    void Start()
    {
        player = GetComponentInParent<PlayerController>();
    }

    public void StartAttack()
    {
        player.StartAttackEvent();
    }

    public void EndAttack()
    {
        player.EndAttackEvent();
    }

    public void Death()
    {
        player.RespawnEvent();  
    }

    //Audio Events
    
    public void PlayStep1()
    {
        AudioManager.instance.PlaySFX(step1, transform.position);
    }

    public void PlayStep2()
    {
        AudioManager.instance.PlaySFX(step2, transform.position);
    }

    public void PlayHitHurt()
    {
        AudioManager.instance.PlaySFX(hitHurt, transform.position, 0.5f);
    }

    public void PlayPunch1()
    {
        AudioManager.instance.PlaySFX(punch1, transform.position);
    }

    public void PlayPunch2()
    {
        AudioManager.instance.PlaySFX(punch2, transform.position);
    }

    public void PlayKick()
    {
        AudioManager.instance.PlaySFX(kick, transform.position);
    }
}
