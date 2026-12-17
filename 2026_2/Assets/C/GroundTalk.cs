
using UnityEngine;

public class GroundTalk : MonoBehaviour
{
    public Talk dialogue;
    private bool isTriggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isTriggered)
        {
            if (dialogue != null && dialogue.dialogueBox != null)
            {
                isTriggered = true;
                dialogue.Say();
            }
        }
    }
}