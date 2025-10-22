using UnityEngine;
using UnityEngine.AI;

public class ChaseState : StateMachineBehaviour
{
    NavMeshAgent agent;
    Transform player;
    AudioManager audioManager;

    float chaseRange = 15;
    float attackRange = 1.5f;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent = animator.GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        agent.speed = 3f;
        agent.angularSpeed = 85;

        audioManager = AudioManager.instance;

        Debug.Log("Switching to Combat Music in ChaseState");
        audioManager.PlayCombatMusic();
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent.SetDestination(player.position);
        float distance = Vector3.Distance(player.position, animator.transform.position);

        if (distance > chaseRange)
        {
            animator.SetBool("IsChasing", false);
        }
        else if (distance <= attackRange)
        {
            int attackType = Random.Range(0, 2);
            if (attackType == 0)
            {
                animator.SetTrigger("Kick");
            }
            else
            {
                animator.SetTrigger("Punch");
            }
        }
    }
}
