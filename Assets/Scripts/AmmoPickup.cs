using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public int pickupValue;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<Shoot>().guns[collision.GetComponent<Shoot>().leftGunIndex].leftGunAmmo += pickupValue;
            collision.GetComponent<Shoot>().guns[collision.GetComponent<Shoot>().rightGunIndex].rightGunAmmo += pickupValue;
            Destroy(this.gameObject);
        }
    }
}
