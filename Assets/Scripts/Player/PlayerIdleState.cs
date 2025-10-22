using UnityEngine;

public class PlayerIdleState : StateMachineBehaviour
{
    private float idleTime = 0f;
    private float idleThreshold = 15f;
    private bool isTriggered = false;

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        idleTime += Time.deltaTime;
        // Debug.Log("Idle Time: " + idleTime);

        if (idleTime >= idleThreshold && !isTriggered)
        {
            isTriggered = true;
            int randomAnim = Random.Range(0, 2);
            string triggerName = randomAnim == 0 ? "LookAround" : "BackPain";
            Debug.Log("Triggering: " + triggerName);
            animator.SetTrigger(triggerName);
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        idleTime = 0f;
        isTriggered = false;
        // Debug.Log("Reset Idle Behaviour");
    }
}
