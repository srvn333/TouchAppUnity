using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNav : MonoBehaviour
{
    [Header("Menu Scenes")]
    [SerializeField] private string imagesScene;
    [SerializeField] private string subTopicScene;
    [SerializeField] private string videoScene;
    [SerializeField] private string textScene;

    [Header("Common")]
    [SerializeField] private string homeScene;

    public void OpenImages()   => Load(imagesScene);
    public void OpenSubTopic() => Load(subTopicScene);
    public void OpenVideo()    => Load(videoScene);
    public void OpenText()     => Load(textScene);
    public void GoHome()       => Load(homeScene);

    private void Load(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("Scene name not assigned in MenuNav!");
        }
    }
}
