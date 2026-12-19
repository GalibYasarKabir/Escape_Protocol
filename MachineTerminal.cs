using UnityEngine;

public class MachineTerminal : MonoBehaviour
{
    public FinalExitDoor finalDoor;

    public void Interact()
    {
        if (finalDoor == null)
        {
            Debug.LogWarning("Assign the exit door to this terminal.");
            return;
        }

        if (finalDoor.IsUnlocked())
            return;

        finalDoor.Interact();
    }
}