using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public float delay = 0f;

    string sceneToLoad = "";
    float loadTimer;

    void Update()
    {
        if (sceneToLoad == "")
        {
            return;
        }

        loadTimer -= Time.deltaTime;
        if (loadTimer <= 0f)
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    public void LoadScene(string sceneName)
    {
        if (sceneToLoad != "")
        {
            return;
        }

        sceneToLoad = sceneName;
        loadTimer = delay;
    }
}
