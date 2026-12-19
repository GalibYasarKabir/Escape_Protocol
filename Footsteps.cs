using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(AudioSource))]
public class Footsteps : MonoBehaviour
{
    public AudioClip[] footstepClips;
    public float walkInterval = 0.5f;
    public float runInterval = 0.3f;

    private AudioSource audioSource;
    private NavMeshAgent agent;
    private SecurityGuardAI guardAI;
    private CharacterController controller;
    private PlayerMovement playerMovement;
    private float stepTimer;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        agent = GetComponent<NavMeshAgent>();
        guardAI = GetComponent<SecurityGuardAI>();
        controller = GetComponent<CharacterController>();
        playerMovement = GetComponent<PlayerMovement>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.Stop();
    }

    void LateUpdate()
    {
        bool moving = false;
        bool running = false;

        if (Time.timeScale > 0f)
        {
            if (guardAI != null && guardAI.isActiveAndEnabled &&
                agent != null && agent.isActiveAndEnabled &&
                agent.isOnNavMesh && !agent.isStopped)
            {
                moving = agent.velocity.sqrMagnitude > 0.01f;

                running = agent.speed >
                    (guardAI.patrolSpeed + guardAI.chaseSpeed) * 0.5f;
            }
            else if (playerMovement != null &&
                     playerMovement.isActiveAndEnabled &&
                     controller != null && controller.enabled &&
                     controller.isGrounded)
            {
                Vector3 velocity = controller.velocity;
                velocity.y = 0f;
                moving = velocity.sqrMagnitude > 0.01f;
            }
        }

        if (!moving)
        {
            StopFootsteps();
            return;
        }

        if (footstepClips == null || footstepClips.Length == 0)
            return;

        float interval = running ? runInterval : walkInterval;
        stepTimer = Mathf.Min(stepTimer, interval);
        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            AudioClip clip =
                footstepClips[Random.Range(0, footstepClips.Length)];

            if (clip != null)
                audioSource.PlayOneShot(clip);

            stepTimer = interval;
        }
    }

    void StopFootsteps()
    {
        stepTimer = 0f;

        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();
    }

    void OnDisable()
    {
        StopFootsteps();
    }
}