using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Level setting")]
    [SerializeField] private int curentLevel = 1;
    [SerializeField] private int currentEXP = 0;
    [SerializeField] private int expToNextLevel;

    [Header("UI Ref")]
    [SerializeField] private Image expBarFill;
    [SerializeField] private TextMeshProUGUI levelText;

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
    }

    void CalculateNextLevelExp()
    {
        expToNextLevel = 30 * curentLevel * 10;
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
}
