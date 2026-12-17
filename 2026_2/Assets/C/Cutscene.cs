
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class Cutscene : MonoBehaviour
{
    public DialogueLine[] lines;
    public Image picture;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    public string nextScene;

    public GameObject player;
    private TopDownPlayer playerMove;

    private int index = 0;

    void Start()
    {
        Time.timeScale = 1f;

        playerMove = player.GetComponent<TopDownPlayer>();
        playerMove.enabled = false;

        Show();
    }

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            index += 1;

            if (index < lines.Length)
            {
                Show();
            }
            else
            {
                playerMove.enabled = true;
                SceneManager.LoadScene(nextScene);
            }
        }
    }

    void Show()
    {
        nameText.text = lines[index].speaker;
        bodyText.text = lines[index].text;

        if (lines[index].portrait != null)
        {
            picture.sprite = lines[index].portrait;
        }
    }
}
