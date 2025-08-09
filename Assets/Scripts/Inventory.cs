using UnityEngine;
public class Inventory : MonoBehaviour
{
    public bool hasKey = false;
    public Dialouge dialogueManager;

    public void PickUpKey()
    {
        hasKey = true;
        Debug.Log("Key obtained!");

        if (dialogueManager != null)
        {
            string[] keyMessage = new string[] { "You found a key!" };
            dialogueManager.ShowMessage(keyMessage);
        }
    }
}


