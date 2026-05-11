using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healthValue;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if(collision.GetComponent<PlayerHealth>().health < collision.GetComponent<PlayerHealth>().maxHealth)
            {
                collision.GetComponent<PlayerHealth>().health += healthValue;
                Destroy(this.gameObject);
            }
        }
    }
}
