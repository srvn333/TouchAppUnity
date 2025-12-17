using UnityEngine;
using UnityEngine.Video;
using System.IO;
using System.Linq;

public class VideoTapGallery : MonoBehaviour
{
    [Header("StreamingAssets Settings")]
    public string folderName = "Videos";

    [Tooltip("Video file name to exclude (eg: BG.mp4)")]
    public string excludedVideo = "BG.mp4";

    [Header("Video")]
    public VideoPlayer videoPlayer;

    private string[] videoFiles;
    private int index = 0;

    void Start()
    {
        LoadVideoList();

        if (videoFiles.Length > 0)
            PlayVideo(videoFiles[index]);
        else
            Debug.LogError("No videos found");
    }

    void LoadVideoList()
    {
        string folderPath = Path.Combine(Application.streamingAssetsPath, folderName);

        videoFiles = Directory.GetFiles(folderPath)
            .Where(f =>
                (f.EndsWith(".mp4") || f.EndsWith(".mov")) &&
                !Path.GetFileName(f).Equals(excludedVideo))
            .OrderBy(f => f)
            .ToArray();
    }

    public void PlayNextVideo()
    {
        if (videoFiles.Length == 0) return;

        index = (index + 1) % videoFiles.Length;
        PlayVideo(videoFiles[index]);
    }

    void PlayVideo(string path)
    {
        videoPlayer.Stop();
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = path;
        videoPlayer.Play();
    }
}
