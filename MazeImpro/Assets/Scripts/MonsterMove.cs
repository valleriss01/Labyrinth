using UnityEngine;
using UnityEngine.AI;

public class MonsterMove : MonoBehaviour
{
    private GameObject player;
    private NavMeshAgent agent;

    [Header("Stats")]
    public float detectionRadius = 10f;
    public float attackRange = 5f;
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;
    public float maxHealth = 50f;
    private float currentHealth;
    private float lastAttackTime;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        agent = GetComponent<NavMeshAgent>();
        currentHealth = maxHealth;

        if (agent != null)
        {
            agent.updatePosition = true;
            agent.updateRotation = true;
        }
    }

    void Update()
    {
        if (player == null) return;

        Vector3 monsterPos = transform.position;
        Vector3 playerPos = player.transform.position;
        monsterPos.y = 0;
        playerPos.y = 0;
        float distance = Vector3.Distance(monsterPos, playerPos);

        Debug.DrawLine(transform.position, player.transform.position, Color.red);
        Debug.Log($"Distance to player: {distance}");

        // Двигаемся к игроку, если NavMesh есть
        if (agent != null && distance <= detectionRadius)
        {
            agent.isStopped = false;
            agent.SetDestination(player.transform.position);
        }
        else if (agent != null)
        {
            agent.isStopped = true;
        }

        // Атака
        if (distance <= attackRange && Time.time - lastAttackTime >= attackCooldown)
        {
            PlayerMove playerMove = player.GetComponent<PlayerMove>();
            if (playerMove != null)
            {
                playerMove.TakeDamage(attackDamage);
                Debug.Log("Monster attacked player!");
            }
            lastAttackTime = Time.time;
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log($"Monster took {amount} damage. HP: {currentHealth}");

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        Debug.Log("Monster Died!");
        Destroy(gameObject);
    }
}