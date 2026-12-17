using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Door_Cutscene : MonoBehaviour
{
    public string cutsceneScene;
    public GameObject prompt;

    private Transform player;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            prompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = null;
            prompt.SetActive(false);
        }
    }

    void Update()
    {
        if (player != null &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(cutsceneScene);
        }
    }
}