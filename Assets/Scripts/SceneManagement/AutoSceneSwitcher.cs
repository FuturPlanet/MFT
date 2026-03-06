using UnityEngine;
using UnityEngine.SceneManagement;

public class AutoSceneSwitcher : MonoBehaviour
{
    public string sceneToGoTo = "";
    private void Start()
    {
        SceneManager.LoadScene(sceneToGoTo);
    }
}