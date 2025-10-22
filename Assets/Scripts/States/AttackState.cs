using System.Collections;
using UnityEngine;

public class AttackState : StateMachineBehaviour
{
    Transform player;
    PlayerStats playerStats;
    Enemy enemy;
    AudioManager audioManager;

    float attackRange = 1.5f;
    float attackCooldown = 3f;
    float nextAttackTime = 0f;
    int baseDamage = 10;
    bool hasAttacked = false;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerStats = player.GetComponent<PlayerStats>();
        enemy = animator.GetComponent<Enemy>();
        audioManager = AudioManager.instance;

        hasAttacked = false;

        Debug.Log("Keeping Combat Music in AttackState");
        audioManager.PlayCombatMusic();
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.transform.LookAt(player);
        float distance = Vector3.Distance(player.position, animator.transform.position);

        if (distance > attackRange)
        {

        }
        else
        {
            if (!hasAttacked && Time.time >= nextAttackTime)
            {
                int attackType = Random.Range(0, 2);
                if (attackType == 0)
                {
                    animator.SetTrigger("Punch");
                }
                else
                {
                    animator.SetTrigger("Kick");
                }

                AttackPlayer(attackType);
                nextAttackTime = Time.time + attackCooldown;
                hasAttacked = true;
            }
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
    }

    void AttackPlayer(int attackType)
    {
        if (playerStats != null)
        {
            int finalDamage = baseDamage * (attackType == 0 ? 2 : 3);
            playerStats.TakeDamage(finalDamage);
        }
    }
}
