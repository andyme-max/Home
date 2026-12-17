using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class DialogueBox : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    public GameObject choicePanel;
    public TMP_Text choiceText1;
    public TMP_Text choiceText2;
    public bool isOpen = false;
    public Talk nearTalk;
    public GameObject player;
    private Talk current;
    private int index = 0;
    private bool choosing = false;
    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (choosing)
        {
            if (kb.digit1Key.wasPressedThisFrame) { Choose(1); }
            else if (kb.digit2Key.wasPressedThisFrame) { Choose(2); }
        }
        else if (kb.eKey.wasPressedThisFrame)
        {
            if (isOpen) { Next(); }
            else if (nearTalk != null) { Open(nearTalk); }
        }
    }
    public void Open(Talk talk)
    {
        current = talk;
        index = 0;
        isOpen = true;

        player.GetComponent<TopDownPlayer>().enabled = false;
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

        panel.SetActive(true);
        ShowLine();
    }
    void ShowLine()
    {
        nameText.text = current.lines[index].speaker;
        bodyText.text = current.lines[index].text;
        bool last = index == current.lines.Length - 1;
        if (last && current.choice1 != "") { ShowChoices(); }
    }
    void Next()
    {
        index += 1;
        if (index < current.lines.Length) { ShowLine(); }
        else { Close(); }
    }
    void ShowChoices()
    {
        choosing = true;
        choiceText1.text = "1. " + current.choice1;
        choiceText2.text = "2. " + current.choice2;
        choicePanel.SetActive(true);
    }

    void Choose(int number)
    {
        Talk chosen = current;

        if (number == 1)
        {
            switch (chosen.choice1RequiredItem)
            {
                case Talk.RequiredItem.Pickaxe:

                    if (chosen.pickaxeInventory == null ||
                        !chosen.pickaxeInventory.UsePickaxe())
                    {
                        bodyText.text = "곡괭이가 없다.";
                        return;
                    }
                    break;

                case Talk.RequiredItem.ThreeKeys:

                    if (chosen.keyInventory == null ||
                        !chosen.keyInventory.UseKeys(3))
                    {
                        bodyText.text = "열리지 않는다.";
                        return;
                    }
                    break;
            }
        }

        Close();

        if (number == 1)
            chosen.onChoice1.Invoke();
        else
            chosen.onChoice2.Invoke();
    }

    void Close()
    {
        choosing = false;
        isOpen = false;
        panel.SetActive(false);
        choicePanel.SetActive(false);
        player.GetComponent<TopDownPlayer>().enabled = true;
    }
}