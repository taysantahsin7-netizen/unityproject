using UnityEngine;

public class DoorButton : MonoBehaviour
{
    public DoorController door;

    public void Interact()
    {
        door.Interact();
    }
}