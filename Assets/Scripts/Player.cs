using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] private int maxHP = 15;
    [SerializeField] private float playerSpeed = 5.0f;
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private bool isWalking = false;
    [SerializeField] private float shootCooldown = 0.7f;
    [SerializeField] private bool isAlive = true;
    [SerializeField] private AudioSource footstepsAudio;
    [SerializeField] private AudioSource shootAudioSource;
    [SerializeField] private AudioSource pickUpItemsAudioSource;
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private Slider healthSlider;
    private float lastShootTime = -Mathf.Infinity;
    private float shootArrowDirX = 0f, shootArrowDirY = 0f;
    private Vector3 shootArrowDir = Vector3.zero;
    private Animator anim;
    public int damageBonus = 0;
    private bool isShooting = false;
    private bool upgradeDone = false;


    private SpriteRenderer spriteRenderer;
    private int actualHP = 0;

    private Rigidbody2D rb;
    private bool hasBow = false;
    public bool IsAlive => isAlive;
    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        rb = GetComponent<Rigidbody2D>();
        actualHP = maxHP;
        rb.gravityScale = 0f; 
        rb.drag = 7f;

        if (shootAudioSource == null)
        {
            shootAudioSource = gameObject.AddComponent<AudioSource>(); 
        }

        healthSlider.maxValue = maxHP;
        healthSlider.value = actualHP;
    }

    void Update()
    {
        if (!isAlive) return;

        shootArrowDirX = Input.GetAxisRaw("ShootHorizontal");
        shootArrowDirY = Input.GetAxisRaw("ShootVertical");

        if (Input.GetKeyDown(KeyCode.E) && hasBow && Time.time >= lastShootTime + shootCooldown)
        {
            lastShootTime = Time.time;
            isShooting = true;

            if (shootArrowDirX == 1 && shootArrowDirY == 1)
                anim.SetTrigger("ShootUpRight");
            else if (shootArrowDirX == -1 && shootArrowDirY == 1)
                anim.SetTrigger("ShootUpLeft");
            else if (shootArrowDirX == 1 && shootArrowDirY == -1)
                anim.SetTrigger("ShootDownRight");
            else if (shootArrowDirX == -1 && shootArrowDirY == -1)
                anim.SetTrigger("ShootDownLeft");
            else if (shootArrowDirY == 1)
                anim.SetTrigger("ShootUp");
            else if (shootArrowDirY == -1)
                anim.SetTrigger("ShootDown");
            else if (shootArrowDirX == 1)
                anim.SetTrigger("ShootRight");
            else if (shootArrowDirX == -1)
                anim.SetTrigger("ShootLeft");
        }
    }

    public void ShootArrowFromAnimation()
    {
        Shoot(shootArrowDirX, shootArrowDirY);

        if (shootClip != null && sfxAudioSource != null)
    {
        sfxAudioSource.PlayOneShot(shootClip);
    }
    }

    void FixedUpdate()
    {
        if (!isAlive) return;
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector2 movement = new Vector2(moveX, moveY).normalized;

        if (movement.magnitude > 0.01f)
        {
            rb.velocity = movement * playerSpeed;

            anim.SetBool("isWalking", true);
            isWalking = true;

            if (!footstepsAudio.isPlaying)
            {
                Debug.Log("Reproduciendo audio de pasos.");
                footstepsAudio.Play();
            }
        }
        else
        {
            anim.SetBool("isWalking", false);
            isWalking = false;

            if (footstepsAudio.isPlaying)
                footstepsAudio.Stop();
        }
        if (!isShooting)
        {
            if (movement.x < 0)
                spriteRenderer.flipX = true;
            else if (movement.x > 0)
                spriteRenderer.flipX = false;
        }
    }

    public void FinishShooting()
    {
        isShooting = false;
    }

    public void Shoot(float x, float y)
    {
        if (isWalking == false) { 
        shootArrowDir = new Vector3(x, y, 0f).normalized;

        if (shootArrowDir == Vector3.zero)
            return;

        Vector3 spawnPosition = transform.position + shootArrowDir * 1f;


            Arrow arrow = Instantiate(arrowPrefab, transform.position, transform.rotation).GetComponent<Arrow>();
            arrow.SpawnedByPlayer();
            arrow.damageBonus = damageBonus;   
            arrow.SetArrowDirection(shootArrowDir);

        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Arco"))
        {
            hasBow = true; 
            pickUpItemsAudioSource.Play();
            anim.SetBool("HasBow", true); 
            Destroy(other.gameObject); 
            Debug.Log("Recolectaste el arco.");
        }

       }


    private void monedasRecogidas(int cantidad)
    {
        GameManager.Instance?.AddGold(cantidad);

    }


    public void TakeDamage(int damage)
    {
        actualHP -= damage;
        actualHP = Mathf.Clamp(actualHP, 0, maxHP);
        healthSlider.value = actualHP;
        if (actualHP <= 0)
        {
            Death();
            Debug.Log("El jugador ha muerto.");
        } else
        {
            Debug.Log($"El jugador ha recibido {damage} de daño. HP actual: {actualHP}");
        }
    }


    public void Death()
    {
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;      
        isAlive = false;
        anim.SetTrigger("Die");
        Debug.Log("El jugador ha muerto.");


        StartCoroutine(EsperarFinAnimacion());
    }
    private IEnumerator EsperarFinAnimacion()
    {
        
        while (!anim.GetCurrentAnimatorStateInfo(0).IsName("Death"))
        {
            yield return null;
        }

        
        while (anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        
        yield return new WaitForSeconds(2f);

        FindObjectOfType<SceneFader>().FadeToScene("DeathScreen");
    }

    public bool IsAtMaxHealth()
    {
        return actualHP >= maxHP;
    }

    public void Heal(float amount)
    {
        actualHP += Mathf.RoundToInt(amount);
        actualHP = Mathf.Clamp(actualHP, 0, maxHP);

        
        healthSlider.value = actualHP;

        Debug.Log("Te curaste " + amount + " puntos. Vida actual: " + actualHP);
    }


}


