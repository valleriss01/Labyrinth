using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int LevelNumber = 1;
    [SerializeField] Text LevelNumberText;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public int GetLevelNumber()
    {
        return LevelNumber;
    }

    public void NextLevel()
    {
        LevelNumber++;
        UpdateLevelText();
        PlayerPrefs.SetInt("LevelNumberSave", LevelNumber); //ÒÓı‡ÌÂÌËÂ
        PlayerPrefs.Save();

    }

    private void UpdateLevelText()
    {
        if (LevelNumberText != null)
        {
            LevelNumberText.text = "”–Œ¬≈Õ‹  " + LevelNumber.ToString();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            NextLevel();

            SceneManager.LoadScene("Shop");
        }
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LevelNumber = PlayerPrefs.GetInt("LevelNumberSave", 1);
        UpdateLevelText();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            LevelNumber = 1;
            LevelNumberText.text = "”–Œ¬≈Õ‹  " + LevelNumber.ToString();
            PlayerPrefs.SetInt("LevelNumberSave", LevelNumber);
            PlayerPrefs.Save();

            AchievementManager[] achievements = FindObjectsByType<AchievementManager>(FindObjectsSortMode.None);
            foreach (var ach in achievements)
            {
                ach.ResetAchievements();
            }
        }
    }
}