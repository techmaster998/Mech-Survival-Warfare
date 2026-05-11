using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public List<SpawnEnemy> enemySpawners = new List<SpawnEnemy>();
    public List<HealthSpawner> healthSpawners = new List<HealthSpawner>();
    public List<AmmoSpawner> ammoSpawners = new List<AmmoSpawner>();
    public PlayerMovement player;
    public GameObject playerCam;
    public Shoot shoot;
    public float time;
    public bool start;

    public TMP_Text timerText;
    public TMP_Text timerTextDeath;

    public GameObject deathScreen;
    public GameObject winScreen;
    public TMP_Text timeElapsed;
    public bool win;

    public void Update()
    {
        if (start && player.GetComponent<PlayerHealth>().health > 0 && !win)
        {
            Timer();
        }
        if (win)
        {
            timerText.enabled = false;
            winScreen.SetActive(true);
        }
        if(player.GetComponent<PlayerHealth>().health <= 0)
        {
            timerText.enabled = false;
            deathScreen.SetActive(true);
        }
    }

    public void Survive()
    {
        player.start = true;
        playerCam.SetActive(true);
        shoot.start = true;
        for (int i = 0; i < enemySpawners.Count; i++)
        {
            enemySpawners[i].start = true;
        }
        for (int i = 0; i < healthSpawners.Count; i++)
        {
            healthSpawners[i].start = true;
        }
        for (int i = 0; i < ammoSpawners.Count; i++)
        {
            ammoSpawners[i].start = true;
        }
        start = true;
    }

    public void Timer()
    {
        time += Time.deltaTime;
        var minutes = (int)time / 60;
        var remainingSeconds = (int)(time - minutes * 60);
        timerText.text = minutes.ToString() + ':' + remainingSeconds.ToString("00");
        timerTextDeath.text = minutes.ToString() + ':' + remainingSeconds.ToString("00");
        timeElapsed.text = minutes.ToString() + ':' + remainingSeconds.ToString("00");
    }

    public void Retry()
    {
        SceneManager.LoadScene(0);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
