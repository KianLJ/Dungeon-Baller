using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.iOS;
using UnityEngine.SceneManagement;

public class DeathScreen : MonoBehaviour
{
    public GameObject canvas;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private TextMeshProUGUI survivedText;
    private void Awake()
    {
        canvas.SetActive(false);
    }

    public void SurvivedUpdate()
    {
        survivedText.text = "You Survived For " + waveManager.minutes + " Minute(s) " + waveManager.seconds + " Seconds.";
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void Retry()
    {
        SceneManager.LoadScene(1);
    }

    public void Quit()
    {
        Application.Quit();
    }
}