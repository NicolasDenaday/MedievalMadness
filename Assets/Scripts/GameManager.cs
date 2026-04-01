using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private int gold = 0;
    private int enemiesKilled = 0;
    private int nextUpgradeGold = 200;
    public int damageBonus = 0;
    private bool upgradeDone = false;
    private Player player;

    public TMP_Text upgradeMessage;
    public TMP_Text goldText;
    public TMP_Text killText;
    public TMP_Text healMessage;
    public TMP_Text healthMaxMessage;

    void Awake()
    {       
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        player = FindObjectOfType<Player>();
        UpdateUI();
    }

    public void AddGold(int amount)
    {
        gold += amount;
        UpdateGoldUI();
        Debug.Log("Oro actualizado: " + gold);

        
        if (gold >= nextUpgradeGold)
        {
            damageBonus += 3;  
            Debug.Log("¡¡Mejora desbloqueada!! Nuevo daño + " + damageBonus);

            StartCoroutine(ShowUpgradeMessage());

            nextUpgradeGold += 200; 
        }
    }


    private void UpdateGoldUI()
    {
        if (goldText != null)
            goldText.text = "Gold: " + gold;
    }

    public void AddKill()
    {
        enemiesKilled++;
        UpdateUI();

        if (enemiesKilled % 5 == 0)
        {
            TryHealPlayer(2.5f);

        }
    }

    private void UpdateUI()
    {
        if (goldText != null)
            goldText.text = "Gold: " + gold;

        if (killText != null)
            killText.text = "Enemies killed: " + enemiesKilled;
    }

    public int GetKills()
    {
        return enemiesKilled;
    }

    private IEnumerator ShowUpgradeMessage()
    {
        if (upgradeMessage != null)
        {
            upgradeMessage.gameObject.SetActive(true);
            upgradeMessage.text = "¡Daño aumentado!";

            yield return new WaitForSeconds(2f);

            upgradeMessage.gameObject.SetActive(false);
        }
    }

    private void TryHealPlayer(float amount)
    {
        if (player == null) return;

        if (player.IsAtMaxHealth())
        {
            StartCoroutine(ShowHealthMaxMessage());
        }
        else
        {
            player.Heal(amount);
            StartCoroutine(ShowHealMessage(amount));
        }
    }

    private IEnumerator ShowHealMessage(float amount)
    {
        if (healMessage != null)
        {
            healMessage.gameObject.SetActive(true);
            healMessage.text = "+" + amount + " Vida";
            yield return new WaitForSeconds(2f);
            healMessage.gameObject.SetActive(false);
        }
    }

    private IEnumerator ShowHealthMaxMessage()
    {
        if (healthMaxMessage != null)
        {
            healthMaxMessage.gameObject.SetActive(true);
            healthMaxMessage.text = "La salud está al máximo";
            yield return new WaitForSeconds(2f);
            healthMaxMessage.gameObject.SetActive(false);
        }
    }
}