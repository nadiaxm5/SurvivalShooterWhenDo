using System.Collections.Generic;

[System.Serializable]
public class SceneJson
{
    public string GameName;
    public float[] ScreenResolution;
    public float[] CameraPosition;
    public float[] CameraRotation;
    public float[] SunPosition;
    public float[] SunRotation;
    public byte[] SunColor;
    public byte[] SunAmbientColor;
    public byte[] BackgroundColor;
    public float[] Gravity;
    public string SoundTrack;
    public float FPS;
    public float Time;
    public float DeltaTime;
    public float[] Mouse;
    public float[] MouseWorld;
    public List<ActorJson> Cast;
}

[System.Serializable]
public class ActorJson
{
    public string ActorName;
    public bool Active = true;
    public string PrefabName;
    public string Tag;
    public float[] Position;
    public float[] Rotation;
    public float[] Scale;
    public List<string> Properties;
    public List<SentenceJson> Script = new List<SentenceJson>();
}

[System.Serializable]
public class SentenceJson
{
    public List<string> When;
    public List<string> Do;
}