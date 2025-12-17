using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using System.IO;
using System.Linq;

public class ImageTapGallery : MonoBehaviour
{
    [Header("StreamingAssets Settings")]
    [Tooltip("Folder inside StreamingAssets (eg: Images, Animals, Gallery1)")]
    public string folderName = "Images";

    [Header("UI")]
    public Image displayImage;

    private string[] imageFiles;
    private int index = 0;

    void Start()
    {
        LoadImageList();

        if (imageFiles != null && imageFiles.Length > 0)
        {
            StartCoroutine(LoadImage(imageFiles[index]));
        }
        else
        {
            Debug.LogError("No images found in StreamingAssets/" + folderName);
        }
    }

    void LoadImageList()
    {
        string folderPath = Path.Combine(Application.streamingAssetsPath, folderName);

        if (!Directory.Exists(folderPath))
        {
            Debug.LogError("Folder not found: " + folderPath);
            imageFiles = new string[0];
            return;
        }

        imageFiles = Directory.GetFiles(folderPath)
            .Where(f =>
                f.EndsWith(".png") ||
                f.EndsWith(".jpg") ||
                f.EndsWith(".jpeg"))
            .OrderBy(f => f)
            .ToArray();
    }

    public void OnImageTapped()
    {
        if (imageFiles.Length == 0) return;

        index = (index + 1) % imageFiles.Length;
        StartCoroutine(LoadImage(imageFiles[index]));
        Debug.Log(imageFiles[index]);
    }

    IEnumerator LoadImage(string path)
    {
        string uri = "file:///" + path;

        UnityWebRequest request = UnityWebRequestTexture.GetTexture(uri);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Image load failed: " + request.error);
            yield break;
        }

        Texture2D tex = DownloadHandlerTexture.GetContent(request);

        displayImage.sprite = Sprite.Create(
            tex,
            new Rect(0, 0, tex.width, tex.height),
            new Vector2(0.5f, 0.5f)
        );
    }
}
