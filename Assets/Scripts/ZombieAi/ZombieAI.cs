using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class ZombieAI : MonoBehaviour
{
    [Header("Dữ liệu zombie (ScriptableObject)")]
    public ZombieData zombieData;

    [Header("Cấu hình runtime")]
    private NavMeshAgent agent;
    private Transform player;
    private Animator animator;

    private bool canAttack = true;
    private bool isIdle = false;
    private bool isDead = false;

    private int currentHealth;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        // Dùng dữ liệu từ ScriptableObject nếu có
        if (zombieData != null)
        {
            currentHealth = zombieData.maxHealth;
            agent.speed = zombieData.moveSpeed;
        }
        else
        {
            currentHealth = 100;
            agent.speed = 2f;
        }

        SetNewWanderPoint();
    }

    void Update()
    {
        if (isDead || player == null) return;

        // Nếu agent không ở trên NavMesh → bỏ qua frame này
        if (agent == null || !agent.isOnNavMesh) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // Nếu player quá xa → dừng di chuyển
        if (distance > zombieData.maxDetectRange)
        {
            if (!isIdle)
            {
                if (agent.isOnNavMesh)
                    agent.isStopped = true;

                animator.SetBool("isWalking", false);
                isIdle = true;
                Debug.Log($"{name} dừng vì player quá xa.");
            }
            return;
        }
        else if (isIdle)
        {
            if (agent.isOnNavMesh)
                agent.isStopped = false;

            isIdle = false;
        }

        // Tấn công nếu trong tầm
        if (distance <= zombieData.attackRange)
        {
            if (agent.isOnNavMesh)
                agent.isStopped = true;

            FaceTarget();
            animator.SetBool("isWalking", false);

            if (canAttack)
            {
                canAttack = false;
                animator.SetTrigger("Attack");
                Invoke(nameof(ResetAttackCooldown), zombieData.attackCooldown);
            }
        }
        // Đuổi theo player
        else if (distance <= zombieData.chaseRange)
        {
            if (agent.isOnNavMesh)
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }
            animator.SetBool("isWalking", true);
        }
        // Lang thang
        else
        {
            Wander();
        }
    }

    private void Wander()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        if (!agent.hasPath || agent.remainingDistance < 0.5f)
            SetNewWanderPoint();
    }

    private void SetNewWanderPoint()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        Vector3 randomDirection = Random.insideUnitSphere * zombieData.wanderRadius;
        randomDirection += transform.position;

        if (NavMesh.SamplePosition(randomDirection, out NavMeshHit navHit, zombieData.wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(navHit.position);
            animator.SetBool("isWalking", true);
        }
    }

    private void FaceTarget()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 5f);
        }
    }

    // Gọi từ animation event khi zombie đánh trúng player
    public void DealDamage()
    {
        Debug.Log($"💥 {zombieData.zombieName} gây sát thương cho người chơi!");
    }

    private void ResetAttackCooldown()
    {
        canAttack = true;
    }

    // Nhận damage từ đạn
    public void TakeDamage(float damage)
    {
        if (isDead) return;

        float finalDamage = damage * (1 - zombieData.damageResistance);
        currentHealth -= Mathf.RoundToInt(finalDamage);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("Hit");
            Debug.Log($"{zombieData.zombieName} bị thương! Máu còn lại: {currentHealth}");
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        if (agent != null)
        {
            if (agent.isOnNavMesh)
                agent.isStopped = true;
            agent.enabled = false;
        }

        animator.SetTrigger("Die");
        Debug.Log($"☠️ {zombieData.zombieName} đã chết!");

        Destroy(gameObject, 3f);
    }
}
