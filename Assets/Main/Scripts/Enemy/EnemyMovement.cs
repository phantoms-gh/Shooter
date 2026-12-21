using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float maxHealth = 50f;
    public float damageToPlayer = 20f;
    public float attackRange = 2.2f;
    public float attackCooldown = 1f;
    public float stopDistance = 1.8f;
    public float separationRadius = 1.2f;
    public float separationForce = 2f;

    private float currentHealth;
    private Transform player;
    private float lastAttackTime;

    void Start()
    {
        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = false;
    }

    void Update()
    {
        if (player == null) return;

        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        float dist = dir.magnitude;

        if (dist > stopDistance)
        {
            transform.position += dir.normalized * moveSpeed * Time.deltaTime;
            if (dir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(dir);
        }

        SeparateFromOtherEnemies();

        if (dist <= attackRange && Time.time - lastAttackTime >= attackCooldown)
        {
            PlayerHealth ph = player.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.TakeDamage(damageToPlayer);
                lastAttackTime = Time.time;
            }
        }
    }

    void SeparateFromOtherEnemies()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, separationRadius);
        Vector3 push = Vector3.zero;

        foreach (Collider h in hits)
        {
            if (h.gameObject == gameObject) continue;
            if (h.GetComponent<EnemyMovement>() == null) continue;

            Vector3 diff = transform.position - h.transform.position;
            diff.y = 0f;
            float d = diff.magnitude;
            if (d > 0.001f && d < separationRadius)
            {
                push += diff.normalized * (separationRadius - d);
            }
        }

        if (push.sqrMagnitude > 0.0001f)
        {
            transform.position += push.normalized * separationForce * Time.deltaTime;
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            Destroy(gameObject);
        }
    }
}