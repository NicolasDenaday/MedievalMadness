using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    public GameObject panelControles;
    public GameObject panelCreditos;
    public GameObject botonVolver;
    public AudioClip startGameSFX;
    private AudioSource musicSource;

    void Start()
    {
        musicSource = GetComponent<AudioSource>();

        Debug.Log("Menú iniciado en: " + Time.realtimeSinceStartup + " segundos");
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        Debug.Log("Objetos en escena: " + allObjects.Length);

        if (panelControles != null) panelControles.SetActive(false);
        if (panelCreditos != null) panelCreditos.SetActive(false);
        if (botonVolver != null) botonVolver.SetActive(false);
    }

    public void StartGame()
    {
        StartCoroutine(PlayStartSFXThenLoad("GameScene"));
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }

    public void ShowControls()
    {
        panelControles.SetActive(true);
        panelCreditos.SetActive(false);
        botonVolver.SetActive(true);
    }

    public void ShowCredits()
    {
        panelCreditos.SetActive(true);
        panelControles.SetActive(false);
        botonVolver.SetActive(true);
    }

    public void BackToMenu()
    {
        panelControles.SetActive(false);
        panelCreditos.SetActive(false);
        botonVolver.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }

    private IEnumerator PlayStartSFXThenLoad(string sceneName)
    {

        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
        
        if (startGameSFX != null)
        {
            AudioSource.PlayClipAtPoint(startGameSFX, Camera.main.transform.position);
            yield return new WaitForSeconds(startGameSFX.length);
        }

        
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}