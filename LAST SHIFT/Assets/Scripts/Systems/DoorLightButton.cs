using UnityEngine;

public class DoorLightButton : MonoBehaviour
{
    public Light doorLight;

    public void LightOn()
    {
        doorLight.enabled = true;
    }

    public void LightOff()
    {
        doorLight.enabled = false;
    }
}