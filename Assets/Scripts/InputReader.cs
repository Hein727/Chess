using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public struct InputFrame
{
    public float horizontal;
    public bool jump;
    public bool sprint;
}

[System.Serializable]
public class InputRecording
{
    public List<InputFrame> frames = new();
}


public class InputReader : MonoBehaviour
{
    public InputRecording recording = new();
    public bool recordingEnabled;
    public bool save;

    void Update()
    {
        if (recordingEnabled)
        {
            recording.frames.Add(new InputFrame
            {
                horizontal = Input.GetAxisRaw("Horizontal"),
                jump = Input.GetButtonDown("Jump"),
                sprint = Input.GetKey(KeyCode.LeftShift)
            });
        }

        if (save)
        {
            SaveRecording();
            save = false;
        }
    }

    void SaveRecording()
    {
        string json = JsonUtility.ToJson(recording, true);

        string path = Path.Combine(
            Application.persistentDataPath,
            "inputRecording.json"
        );

        File.WriteAllText(path, json);
        Debug.Log("Saved to: " + path);
    }
}