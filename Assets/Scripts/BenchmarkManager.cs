// BenchmarkManager.cs
// Gestiona la ejecución del benchmark, el warm-up, la grabación de métricas
// y la exportación a CSV.
//
// MÉTRICA PRINCIPAL: tiempo de cómputo real por physics step (ms).
// El Stopwatch arranca al INICIO de este FixedUpdate (orden -1000, antes de
// todos los actores) y se detiene al FINAL del FixedUpdate de BenchmarkEnd
// (orden +1000, después de todos los actores). El intervalo medido es el tiempo
// real que tardan en ejecutarse todos los FixedUpdate de los actores en ese
// paso, sin incluir el tiempo de espera hasta el siguiente tick de física.
//
// EXECUTION ORDER:
//   BenchmarkManager : -1000  (primero — arranca el cronómetro)
//   Actores          :     0  (orden por defecto)
//   BenchmarkEnd     : +1000  (último — detiene el cronómetro y registra)
//
// INSTRUCCIONES:
// 1. Adjuntar BenchmarkManager a un GameObject vacío en la escena.
// 2. Adjuntar BenchmarkEnd al MISMO GameObject (o a cualquier otro activo).
// 3. Asignar NativeActorPrefab y GameRuleActorPrefab en el Inspector.
// 4. Activar quitOnFinish en el Inspector.
// 5. Hacer Build una sola vez y lanzar con run_benchmark.bat.
//    Los parámetros se pasan por línea de comandos:
//      BenchmarkBuild.exe -mode NativeActor -actorCount 100
//    Si no se pasan argumentos, se usan los valores del Inspector.
// 6. Los CSV se guardan en Application.persistentDataPath.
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
    private List<string> csvLines = new List<string>();
    private string outputPath;

    // El Stopwatch es público para que BenchmarkEnd pueda leerlo.
    // Se arranca aquí (orden -1000) y se detiene en BenchmarkEnd (orden +1000).
    public Stopwatch stepwatch = new Stopwatch();

    // Actores GameRule instanciados, para registrarlos en el scheduler central.
    private readonly List<IGameRuleActor> gameRuleActors = new List<IGameRuleActor>();
    private bool schedulerReady = false;

    private void Start()
    {
        ParseCommandLineArgs();

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;

        string filename = $"benchmark_{mode}_{actorCount}actors.csv";
        outputPath = Path.Combine(Application.persistentDataPath, filename);

        // stepComputeMs: tiempo de cómputo real de todos los FixedUpdate de
        // actores en ese paso (medido entre orden -1000 y orden +1000).
        csvLines.Add("step,stepComputeMs,actorCount,version");

        SpawnActors();

        UnityEngine.Debug.Log($"[Benchmark] Iniciando: modo={mode}, actores={actorCount}");
        UnityEngine.Debug.Log($"[Benchmark] Warm-up: {warmUpSteps} steps | Grabacion: {recordSteps} steps");
        UnityEngine.Debug.Log($"[Benchmark] Salida CSV: {outputPath}");
    }

    private void FixedUpdate()
    {
        if (isDone) return;

        // En modo GameRule los actores se evaluan a traves del scheduler central,
        // no con un FixedUpdate propio. Se registran aqui (no en Start) para que
        // ocurra despues del Build() del GameManager generado (orden -100), que se
        // ejecuta en su Start y limpia el scheduler. Build(vacio) descarta cualquier
        // registro por nombre y deja exactamente los N actores del benchmark.
        if (!schedulerReady)
        {
            if (mode == BenchmarkMode.GameRule)
            {
                ActorScheduler.Build(new string[0]);
                foreach (IGameRuleActor a in gameRuleActors)
                    ActorScheduler.RegisterSpawned(a);
            }
            schedulerReady = true;
        }

        // Arrancar el cronómetro al inicio del paso, antes de que corran los actores.
        stepwatch.Restart();

        currentStep++;

        if (currentStep == warmUpSteps)
            UnityEngine.Debug.Log("[Benchmark] Warm-up completado. Iniciando grabacion...");
    }

    // Llamado por BenchmarkEnd al final del mismo paso de física.
    public void RecordStep(float computeMs)
    {
        if (isDone) return;
        if (currentStep <= warmUpSteps) return;

        int recordStep = currentStep - warmUpSteps;

        // InvariantCulture evita separador decimal coma en locales españoles.
        string timeFmt = computeMs.ToString("F4", System.Globalization.CultureInfo.InvariantCulture);
        csvLines.Add($"{recordStep},{timeFmt},{actorCount},{mode}");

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
            if (mode == BenchmarkMode.GameRule && go.TryGetComponent(out IGameRuleActor gr))
                gameRuleActors.Add(gr);
        }
    }

    private void FinishBenchmark()
    {
        isDone = true;
        stepwatch.Stop();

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