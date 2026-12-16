using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float chaseRange = 10.0f;
    public float moveSpeed = 3.0f;
    public Transform player;
    public bool provoked = false;

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Musuh mengejar jika pemain dalam jangkauan ATAU sudah memprovokasi
        if (distanceToPlayer < chaseRange || provoked)
        {
            ChasePlayer();
        }
    }

    void ChasePlayer()
    {
        Vector3 moveDirection = (player.position - transform.position).normalized;
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);
        transform.LookAt(player);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            provoked = true;
        }
    }
}