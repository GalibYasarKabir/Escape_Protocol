using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class SecurityGuardAI : MonoBehaviour
{
    public Transform player;
    public Transform pointA;
    public Transform pointB;
    public GameOverManager gameOverManager;

    public float patrolSpeed = 2f;
    public float chaseSpeed = 3.5f;
    public float detectionRange = 6f;
    public float catchDistance = 1.8f;
    public float doorDetectionDistance = 2f;

    public float loseSightDelay = 3f;
    public float fieldOfView = 90f;
    public TMP_Text guardAlertText;

    private NavMeshAgent agent;
    private Transform currentPoint;
    private bool playerCaught = false;
    private bool isChasing = false;
    private float timeWithoutSight = 0f;
    private float lostAlertTimer = 0f;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        currentPoint = pointA;

        if (guardAlertText != null)
        {
           
        }
    }

    void Update()
    {
        if (playerCaught || player == null ||
            pointA == null || pointB == null ||
            agent == null || !agent.isOnNavMesh)
            return;

        float distance = Vector3.Distance(
            transform.position, player.position
        );

        bool canSeePlayer = CanSeePlayer();

        if (!isChasing && canSeePlayer)
        {
            isChasing = true;
            timeWithoutSight = 0f;

            Debug.Log("GUARD ALERTED! CHASING PLAYER!");
        }

        if (isChasing)
        {
            if (HasClearSight())
            {
                timeWithoutSight = 0f;
            }
            else
            {
                timeWithoutSight += Time.deltaTime;

                if (timeWithoutSight >= loseSightDelay)
                {
                    isChasing = false;
                    timeWithoutSight = 0f;

                    Debug.Log("GUARD LOST PLAYER! RETURNING TO PATROL.");
                    lostAlertTimer = 2f;
                }
            }
        }

        if (isChasing)
        {
            if (distance <= catchDistance && HasClearSight())
            {
                playerCaught = true;

                Debug.Log("GUARD CAUGHT PLAYER!");

                if (gameOverManager != null)
                    gameOverManager.ShowGameOver();

                agent.isStopped = true;
                return;
            }

            MoveTo(player.position, chaseSpeed);
        }
        else
        {
            MoveTo(currentPoint.position, patrolSpeed);

            if (!agent.pathPending &&
                agent.remainingDistance <= 0.5f)
            {
                currentPoint = currentPoint == pointA
                    ? pointB : pointA;
            }
        }

        CheckForDoor();
    }

    bool CanSeePlayer()
    {
        Vector3 directionToPlayer = player.position - transform.position;

        if (directionToPlayer.magnitude > detectionRange)
            return false;

        directionToPlayer.y = 0f;

        float angle = Vector3.Angle(
            transform.forward, directionToPlayer
        );

        if (angle > fieldOfView * 0.5f)
            return false;

        return HasClearSight();
    }

    bool HasClearSight()
    {
        Vector3 guardEyes = transform.position + Vector3.up * 0.5f;
        Vector3 playerTarget = player.position + Vector3.up * 0.5f;

        Vector3 direction = playerTarget - guardEyes;
        float distance = direction.magnitude;

        if (Physics.Raycast(
            guardEyes,
            direction.normalized,
            out RaycastHit hit,
            distance + 0.1f))
        {
            return hit.collider.GetComponentInParent<PlayerInventory>() != null;
        }

        return false;
    }

    void CheckForDoor()
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;

        if (Physics.Raycast(
            origin,
            transform.forward,
            out RaycastHit hit,
            doorDetectionDistance))
        {
            DoorController door =
                hit.collider.GetComponentInParent<DoorController>();

            if (door != null)
                door.OpenForGuard();
        }
    }
    void LateUpdate()
    {
        if (guardAlertText == null)
            return;

        if (playerCaught || Time.timeScale == 0f)
        {
            guardAlertText.gameObject.SetActive(false);
            return;
        }

        if (isChasing)
        {
            lostAlertTimer = 0f;

            guardAlertText.text = "You've been spotted. Hide!";
            guardAlertText.color = Color.red;
            guardAlertText.gameObject.SetActive(true);
        }
        else if (lostAlertTimer > 0f)
        {
            lostAlertTimer -= Time.deltaTime;

            guardAlertText.text = "Guard lost you.";
            guardAlertText.color = Color.green;
            guardAlertText.gameObject.SetActive(true);
        }
        else
        {
            guardAlertText.gameObject.SetActive(false);
        }
    }

    void MoveTo(Vector3 destination, float speed)
    {
        agent.speed = speed;
        agent.SetDestination(destination);
    }
}