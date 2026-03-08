using UnityEngine;

public class DarkCoverToggle : MonoBehaviour
{
    public GameObject darkCover;

    public void LightOn()
    {
        darkCover.SetActive(false);
    }

    public void LightOff()
    {
        darkCover.SetActive(true);
    }
}