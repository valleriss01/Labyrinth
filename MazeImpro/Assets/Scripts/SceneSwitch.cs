using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTrigger : MonoBehaviour
{
    [Tooltip("Сцена для перехода")]
    public string sceneToLoad;

    [Tooltip("Тег empty-объекта на целевой сцене, в который хотим переместить игрока")]
    public string spawnPointTag = "SpawnPoint";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) 
            return;

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogWarning("SceneTrigger: не указано имя сцены для загрузки");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneToLoad))
        {
            Debug.LogError($"SceneTrigger: сцена '{sceneToLoad}' не найдена в Build Settings!");
            return;
        }

        SceneData.NextSpawnPointTag = spawnPointTag;
        SceneManager.LoadScene(sceneToLoad);
    }
}