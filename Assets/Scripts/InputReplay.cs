using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class InputReplay : MonoBehaviour
{
    public CharacterControl player;

    private List<InputFrame> inputs;
    private int frameIndex = 0;

    void Start()
    {
        StartCoroutine(LoadRecording());
    }

    IEnumerator LoadRecording()
    {
        string path = Path.Combine(
            Application.streamingAssetsPath,
            "inputRecording.json"
        );

        string json;

        // REQUIRED for Android / Web / some builds
        if (path.StartsWith("http") || path.StartsWith("jar"))
        {
            UnityWebRequest req = UnityWebRequest.Get(path);
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("FAILED TO LOAD STREAMING ASSET");
                yield break;
            }

            json = req.downloadHandler.text;
        }
        else
        {
            json = File.ReadAllText(path);
        }

        InputRecording recording = JsonUtility.FromJson<InputRecording>(json);
        inputs = recording.frames;

        player.control = false;
    }

    void Update()
    {
        if (inputs == null || inputs.Count == 0)
            return;

        if (frameIndex >= inputs.Count)
            frameIndex = 0;

        InputFrame frame = inputs[frameIndex];

        player.SetPlaybackInput(
            frame.horizontal,
            frame.jump,
            frame.sprint
        );

        frameIndex++;
    }
}
