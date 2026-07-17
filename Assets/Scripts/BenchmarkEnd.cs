// BenchmarkEnd.cs
// Detiene el cronómetro al final del paso de física y registra el resultado.
//
// Este script corre con orden +1000 (después de todos los actores).
// BenchmarkManager (orden -1000) arranca el Stopwatch justo antes de que
// los actores ejecuten su FixedUpdate; este script lo detiene justo después.
// El tiempo medido es el coste de cómputo real de los actores en ese paso,
// sin incluir el tiempo de espera hasta el siguiente tick de física.
//
// INSTRUCCIONES:
// Adjuntar este script al mismo GameObject que BenchmarkManager (o a cualquier
// otro GameObject activo en la escena). No requiere configuración adicional.

using UnityEngine;

[DefaultExecutionOrder(1000)]
public class BenchmarkEnd : MonoBehaviour
{
    private BenchmarkManager manager;

    private void Start()
    {
        manager = FindFirstObjectByType<BenchmarkManager>();
        if (manager == null)
            Debug.LogError("[BenchmarkEnd] No se encontró BenchmarkManager en la escena.");
    }

    private void FixedUpdate()
    {
        if (manager == null) return;

        // Detener el cronómetro: en este punto ya han corrido todos los
        // FixedUpdate de los actores (orden 0), pero aún no ha dormido Unity.
        manager.stepwatch.Stop();
        float computeMs = (float)manager.stepwatch.Elapsed.TotalMilliseconds;

        manager.RecordStep(computeMs);
    }
}