// BenchmarkManager.cs
// Gestiona la ejecución del benchmark, el warm-up, la grabación de métricas
// y la exportación a CSV. Configura el modo y el número de actores desde el Inspector.
//
// INSTRUCCIONES DE USO:
// 1. Crear un GameObject vacío en la escena y adjuntar este script.
// 2. Asignar los prefabs NativeActorPrefab y GameRuleActorPrefab en el Inspector.
// 3. Configurar 'mode' y 'actorCount' para cada experimento.
// 4. Ejecutar en Build mode (no en el editor). Los CSV se guardan en Application.persistentDataPath.
//    En Windows: C:\Users\<usuario>\AppData\LocalLow\<Company>\<Product>\
//
// SCRIPT EXECUTION ORDER: no hace falta configurar el orden de ejecución porque
// Time.unscaledDeltaTime ya recoge el tiempo total del frame anterior completo.

using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class BenchmarkManager : MonoBehaviour
{
    public enum BenchmarkMode
    { NativeActor, GameRule }

    [Header("Configuracion del experimento")]
    public BenchmarkMode mode = BenchmarkMode.NativeActor;

    public int actorCount = 10;

    [Header("Prefabs")]
    public GameObject nativeActorPrefab;

    public GameObject gameRuleActorPrefab;

    [Header("Parametros de medicion")]
    public int warmUpFrames = 60;

    public int recordFrames = 300;
    public float gridSpacing = 2f;

    [Header("Opciones")]
    [Tooltip("Si está activo, cierra la aplicación al terminar la grabación.")]
    public bool quitOnFinish = false;

    // --- Estado interno ---
    private int currentFrame = 0;

    private bool isDone = false;
    private List<string> csvLines = new List<string>();
    private string outputPath;

    private void Start()
    {
        // Desactivar VSync y desbloquear FPS
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;

        // Nombre de archivo: benchmark_NativeActor_100actors.csv
        string filename = $"benchmark_{mode}_{actorCount}actors.csv";
        outputPath = Path.Combine(Application.persistentDataPath, filename);

        csvLines.Add("frame,fps,frameTimeMs,actorCount,version");

        SpawnActors();

        Debug.Log($"[Benchmark] Iniciando: modo={mode}, actores={actorCount}");
        Debug.Log($"[Benchmark] Warm-up: {warmUpFrames} frames | Grabacion: {recordFrames} frames");
        Debug.Log($"[Benchmark] Salida CSV: {outputPath}");
    }

    private void Update()
    {
        if (isDone) return;

        currentFrame++;

        // Fase de warm-up: ignorar estos frames
        if (currentFrame <= warmUpFrames)
        {
            if (currentFrame == warmUpFrames)
                Debug.Log("[Benchmark] Warm-up completado. Iniciando grabacion...");
            return;
        }

        // Fase de grabacion
        int recordFrame = currentFrame - warmUpFrames;

        // Time.unscaledDeltaTime es el tiempo real del frame anterior completo.
        // En esta escena minimalista (sin física, sin luces dinámicas) es una
        // buena aproximación del coste de CPU de los scripts por frame.
        float frameTimeMs = Time.unscaledDeltaTime * 1000f;
        float fps = 1f / Time.unscaledDeltaTime;

        csvLines.Add($"{recordFrame},{fps:F2},{frameTimeMs:F4},{actorCount},{mode}");

        if (recordFrame >= recordFrames)
            FinishBenchmark();
    }

    private void SpawnActors()
    {
        GameObject prefab = (mode == BenchmarkMode.NativeActor)
            ? nativeActorPrefab
            : gameRuleActorPrefab;

        if (prefab == null)
        {
            Debug.LogError($"[Benchmark] El prefab para '{mode}' no está asignado en el Inspector.");
            return;
        }

        // Distribuir actores en grid cuadrada
        int cols = Mathf.CeilToInt(Mathf.Sqrt(actorCount));
        for (int i = 0; i < actorCount; i++)
        {
            int row = i / cols;
            int col = i % cols;
            Vector3 pos = new Vector3(col * gridSpacing, 0f, row * gridSpacing);
            Instantiate(prefab, pos, Quaternion.identity);
        }
    }

    private void FinishBenchmark()
    {
        isDone = true;

        File.WriteAllLines(outputPath, csvLines, Encoding.UTF8);

        Debug.Log($"[Benchmark] Grabacion finalizada. {recordFrames} frames registrados.");
        Debug.Log($"[Benchmark] CSV guardado en: {outputPath}");

        if (quitOnFinish)
        {
            Debug.Log("[Benchmark] Cerrando aplicacion...");
            Application.Quit();
        }
    }
}