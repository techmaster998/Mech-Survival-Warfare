using UnityEngine;

public class OpenDoor : MonoBehaviour
{
    public GameObject door;
    public bool closed;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            door.SetActive(closed);
        }
    }
}
