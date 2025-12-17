using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeNav : MonoBehaviour
{
    [SerializeField] private string menuSceneName;

    public void GoToMenu()
    {
        if (!string.IsNullOrEmpty(menuSceneName))
        {
            SceneManager.LoadScene(menuSceneName);
        }
        else
        {
            Debug.LogError("Menu Scene Name is not assigned!");
        }
    }
}
