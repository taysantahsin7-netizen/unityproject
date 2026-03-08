using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public float distance = 3f;

    private DarkCoverToggle currentCover;

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distance))
        {
            // KAPI BUTONU (tek týk)
            if (Input.GetMouseButtonDown(0))
            {
                hit.collider.SendMessage("Interact", SendMessageOptions.DontRequireReceiver);
            }

            // IÞIK / DARK COVER (basýlý tutma)
            DarkCoverToggle cover = hit.collider.GetComponent<DarkCoverToggle>();

            if (cover != null)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    currentCover = cover;
                    currentCover.LightOn();
                }

                if (Input.GetMouseButtonUp(0) && currentCover != null)
                {
                    currentCover.LightOff();
                    currentCover = null;
                }
            }
        }

        // Mouse baþka yerde býrakýlýrsa yine kapat
        if (Input.GetMouseButtonUp(0) && currentCover != null)
        {
            currentCover.LightOff();
            currentCover = null;
        }
    }
}