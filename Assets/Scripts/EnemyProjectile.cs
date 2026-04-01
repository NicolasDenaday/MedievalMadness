using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private int damage = 3;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float speed = 4f;
    [SerializeField] private float spinSpeed = 360f;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float maxRange = 10f; 

    private Vector3 startPosition;


    private Vector3 direction;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Awake()
    {
       
    }

    public void SetDirection(Vector3 dir)
    {
        direction = dir.normalized;

        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private System.Collections.IEnumerator LifeTimer()
    {
        yield return new WaitForSeconds(lifeTime);
        Explode();
    }

    private void Update()
    {
        
        transform.position += direction * speed * Time.deltaTime;

        
        transform.Rotate(0, 0, spinSpeed * Time.deltaTime, Space.Self);

        if (Vector3.Distance(startPosition, transform.position) >= maxRange)
        {
            Explode();
        }


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("COLISION con: " + collision.name);

        if (collision.CompareTag("Player"))
        {
            Debug.Log("IMPACTO REAL CONTRA PLAYER!");

            Player player = collision.GetComponentInParent<Player>();
            if (player == null)
                player = collision.GetComponent<Player>();

            if (player != null)
            {
                player.TakeDamage(damage);
                Explode(player.transform.position);
            }

            return;
        }
    }





    private void Explode()
    {
        Explode(transform.position);
    }

    private void Explode(Vector3 pos)
    {
        Debug.Log("BOOM!");

        var boom = Instantiate(explosionPrefab, pos, Quaternion.identity);
        Debug.Log("CREÉ EXPLOSIÓN: " + boom.name);

        Destroy(gameObject);

        Debug.Log("DINAMITA destruida");
    }





}
