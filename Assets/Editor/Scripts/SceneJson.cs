using System.Collections.Generic;

[System.Serializable]
public class SceneJson {
    public string GameName;
    public float[] ScreenResolution; //New
    public float[] CameraPosition;
    public float[] CameraRotation;
    public float[] SunPosition;
    public float[] SunRotation;
    public byte[] SunColor;
    public byte[] SunAmbientColor;
    public byte[] BackgroundColor; //New
    public float[] Gravity; //New
    public string SoundTrack; //New
    public float FPS; //New
    public float Time; //New
    public float DeltaTime; //New
    public float[] Mouse; //New
    public float[] MouseWorld; //New
    public List<ActorJson> Cast;
}

[System.Serializable]
public class ActorJson {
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
public class SentenceJson {
    public List<string> When;
    public List<string> Do;
}
