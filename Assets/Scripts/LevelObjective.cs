using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelObjective : MonoBehaviour
{
    public float timeToSurvive = 60f;     
    public TMP_Text objectiveText;

    private float timer = 0f;
    private bool levelCompleted = false;

    void Start()
    {
        timer = timeToSurvive;
        UpdateObjectiveUI();
    }

    void Update()
    {
        if (levelCompleted)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            timer = 0f;
            levelCompleted = true;
            ObjectiveCompleted();
        }

        UpdateObjectiveUI();
    }

    void UpdateObjectiveUI()
    {
        if (objectiveText != null)
        {
            int secondsRemaining = Mathf.CeilToInt(timer);
            objectiveText.text = "Survive: " + secondsRemaining + "s";
        }
    }

    void ObjectiveCompleted()
    {
        if (objectiveText != null)
            objectiveText.text = "¡Sobreviviste!";

        SceneManager.LoadScene("VictoryScreen");

        Debug.Log("Objetivo completado");
    }
}
