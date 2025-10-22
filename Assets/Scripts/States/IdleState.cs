using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : StateMachineBehaviour
{
    float timer;
    float idleDuration;
    Transform player;
    float chaseRange = 8;
    AudioManager audioManager;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer = 0;
        player = GameObject.FindGameObjectWithTag("Player").transform;
        idleDuration = Random.Range(5, 15);

        audioManager = AudioManager.instance;
        Debug.Log("Switching to Peaceful Music in IdleState");
        audioManager.PlayPeacefulMusic();
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer += Time.deltaTime;
        if (timer > 5 && idleDuration < 10)
        {
            animator.SetBool("IsPatrolling", true);
        }

        if (timer > 10 && idleDuration > 15)
        {
            animator.SetTrigger("Scream");
        }

        float distance = Vector3.Distance(player.position, animator.transform.position);
        if (distance < chaseRange || distance <= 1.5f)
        {
            animator.SetBool("IsChasing", true);
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.ResetTrigger("Scream");
    }
}
