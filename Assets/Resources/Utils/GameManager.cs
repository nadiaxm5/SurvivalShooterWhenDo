using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Device;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private Camera mainCamera;
    private Light sunLight;
    private GameObject mouseScreenObj;
    private GameObject mouseWorldObj;

    public Camera MainCamera => mainCamera;
    public Light SunLight => sunLight;
    public GameObject MouseScreenObj => mouseScreenObj;
    public GameObject MouseWorldObj => mouseWorldObj;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        mainCamera = GetComponentInChildren<Camera>();
        sunLight = GetComponentInChildren<Light>();
        mouseScreenObj = new GameObject("MouseScreenObj");
        mouseScreenObj.transform.SetParent(transform);
        mouseWorldObj = new GameObject("MouseWorldObj");
        mouseWorldObj.transform.SetParent(transform);
        DontDestroyOnLoad(gameObject);
    }

    private void FixedUpdate()
    {
        UpdateMousePosition();
    }

    private void UpdateMousePosition()
    {
        mouseScreenObj.transform.position = Input.mousePosition;
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float enter))
            mouseWorldObj.transform.position = ray.GetPoint(enter);
    }
}