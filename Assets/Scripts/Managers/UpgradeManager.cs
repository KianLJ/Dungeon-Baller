using System;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private GameObject canvas;
    
    [SerializeField] private Button upgrade1;
    [SerializeField] private Button upgrade2;
    [SerializeField] private Button upgrade3;
    
    [SerializeField] private Upgrade selectedUpgrade1;
    [SerializeField] private Upgrade selectedUpgrade2;
    [SerializeField] private Upgrade selectedUpgrade3;

    private void Awake()
    {
        canvas.SetActive(false);
    }

    public void RevealUpgrades()
    {
        canvas.SetActive(true);
        Time.timeScale = 0.01f;
    }

    public void ChooseUpgrade()
    {
        canvas.SetActive(false);
        Time.timeScale = 1;

    }
}
