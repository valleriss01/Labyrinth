using UnityEngine;

public class mobspawner : MonoBehaviour
{
    public GameObject mobPrefab; 
    public float spawnInterval = 5f;
    public int kolvo;
    static int i = 0;
    bool isSpawn = true;
    private float timer;

    void Update()
    {
        if (!isSpawn) { return; }
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            if (i <= kolvo)
            {
                i++;
                SpawnMob();
                timer = 0f;
            }
            else
            {
                isSpawn = false;
            }
        }
    }

    void SpawnMob()
    {
       
        Instantiate(mobPrefab, transform.position, transform.rotation);
    }
}
