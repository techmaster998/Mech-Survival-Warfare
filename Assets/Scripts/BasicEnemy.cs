using System.Collections;
using UnityEngine;

public class BasicEnemy : MonoBehaviour
{
    public Transform target;
    public float speed;
    public Rigidbody2D rb;
    public int health;
    public bool inTrigger;
    public bool wait;

    public float detectRange;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(target != null)
        {
            CheckDistance();
        }
        if (health <= 0)
        {
            Destroy(this.gameObject);
        }
        if (inTrigger && !wait)
        {
            DealDamage();
        }
    }

    public void CheckDistance()
    {
        if(Vector3.Distance(target.position, transform.position) > detectRange)
        {
            return;
        }
        if(Vector3.Distance(target.position, transform.position) < detectRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        }
    }

    public void DealDamage()
    {
        target.GetComponent<PlayerHealth>().health = target.GetComponent<PlayerHealth>().health - 1;
        StartCoroutine(WaitToDealDamage());
    }

    public IEnumerator WaitToDealDamage()
    {
        wait = true;
        yield return new WaitForSeconds(1f);
        wait = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inTrigger = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inTrigger = false;
        }
    }
}
