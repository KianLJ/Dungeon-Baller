using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI upgradeName;
    [SerializeField] private TextMeshProUGUI upgradeDescription;
    [SerializeField] private Image upgradeIcon;
    [SerializeField] public int upgradeID;

    public void RevealData(string name, string description, Sprite icon, int ID)
    {
        upgradeName.text = name;
        upgradeDescription.text = description;
        upgradeIcon.sprite = icon;
        upgradeID = ID;
    }
    
    
}
