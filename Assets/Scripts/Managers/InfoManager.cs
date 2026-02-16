using TMPro;
using UnityEngine;

public class InfoManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TopDownBallController player;
    [SerializeField] private ExperienceManager experienceManager;
    [SerializeField] private WaveManager waveManager;
    [Header("On Screen Info")]
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI levelText;
    [Header("Other")]
    private float _playerHealth;
    private void Update()
    {
        //Make sure each on-screen piece of info matches
        _playerHealth = player.playerHealth;
        healthText.text = _playerHealth.ToString() + "/" + player.playerMaxHealth.ToString();
        timerText.text = waveManager.timeString;
        waveText.text = "Wave " + waveManager.wave.ToString();
        levelText.text = "Level " + experienceManager.playerLevel.ToString();
    }
}
