using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EndScene : MonoBehaviour
{
    public float delayBeforeMenu = 3f; 
    public string mainMenuSceneName = "MainMenu"; 

    void Start()
    {
      

        if (!Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
        {
            Debug.LogError($"not in build");
        }

        StartCoroutine(GoToMenuAfterDelay());
    }

    IEnumerator GoToMenuAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeMenu);

        SceneManager.LoadScene(mainMenuSceneName);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}
