using UnityEngine;
using TMPro;
using System.Collections;

public class Dialouge : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] dialougeLines;
    public float textSpeed;
    private int index;

    private static bool hasPlayed = false;

    void Start()
    {
        textComponent.text = string.Empty;

        if (hasPlayed)
        {
            gameObject.SetActive(false);
            return;
        }

        hasPlayed = true;
        StartDialouge();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (textComponent.text == dialougeLines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = dialougeLines[index];
            }
        }
    }

    void StartDialouge()
    {
        index = 0;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        textComponent.text = string.Empty;
        foreach (char letter in dialougeLines[index].ToCharArray())
        {
            textComponent.text += letter;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < dialougeLines.Length - 1)
        {
            index++;
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
            Debug.Log("Dialogue ended.");
        }
    }

    public void ShowMessage(string[] newLines)
    {
        dialougeLines = newLines;
        index = 0;
        gameObject.SetActive(true);
        textComponent.text = string.Empty;
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }
}
