using System.Collections.Generic;
using UnityEngine;

public class GunPickup : MonoBehaviour
{
    public int gunID;
    public List<Sprite> gunImage = new List<Sprite>();
    public List<Gun> guns = new List<Gun>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<SpriteRenderer>().sprite = gunImage[gunID];
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (!collision.GetComponent<Shoot>().guns.Contains(guns[gunID]))
            {
                collision.GetComponent<Shoot>().guns.Add(guns[gunID]);
                if (collision.GetComponent<Shoot>().guns.Count > 1)
                {
                    collision.GetComponent<Shoot>().leftGunIndex++;
                    collision.GetComponent<Shoot>().rightGunIndex++;
                }
            }
            if (collision.GetComponent<Shoot>().guns.Contains(guns[gunID]))
            {
                int index = collision.GetComponent<Shoot>().guns.IndexOf(guns[gunID]);
                if (collision.GetComponent<Shoot>().leftGunIndex == gunID)
                {
                    collision.GetComponent<Shoot>().guns[index].leftGunAmmo += 25;
                }
                if (collision.GetComponent<Shoot>().rightGunIndex == gunID)
                {
                    collision.GetComponent<Shoot>().guns[index].rightGunAmmo += 25;
                }
            }
            Destroy(this.gameObject);
        }
    }
}
