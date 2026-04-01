using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    [SerializeField] private int arrowDamage = 0;
    [SerializeField] private float arrowLifeTime = 3.0f;
    [SerializeField] private float arrowSpeed = 5.0f;
    private Vector3 dir = Vector3.zero;
    public AudioClip damageSound;
    public int damageBonus = 0;


    private Vector3 arrowDirection = new();

    private bool shootByPlayer = false;

    private void Awake()
    {
        arrowDamage = Random.Range(4, 11) + damageBonus;
        Destroy(gameObject, arrowLifeTime);
    }

    public void SetArrowDirection(Vector3 direction)
    {
        arrowDirection = direction;
    }


    public void SpawnedByPlayer()
    {
        shootByPlayer = true;
    }


    private void Update()
    {
        transform.position += arrowDirection * arrowSpeed * Time.deltaTime;
        float angle = Mathf.Atan2(arrowDirection.y, arrowDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (shootByPlayer)
        {
            if(collision.TryGetComponent(out Enemy enemy)) 
            {
                AudioSource.PlayClipAtPoint(damageSound, transform.position);
                enemy.TakeDamage(arrowDamage);
                Destroy(gameObject);
            }
    } else
        {
            if (collision.TryGetComponent(out Player player))
            {
                player.TakeDamage(arrowDamage);
                Destroy(gameObject);
            }
        }
       
}
}
