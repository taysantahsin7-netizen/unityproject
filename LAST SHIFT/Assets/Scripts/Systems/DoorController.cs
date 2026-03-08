using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Vector3 openPosition;
    public Vector3 closedPosition;

    public float speed = 5f;
    private bool isClosed = false;

    void Update()
    {
        Vector3 target = isClosed ? closedPosition : openPosition;
        transform.localPosition = Vector3.Lerp(transform.localPosition, target, Time.deltaTime * speed);
    }

    public void Interact()
    {
        isClosed = !isClosed;
    }
}