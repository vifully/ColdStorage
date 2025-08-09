using UnityEngine;
using TMPro;
using System.Collections;

public class PickupMessageUI : MonoBehaviour
{
    public TextMeshProUGUI messageText; // Assign in Inspector
    public float displayDuration = 3f;

   public void ShowMessage(string message)
    {
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);   // activate GameObject if inactive

        StopAllCoroutines();
        StartCoroutine(DisplayMessageCoroutine(message));
    }


    private IEnumerator DisplayMessageCoroutine(string message)
    {
        messageText.text = message;
        gameObject.SetActive(true);
        yield return new WaitForSeconds(displayDuration);
        gameObject.SetActive(false);
    }
}
