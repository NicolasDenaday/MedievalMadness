using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    [SerializeField] private int enemyHealth = 10;
    [SerializeField] private float enemySpeed = 3.0f;
    [SerializeField] private int enemyDamage = 2;
    [SerializeField] private GameObject goldBagPrefab;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1.0f;


    private float lastAttackTime = -999f;
    private Animator anim;
    private Vector3 dir = new();
    private Rigidbody2D rb;
    private Transform _playerTransform;
    private SpriteRenderer spriteRenderer;
    private Player _player;
    private bool isDead = false;
    Animator animator;
    public AudioClip hitSound;
    public AudioClip deathSound;
    public float damage = 10f;
    public GameObject dynamitePrefab;
    public Transform shootPoint;

    private int actualHP = 0;

    private void Awake()
    {
        actualHP = enemyHealth;
    }
    public void GetPlayerTransform(Transform playerTransform)
    {
        _playerTransform = playerTransform;
    }

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            _playerTransform = playerObj.transform;
            _player = playerObj.GetComponent<Player>();
        }
        else
        {
            Debug.LogError("No se encontró ningún GameObject con el tag 'Player'.");
        }
    }


    void FixedUpdate()
    {
        if (_playerTransform == null || _player == null || !_player.IsAlive)
            return;
        if (isDead || _playerTransform == null || _player == null || !_player.IsAlive)
            return;

        float distanceToPlayer = Vector2.Distance(transform.position, _playerTransform.position);

        if (distanceToPlayer <= attackRange && Time.time >= lastAttackTime + attackCooldown)
        {
            rb.velocity = Vector2.zero;
            lastAttackTime = Time.time;
            anim.SetTrigger("Attack");
        }
        else if (distanceToPlayer > attackRange)
        {
            Vector2 direction = (_playerTransform.position - transform.position).normalized;
            rb.velocity = direction * enemySpeed;

            if (_playerTransform.position.x < transform.position.x)
            {
                spriteRenderer.flipX = false;  
            }
            else
            {
                spriteRenderer.flipX = true; 
            }

        }
    }

    public void TakeDamage(int damage)
    {
        actualHP -= damage;

        if (actualHP <= 0)
        {
            isDead = true;
            if (deathSound != null)
            {
                AudioSource.PlayClipAtPoint(deathSound, transform.position);
            }
            rb.velocity = Vector2.zero;
            anim.SetTrigger("Die");
            Debug.Log("El enemigo ha muerto.");

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddKill();
            }

            foreach (Collider2D col in GetComponents<Collider2D>())
            {
                col.enabled = false;
            }
        }
        else
        {
            Debug.Log($"El enemigo ha recibido {damage} de daño. HP actual: {actualHP}");
        }
    }

    void OnDeathAnimationFinished()
    {
        DropGoldBag();
        Destroy(gameObject);
    }

    private void DropGoldBag()
    {
        if (goldBagPrefab != null)
        {
            Instantiate(goldBagPrefab, transform.position, Quaternion.identity);
            Debug.Log("Bolsa de oro instanciada.");
        }
        else
        {
            Debug.LogWarning("No se asignó ningún prefab de bolsa de oro.");
        }
    }


    public void DoDamage()
    {
        if (_playerTransform == null || !_player.IsAlive) return;

        float distance = Vector2.Distance(transform.position, _playerTransform.position);
        if (distance <= attackRange)
        {
            Player player = _playerTransform.GetComponent<Player>();
            if (player != null)
            {
                player.TakeDamage(enemyDamage);
            }

            AudioSource.PlayClipAtPoint(hitSound, transform.position, 1.0f);
        }
    }

    public void ShootDynamite()
    {
        if (dynamitePrefab == null || _player == null) return;

        Vector3 dir = (_player.transform.position - transform.position).normalized;

        GameObject proj = Instantiate(dynamitePrefab, shootPoint.position, Quaternion.identity);

        EnemyProjectile ep = proj.GetComponent<EnemyProjectile>();
        ep.SetDirection(dir);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player) && player.IsAlive)
        {
            player.TakeDamage(enemyDamage);
        }
    }


}
