using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Upgrade Database")]
    private List<UpgradeData> selectedUpgrades = new List<UpgradeData>();
    [SerializeField] private List<UpgradeData> allUpgrades;

    [Header("Fallback Upgrade (When Fully Maxed)")]
    [SerializeField] private StatUpgrade fallbackHealUpgrade;

    [Header("Level setting")]
    [SerializeField] private int curentLevel = 1;
    [SerializeField] private int currentEXP = 0;
    [SerializeField] private int expToNextLevel;

    [Header("UI Ref")]
    [SerializeField] private Image expBarFill;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private GameObject levelUpPanel;
    [SerializeField] private Button[] cardButtons; 
    [SerializeField] private TextMeshProUGUI[] cardNames;     
    [SerializeField] private TextMeshProUGUI[] cardDescriptions; 
    [SerializeField] private Image[] cardIcons;

    [SerializeField] private TextMeshProUGUI[] cardLevelTexts;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        CalculateNextLevelExp();
        UpdateEXPBar();
        UpdateLevelText();

        levelUpPanel.SetActive(false);
    }

    void CalculateNextLevelExp()
    {
        expToNextLevel = 30 + curentLevel * 10;
    }

    public void AddEXP(int exp)
    {
        currentEXP += exp;

        while (currentEXP >= expToNextLevel) LevelUP();

        UpdateEXPBar();
    }

    void LevelUP()
    {
        curentLevel++;
        currentEXP -= expToNextLevel;

        if (LevelManager.Instance != null) LevelManager.Instance.ShowLevelUpUI();

        CalculateNextLevelExp();
        UpdateLevelText();
    }

    void UpdateEXPBar()
    {
        if (expBarFill != null) expBarFill.fillAmount = (float)currentEXP / expToNextLevel;
    }

    void UpdateLevelText()
    {
        if (levelText != null)
        {
            levelText.text = "LV. " + curentLevel.ToString();
        }
    }

    public void ShowLevelUpUI()
    {
        Time.timeScale = 0f;
        levelUpPanel.SetActive(true);

        RollUpgrade();
    }

    private void RollUpgrade()
    {
        selectedUpgrades.Clear();
        List<UpgradeData> availablePool = new List<UpgradeData>();
        List<UpgradeData> newWeaponPool = new List<UpgradeData>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerInventory inventory = player.GetComponent<PlayerInventory>();

        bool isWeaponMilestone = (curentLevel % 5 == 0);

        foreach (UpgradeData upgrade in allUpgrades)
        {
            int currentLevel = inventory.GetUpgradeLevel(upgrade);

            if (currentLevel < upgrade.maxLevel && inventory.CanAddNewUpgrade(upgrade))
            {
                bool isNewWeapon = (upgrade is WeaponUpgrade && currentLevel == 0);

                if (isNewWeapon)
                {
                    newWeaponPool.Add(upgrade);
                }
                else
                {
                    availablePool.Add(upgrade);
                }
            }
        }

        bool forceNewWeapon = (curentLevel % 5 == 0) && (newWeaponPool.Count > 0);
        UpgradeData guaranteedWeapon = null;
        
        if (forceNewWeapon)
        {
            int index = Random.Range(0, newWeaponPool.Count);
            guaranteedWeapon = newWeaponPool[index];
            newWeaponPool.RemoveAt(index);
        }
        if (isWeaponMilestone)
        {
            availablePool.AddRange(newWeaponPool);
        }

        // Random upgrade
        for (int i = 0; i < 3; i++)
        {
            UpgradeData pickedUpgrade = null;

            if (i == 0 && forceNewWeapon && guaranteedWeapon != null)
            {
                pickedUpgrade = guaranteedWeapon;
            }
            else if (availablePool.Count > 0)
            {
                int randomIndex = Random.Range(0, availablePool.Count);
                pickedUpgrade = availablePool[randomIndex];
                availablePool.RemoveAt(randomIndex);
            }
            else if (fallbackHealUpgrade != null)
            {
                pickedUpgrade = fallbackHealUpgrade;
            }
            else
            {
                cardButtons[i].gameObject.SetActive(false);
                continue;
            }

            cardButtons[i].gameObject.SetActive(true);
            selectedUpgrades.Add(pickedUpgrade);

            cardNames[i].text = pickedUpgrade.upgradeName;
            cardDescriptions[i].text = pickedUpgrade.description;
            if (pickedUpgrade.icon != null) cardIcons[i].sprite = pickedUpgrade.icon;

            int currentLevel = inventory.GetUpgradeLevel(pickedUpgrade);

            if (pickedUpgrade is WeaponUpgrade weaponUpgrade && currentLevel > 0)
            {
                int nextLevelIndex = currentLevel - 1;
                if (nextLevelIndex < weaponUpgrade.levelBonuses.Length)
                {
                    cardDescriptions[i].text = weaponUpgrade.levelBonuses[nextLevelIndex].levelDescription;
                }
                else
                {
                    cardDescriptions[i].text = "Max Level!";
                }
            }
            else
            {
                cardDescriptions[i].text = pickedUpgrade.description;
            }

            if (pickedUpgrade == fallbackHealUpgrade)
            {
                cardLevelTexts[i].color = Color.green;
                cardLevelTexts[i].text = "Heal";
            }

            if (currentLevel == 0)
            {
                cardLevelTexts[i].color = Color.yellow;
                cardLevelTexts[i].text = "New!";
            }
            else
            {
                cardLevelTexts[i].color = Color.black;
                cardLevelTexts[i].text = "Lv. " + (currentLevel + 1).ToString();
            }

            int buttonIndex = i;
            cardButtons[i].onClick.RemoveAllListeners();
            cardButtons[i].onClick.AddListener(() => OnUpgradeSelected(selectedUpgrades[buttonIndex]));
        }
    }

    private void OnUpgradeSelected(UpgradeData upgrade)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (upgrade != fallbackHealUpgrade)
        {
            PlayerInventory inventory = player.GetComponent<PlayerInventory>();
            if (inventory != null)
            {
                inventory.AddUpgrade(upgrade);
            }
        }

        upgrade.ApplyUpgrade(player);

        levelUpPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public int GetCurrentLevel()
    {
        return curentLevel;
    }

}
