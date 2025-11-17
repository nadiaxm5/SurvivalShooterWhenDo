using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private Camera mainCamera;

    public string GameName = "SURVIVAL_SHOOTER";
    public Vector3 CameraPosition = new Vector3(0f, 6f, -7f);
    public Vector3 CameraRotation = new Vector3(30f, 0f, 0f);
    public Vector3 SunPosition = new Vector3(3.3899f, 10.902f, -5.8255f);
    public Vector3 SunRotation = new Vector3(22.704f, 65.875f, -175.012f);
    public Color SunColor = new Color32(195, 184, 255, 255);
    public Color SunAmbientColor = new Color32(170, 180, 200, 255);
    public float FPS = 0f;
    public float TimeValue = 0f;
    public float DeltaTime = 0f;
    public Vector3 Mouse = Vector3.zero;
    public Vector3 MouseWorld = Vector3.zero;

    void Start()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
        Debug.Log($"GameManager iniciado: {GameName}");
        mainCamera = Camera.main;
    }
    void FixedUpdate()
    {
        UpdateMousePosition();
    }

    private void UpdateMousePosition()
    {
        Mouse = Input.mousePosition;
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float enter))
            MouseWorld = ray.GetPoint(enter);
    }
}
