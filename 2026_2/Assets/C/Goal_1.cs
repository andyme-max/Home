using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class Door_Dialogue : MonoBehaviour
{
    public Talk talk;
    public string nextScene;
    public GameObject prompt;

    private Transform player;
    private bool isTalking = false;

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
            !isTalking &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            isTalking = true;
            prompt.SetActive(false);

            talk.Say();

            StartCoroutine(WaitForDialogueEnd());
        }
    }

    IEnumerator WaitForDialogueEnd()
    {
        DialogueBox box = talk.dialogueBox;

        while (!box.isOpen)
        {
            yield return null;
        }

        while (box.isOpen)
        {
            yield return null;
        }

        SceneManager.LoadScene(nextScene);
    }
}