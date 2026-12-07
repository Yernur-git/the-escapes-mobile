using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBullet : MonoBehaviour
{
    [SerializeField] BulletStats stats;
    [SerializeField] LayerMask obstacleMask;

    public ObjectPool<EnemyBullet> pool;

    Rigidbody2D rb;
    float life;
    bool spent;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        spent = false;
        life = stats.lifetime;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    public void Launch(Vector2 direction)
    {
        rb.linearVelocity = direction.normalized * stats.speed;
        rb.rotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0f) Despawn();
    }

    void Despawn()
    {
        if (spent || !gameObject.activeSelf) return;
        spent = true;
        rb.linearVelocity = Vector2.zero;
        pool.Release(this);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (spent) return;
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player != null)
        {
            player.TakeDamage(stats.damage);
            Despawn();
        }
        else if ((obstacleMask.value & (1 << other.gameObject.layer)) != 0)
        {
            Despawn();
        }
    }
}
