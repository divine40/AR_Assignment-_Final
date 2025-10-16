using UnityEngine;
using UnityEngine.SceneManagement; // Required for loading scenes

public class WelcomeUIManager : MonoBehaviour
{
    [Tooltip("The exact name of your AR scene file (e.g., 'AR_Scene').")]
    public string arSceneName;

    // This function will be called by the 'Start' button.
    public void StartARExperience()
    {
        SceneManager.LoadScene(arSceneName);
    }

    // This function will be called by the 'Quit' button.
    public void QuitApplication()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}