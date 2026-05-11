using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Transform direction;
    public float speed;
    public int damage;
    private float time;
    public float angle;
    public bool penetrate;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = (direction.position - transform.position).normalized * speed;
        Vector2 point = new Vector2(0, 0);
        point.x = direction.position.x - transform.position.x;
        point.y = direction.position.y - transform.position.y;
        angle = Mathf.Atan2(point.y, point.x) * Mathf.Rad2Deg;
        angle = angle - 90f;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        //Rigidbody2D rb = GetComponent<Rigidbody2D>();
        //rb.AddForce(transform.up * speed);
        Timer();
    }

    public void Timer()
    {
        time += Time.deltaTime;
        if(time > 2f)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Wall"))
        {
            Destroy(this.gameObject);
        }
        if(collision.CompareTag("Enemy"))
        {
            collision.GetComponent<BasicEnemy>().health = collision.GetComponent<BasicEnemy>().health - damage;
            if (!penetrate)
            {
                Destroy(this.gameObject);
            }
        }
    }
}
