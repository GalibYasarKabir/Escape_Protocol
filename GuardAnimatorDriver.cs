using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Animator))]
public class GuardAnimatorDriver : MonoBehaviour
{
    [Header("Animator state names")]
    public string idleState = "Idle";
    public string walkState = "Walk";
    public string runState = "Run";

    [Header("Tuning")]
    public float movingThreshold = 0.1f;
    public float fadeTime = 0.15f;
    public float walkClipSpeed = 1.5f;
    public float runClipSpeed = 3.5f;
    public bool matchPlaybackToSpeed = true;

    private Animator animator;
    private NavMeshAgent agent;
    private SecurityGuardAI guardAI;
    private string currentState;

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false;
        agent = GetComponentInParent<NavMeshAgent>();
        guardAI = GetComponentInParent<SecurityGuardAI>();
    }

    void Update()
    {
        string target = idleState;
        float speed = 0f;

        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh && !agent.isStopped)
        {
            speed = agent.velocity.magnitude;
            if (speed > movingThreshold)
            {
                bool running = guardAI != null &&
                               agent.speed > (guardAI.patrolSpeed + guardAI.chaseSpeed) * 0.5f;
                target = running ? runState : walkState;
            }
        }

        if (target != currentState)
        {
            animator.CrossFadeInFixedTime(target, fadeTime);
            currentState = target;
        }

        if (matchPlaybackToSpeed && target != idleState)
        {
            float clipSpeed = target == runState ? runClipSpeed : walkClipSpeed;
            animator.speed = Mathf.Clamp(speed / Mathf.Max(clipSpeed, 0.01f), 0.6f, 1.6f);
        }
        else
        {
            animator.speed = 1f;
        }
    }
}