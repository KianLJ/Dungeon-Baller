using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class WaveManager : MonoBehaviour
{
    [Header("Wave Details")]
    public float timer;
    public string timeString;
    public float wave = 1;
    [Header("Other")]
    public float minutes;
    public float seconds;
    [SerializeField] private EnemySpawner enemySpawner;
    
    private void Start()
    {
        //Begin counting waves
        StartCoroutine(WaveTimer());
    }

    private void Update()
    {
        //Increase the wave timer 
        timer += Time.deltaTime;
        //update the timer string and format correctly
        TimeSpan time = TimeSpan.FromSeconds(timer);
        timeString = time.ToString(@"mm\:ss");
        //Update the minutes and seconds for the death screen
        minutes = (int)time.TotalMinutes;
        seconds = (int)time.TotalSeconds;
    }

    private void NewWave()
    {
        //Once a minute has passed, make the game harder
        wave += 1;
        enemySpawner.maxEnemies = Mathf.FloorToInt(enemySpawner.maxEnemies * 1.35f);
        enemySpawner.spawnAmount = Mathf.CeilToInt(enemySpawner.spawnAmount * 1.5f);
        enemySpawner.spawnRate *= 0.9f;
    }

    private IEnumerator WaveTimer()
    {
        //Every 60 seconds, increase the wave and start a new one
        yield return new WaitForSeconds(60);
        NewWave();
        StartCoroutine(WaveTimer());
    }
}
