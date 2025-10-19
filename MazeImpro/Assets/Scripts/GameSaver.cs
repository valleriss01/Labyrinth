using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class GameSaver : MonoBehaviour
{
    public static GameSaver Instance { get; private set; }

    public const string Key_MaxHP      = "MaxHealth";
    public const string Key_CurrHP     = "CurrentHealth";
    public const string Key_BaseSpeed  = "BaseSpeed";
    public const string Key_Damage     = "Damage";
    public const string Key_SceneIndex = "SavedLevel";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // <- переносим сюда загрузку
    void Start()
    {
        LoadGame();
    }

    public void SaveGame()
    {
        var p = PlayerMove.Instance;
        if (p == null) return;

        PlayerPrefs.SetFloat(Key_MaxHP,     p.maxHealth);
        PlayerPrefs.SetFloat(Key_CurrHP,    p.CurrentHealth);
        PlayerPrefs.SetFloat(Key_BaseSpeed, p.baseSpeed);
        PlayerPrefs.SetFloat(Key_Damage,    p.damage);
        PlayerPrefs.SetInt(  Key_SceneIndex, SceneManager.GetActiveScene().buildIndex);

        PlayerPrefs.Save();
        Debug.Log("Game Saved");
    }

    public void LoadGame()
    {
        if (!PlayerPrefs.HasKey(Key_MaxHP))
            return;

        int savedScene = PlayerPrefs.GetInt(Key_SceneIndex, SceneManager.GetActiveScene().buildIndex);
        if (savedScene != SceneManager.GetActiveScene().buildIndex)
        {
            SceneManager.LoadScene(savedScene);
            return;
        }

        var p = PlayerMove.Instance;
        if (p != null)
        {
            p.maxHealth     = PlayerPrefs.GetFloat(Key_MaxHP);
            p.CurrentHealth = PlayerPrefs.GetFloat(Key_CurrHP);
            p.baseSpeed     = PlayerPrefs.GetFloat(Key_BaseSpeed);
            p.damage        = PlayerPrefs.GetFloat(Key_Damage);
            Debug.Log("Game Loaded");
        }
    }
}