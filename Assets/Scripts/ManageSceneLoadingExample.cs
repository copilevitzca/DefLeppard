using UnityEngine;
using UnityEngine.SceneManagement;


public class ManageSceneLoadingExample : MonoBehaviour
{

    public void OnClickButtonLoadSceneByName(string name)
    {
        SceneManager.LoadScene(name);
    }

    public void OnClickButtonLoadSceneByIndex(int index)
    {
        SceneManager.LoadScene(index);
    }

    public void OnClickButtonLoadAdditiveScene(int index)
    {
        SceneManager.LoadScene(index, LoadSceneMode.Additive);
    }
}
