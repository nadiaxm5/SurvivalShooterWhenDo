// BenchmarkManager.cs
// Gestiona la ejecución del benchmark, el warm-up, la grabación de métricas
// y la exportación a CSV.
//
// MÉTRICA PRINCIPAL: tiempo real por physics step (ms), medido con Stopwatch.
// Con FixedUpdate, el FPS del render no es relevante; lo que escala con el número
// de actores es el tiempo que Unity tarda en procesar cada physics step completo.
//
// EXECUTION ORDER: este script usa [DefaultExecutionOrder(-1000)] para que su
// FixedUpdate corra antes que el de todos los actores. No hace falta configurar
// nada en Project Settings > Script Execution Order.
//
// INSTRUCCIONES:
// 1. Adjuntar a un GameObject vacío en la escena.
// 2. Asignar NativeActorPrefab y GameRuleActorPrefab en el Inspector.
// 3. Activar quitOnFinish en el Inspector.
// 4. Hacer Build una sola vez y lanzar con run_benchmark.bat.
//    Los parámetros se pasan por línea de comandos:
//      BenchmarkBuild.exe -mode NativeActor -actorCount 100
//    Si no se pasan argumentos, se usan los valores del Inspector.
// 5. Los CSV se guardan en Application.persistentDataPath.
//    Windows: C:\Users\<usuario>\AppData\LocalLow\<Company>\<Product>\

using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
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
    public int warmUpSteps = 60;

    public int recordSteps = 300;
    public float gridSpacing = 2f;

    [Header("Opciones")]
    [Tooltip("Si está activo, cierra la aplicación al terminar la grabación.")]
    public bool quitOnFinish = false;

    // --- Estado interno ---
    private int currentStep = 0;

    private bool isDone = false;
    private bool swStarted = false;
    private List<string> csvLines = new List<string>();
    private string outputPath;
    private Stopwatch stopwatch = new Stopwatch();

    private void Start()
    {
        // Leer parámetros desde línea de comandos si los hay (sobreescriben el Inspector)
        ParseCommandLineArgs();

        // Desactivar VSync y desbloquear FPS del render (no afecta a FixedUpdate)
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;

        string filename = $"benchmark_{mode}_{actorCount}actors.csv";
        outputPath = Path.Combine(Application.persistentDataPath, filename);

        // step: número de physics step grabado
        // stepTimeMs: tiempo real transcurrido desde el inicio del step anterior
        //             hasta el inicio de este (incluye todos los FixedUpdate de actores)
        csvLines.Add("step,stepTimeMs,actorCount,version");

        SpawnActors();

        UnityEngine.Debug.Log($"[Benchmark] Iniciando: modo={mode}, actores={actorCount}");
        UnityEngine.Debug.Log($"[Benchmark] Warm-up: {warmUpSteps} steps | Grabacion: {recordSteps} steps");
        UnityEngine.Debug.Log($"[Benchmark] Salida CSV: {outputPath}");
    }

    private void FixedUpdate()
    {
        if (isDone) return;

        // Medir tiempo desde el inicio del step anterior hasta ahora.
        // Como este script corre primero (order -1000), en el momento en que
        // llegamos aquí ya han corrido todos los FixedUpdate de los actores
        // del step anterior, por lo que el intervalo medido los incluye.
        float stepTimeMs = 0f;
        if (swStarted)
            stepTimeMs = (float)stopwatch.Elapsed.TotalMilliseconds;

        stopwatch.Restart();
        swStarted = true;

        currentStep++;

        // Fase de warm-up
        if (currentStep <= warmUpSteps)
        {
            if (currentStep == warmUpSteps)
                UnityEngine.Debug.Log("[Benchmark] Warm-up completado. Iniciando grabacion...");
            return;
        }

        // Fase de grabacion
        // InvariantCulture evita que el separador decimal sea coma en locales españoles,
        // lo que rompería el CSV al producir 5 columnas en vez de 4.
        int recordStep = currentStep - warmUpSteps;
        string stepTimeFmt = stepTimeMs.ToString("F4", System.Globalization.CultureInfo.InvariantCulture);
        csvLines.Add($"{recordStep},{stepTimeFmt},{actorCount},{mode}");

        if (recordStep >= recordSteps)
            FinishBenchmark();
    }

    private void SpawnActors()
    {
        GameObject prefab = (mode == BenchmarkMode.NativeActor)
            ? nativeActorPrefab
            : gameRuleActorPrefab;

        if (prefab == null)
        {
            UnityEngine.Debug.LogError($"[Benchmark] El prefab para '{mode}' no está asignado en el Inspector.");
            return;
        }

        int cols = Mathf.CeilToInt(Mathf.Sqrt(actorCount));
        for (int i = 0; i < actorCount; i++)
        {
            int row = i / cols;
            int col = i % cols;
            Vector3 pos = new Vector3(col * gridSpacing, 0f, row * gridSpacing);
            GameObject go = Instantiate(prefab, pos, Quaternion.identity);
            // Unity añade "(Clone)" al nombre al instanciar. Timer usa obj.name
            // para buscar el componente vía GetComponent(obj.name), así que
            // restauramos el nombre original del prefab para que lo encuentre.
            go.name = prefab.name;
        }
    }

    private void FinishBenchmark()
    {
        isDone = true;
        stopwatch.Stop();

        File.WriteAllLines(outputPath, csvLines, Encoding.UTF8);

        UnityEngine.Debug.Log($"[Benchmark] Grabacion finalizada. {recordSteps} steps registrados.");
        UnityEngine.Debug.Log($"[Benchmark] CSV guardado en: {outputPath}");

        if (quitOnFinish)
        {
            UnityEngine.Debug.Log("[Benchmark] Cerrando aplicacion...");
            Application.Quit();
        }
    }

    private void ParseCommandLineArgs()
    {
        string[] args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == "-mode")
            {
                if (System.Enum.TryParse(args[i + 1], out BenchmarkMode parsed))
                    mode = parsed;
                else
                    UnityEngine.Debug.LogWarning($"[Benchmark] Valor de -mode no reconocido: '{args[i + 1]}'. Usando el del Inspector.");
            }
            else if (args[i] == "-actorCount")
            {
                if (int.TryParse(args[i + 1], out int count))
                    actorCount = count;
                else
                    UnityEngine.Debug.LogWarning($"[Benchmark] Valor de -actorCount no válido: '{args[i + 1]}'. Usando el del Inspector.");
            }
        }
    }
}