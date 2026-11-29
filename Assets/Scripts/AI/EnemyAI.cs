
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Enemy Settings")]
    public float health = 100f;
    public float moveSpeed = 3.5f;
    public float detectionRange = 25f;
    public float attackRange = 2f;
    public float damage = 10f;
    public float attackCooldown = 1.5f;

    [Header("Target")]
    public Transform target;

    private float nextAttackTime;
    private bool isDead;

    void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
                target = player.transform;
        }
    }

    void Update()
    {
        if (isDead || target == null)
            return;

        float distance = Vector3.Distance(
            transform.position, target.position);

        if (distance > detectionRange)
            return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                5f * Time.deltaTime);
        }

        if (distance > attackRange)
        {
            Vector3 movement = direction.normalized;

            if (!Physics.Raycast(
                transform.position + Vector3.up,
                movement,
                1f))
            {
                transform.position += movement *
                    moveSpeed * Time.deltaTime;
            }
        }
        else if (Time.time >= nextAttackTime)
        {
            Attack();
        }
    }

    void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;

        target.SendMessage(
            "TakeDamage",
            damage,
            SendMessageOptions.DontRequireReceiver
        );
    }

    public void TakeDamage(float amount)
    {
        if (isDead)
            return;

        health -= amount;

        if (health <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;
        Destroy(gameObject, 0.2f);
    }
}
