using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class FinishLine : MonoBehaviour
{
    public GameObject WinPanel;
    public TMP_Text ExitMessage;

    public int RequiredYarn = 13;
    private bool GameWon = false;

    void Start()
    {
        Time.timeScale = 1;
        ExitMessage.text = "";
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SimplePlayerController player =
                other.GetComponent<SimplePlayerController>();

            // Check if all yarn balls were collected
            if (player.Score >= RequiredYarn)
            {
                GameWon = true;
                ExitMessage.text = "";
                WinPanel.SetActive(true);
                Time.timeScale = 0;
            }
            else
            {
                int remaining = RequiredYarn - player.Score;

                ExitMessage.text =
                    "Find " + remaining + " more yarn balls!";
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            ExitMessage.text = "";
        }
    }

    void Update()
    {
        if (GameWon && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name);
        }
    }
}