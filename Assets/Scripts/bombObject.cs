using UnityEngine;

public class bombObject : MonoBehaviour
{
    public float expansionSpeed;
    public Vector3 maxScale;
    public float time;
    public float despawnTime;

    void Update()
    {
        transform.localScale += maxScale * expansionSpeed * Time.deltaTime;
        Timer();
    }
    public void Timer()
    {
        time += Time.deltaTime;
        if (time > despawnTime)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
        }
    }
}
