using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private PlayerController player;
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
}
