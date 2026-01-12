using UnityEngine;
using UnityEngine.Video;

public class Cutscence : MonoBehaviour
{

    [SerializeField] string videoFileName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayCutscene();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayCutscene()
    {
        VideoPlayer videoPlayer = GetComponent<VideoPlayer>();

        if (videoPlayer)
        {
            string VideoPath = System.IO.Path.Combine(Application.streamingAssetsPath, videoFileName);
            Debug.Log("Video Path: " + VideoPath);
            videoPlayer.url = VideoPath;
            videoPlayer.Play();
        }
    }
}
