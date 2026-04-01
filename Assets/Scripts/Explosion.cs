using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private float lifeTime = 0.5f; 

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Awake()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
    }

}
