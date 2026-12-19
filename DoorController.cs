using UnityEngine;
using UnityEngine.AI;

public class DoorController : MonoBehaviour
{
    public Transform doorPanel;
    public float openAngle = 90f;
    public float rotationSpeed = 180f;

    public NavMeshObstacle doorObstacle;

    private Quaternion closedRotation;
    private Quaternion targetRotation;
    private bool isOpen;

    void Start()
    {
        if (doorPanel == null)
            return;

        closedRotation = doorPanel.localRotation;
        targetRotation = closedRotation;

        if (doorObstacle != null)
        {
            doorObstacle.carving = true;
            doorObstacle.carveOnlyStationary = true;
            doorObstacle.enabled = false;
        }
    }

    void Update()
    {
        if (doorPanel == null)
            return;

        doorPanel.localRotation = Quaternion.RotateTowards(
            doorPanel.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );

        if (doorObstacle != null)
        {
            bool fullyOpen = isOpen &&
                Quaternion.Angle(
                    doorPanel.localRotation,
                    targetRotation
                ) < 0.1f;

            doorObstacle.enabled = fullyOpen;
        }
    }

    public void OpenForGuard()
    {
        if (!isOpen)
        {
            Interact();
        }
    }

    public bool IsOpen()
    {
        return isOpen;
    }

    public void Interact()
    {
        if (isOpen)
        {
            targetRotation = closedRotation;
        }
        else
        {
            targetRotation = Quaternion.Euler(0, -openAngle, 0)
                * closedRotation;
        }

        isOpen = !isOpen;

        if (doorObstacle != null)
            doorObstacle.enabled = false;
    }
}