using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private float spawnDelay = 0.2f;
    private int goldBagValue;
    public AudioClip pickUpSound;

    private void Awake()
    {
        goldBagValue = Random.Range(10, 56);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Player player))
        {
            AudioSource.PlayClipAtPoint(pickUpSound, transform.position);
            GameManager.Instance?.AddGold(goldBagValue);
            Debug.Log($"El jugador recolectó una bolsa con {goldBagValue} monedas.");
            Destroy(gameObject);
        }
    }

    private IEnumerator Start()
    {

        Debug.Log("Bolsa: Start ejecutado");
        GetComponent<Collider2D>().enabled = false;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Animator anim = GetComponent<Animator>();

        if (sr != null) sr.enabled = false;
        if (anim != null) anim.enabled = false;

        yield return new WaitForSeconds(spawnDelay);

        if (sr != null) sr.enabled = true;
        if (anim != null)
        {
        Debug.Log("Bolsa: Reproduciendo animación Spawn");
            anim.enabled = true;
            anim.Play("Spawn", 0, 0); 
        }

        GetComponent<Collider2D>().enabled = true;
    }
}

