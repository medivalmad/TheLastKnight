using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class FinishLevel : MonoBehaviour
{
    public TMP_Text victoryText;
    private bool finished = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (finished)
            return;

        if (other.GetComponent<PlayerHealth>() != null)
        {
            finished = true;

            int nextLevel = SceneManager.GetActiveScene().buildIndex + 1;

            if (nextLevel < SceneManager.sceneCountInBuildSettings)
            {
                if (victoryText != null)
                {
                    victoryText.text = "FASE CONCLUÍDA!";
                    victoryText.gameObject.SetActive(true);
                }

                StartCoroutine(LoadNextLevel(nextLevel));
            }
            else
            {
                if (victoryText != null)
                {
                    victoryText.text = "PARABÉNS! JOGO CONCLUÍDO!";
                    victoryText.gameObject.SetActive(true);
                }

                Time.timeScale = 0f;
            }
        }
    }

    IEnumerator LoadNextLevel(int nextLevel)
    {
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(2f);

        Time.timeScale = 1f;

        SceneManager.LoadScene(nextLevel);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}