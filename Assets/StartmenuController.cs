using UnityEngine;
using UnityEngine.SceneManagement;

public class StartmenuController : MonoBehaviour
{
    public void OnStartClick()
    {
        SceneManager.LoadScene("SlutexaminationVS");
    }

    public void OnExitClick()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }
}

