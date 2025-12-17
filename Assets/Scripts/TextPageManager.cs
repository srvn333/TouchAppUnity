using UnityEngine;
using TMPro;  // For TextMeshPro
using System.IO;

// Serializable classes for JSON
[System.Serializable]
public class TextPage
{
    public string title;
    public string content;
}

[System.Serializable]
public class TextData
{
    public TextPage[] pages;
}

// THIS is the MonoBehaviour you attach
public class TextPageManager : MonoBehaviour
{
    public TextMeshProUGUI titleText;   // assign in inspector
    public TextMeshProUGUI bodyText;    // assign in inspector

    private TextData textData;
    private int index = 0;

    void Start()
    {
        LoadJson();
        DisplayPage();
    }

    void LoadJson()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "texts.json");

        if (!File.Exists(path))
        {
            Debug.LogError("JSON file not found: " + path);
            return;
        }

        string json = File.ReadAllText(path);
        textData = JsonUtility.FromJson<TextData>(json);
    }

    void DisplayPage()
    {
        if (textData == null || textData.pages.Length == 0) return;

        titleText.text = textData.pages[index].title;
        bodyText.text = textData.pages[index].content;
    }

    public void NextPage()
    {
        index = (index + 1) % textData.pages.Length;
        DisplayPage();
    }
}
