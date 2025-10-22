using UnityEngine;

public class KickState : StateMachineBehaviour
{
    Transform player;
    PlayerStats playerStats;
    int baseDamage = 10;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerStats = player.GetComponent<PlayerStats>();

        animator.transform.LookAt(player);
        AttackPlayer();
    }

    void AttackPlayer()
    {
        if (playerStats != null)
        {
            int finalDamage = baseDamage * 2;
            playerStats.TakeDamage(finalDamage);
        }
    }
}
