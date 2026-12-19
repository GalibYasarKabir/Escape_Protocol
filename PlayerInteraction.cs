using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3f;

    void Update()
    {
        if (Keyboard.current == null ||
            !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            MachineTerminal terminal =
                hit.collider.GetComponentInParent<MachineTerminal>();

            if (terminal != null)
            {
                terminal.Interact();
                return;
            }

            DoorController door =
                hit.collider.GetComponentInParent<DoorController>();

            if (door != null)
            {
                door.Interact();
                return;
            }

            ComponentPickup component =
                hit.collider.GetComponentInParent<ComponentPickup>();

            if (component != null)
            {
                component.Interact();
            }
        }
    }
}