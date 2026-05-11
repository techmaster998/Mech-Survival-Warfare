using UnityEngine;

public class EndLevel : MonoBehaviour
{
    public GameObject winUI;
    public StartGame startGame;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            winUI.SetActive(true);
            startGame.win = true;
        }
    }
}
