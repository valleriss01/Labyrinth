using UnityEngine;
using UnityEngine.UI;

public class AchievementManager : MonoBehaviour
{
    public Image activeIcon;
    public Image inactiveIcon;
    public Slider progressBar;
    public Text levelText;
    public Button claimButton;

    public int requiredLevels;
    public bool isCompleted;

    private int lastKnownLevels;

    public void UpdateUI()
    {
        int currentLevels = GetCurrentLevels();

        progressBar.value = Mathf.Min(currentLevels - 1, requiredLevels);

        levelText.text = $"Уровень {Mathf.Min(currentLevels - 1, requiredLevels)}/{requiredLevels}";
        
        if (!isCompleted && currentLevels - 1 >= requiredLevels)
        {
            isCompleted = true;
            activeIcon.gameObject.SetActive(false);
            inactiveIcon.gameObject.SetActive(true);
            claimButton.gameObject.SetActive(true);
            SaveProgress();
        }
    }

    private int GetCurrentLevels()
    {
        if (GameManager.instance != null)
        {
            return GameManager.instance.LevelNumber;
        }
        return 0;
    }

    void SaveProgress()
    {
        PlayerPrefs.SetInt(gameObject.name + "_Completed", isCompleted ? 1 : 0);
    }

    void LoadProgress()
    {
        isCompleted = PlayerPrefs.GetInt(gameObject.name + "_Completed", 0) == 1;
    }

    public void ResetAchievements()
    {
        isCompleted = false;
        activeIcon.gameObject.SetActive(true);
        inactiveIcon.gameObject.SetActive(false);
        claimButton.gameObject.SetActive(true);
        progressBar.value = 0;
        levelText.text = $"Уровень 0/{requiredLevels}";
        SaveProgress();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadProgress();
        progressBar.maxValue = requiredLevels;
        lastKnownLevels = GetCurrentLevels();
        UpdateUI();
    }

    // Update is called once per frame
    void Update()
    {
        int currentLevels = GetCurrentLevels();
        if (currentLevels != lastKnownLevels)
        {
            lastKnownLevels = currentLevels;
            UpdateUI();
        }
    }
}
