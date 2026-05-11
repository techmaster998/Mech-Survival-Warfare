using UnityEngine;

public class Focus : MonoBehaviour
{
    public GameObject trackPlayerCam;
    public GameObject focusCam;
    public bool active;

    void Update()
    {
        if (active)
        {
            focusCam.SetActive(true);
        }
        if (!active)
        {
            focusCam.SetActive(false);
        }
    }
}
