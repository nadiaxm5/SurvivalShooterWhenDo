// NativeActor.cs
// Versión A del benchmark: comportamiento equivalente implementado directamente en C#.
// Sin diccionarios, sin reflexión, sin Parser. Representa el coste real de escribir
// el mismo comportamiento a mano, que es el punto de comparación natural para GameRule.

using UnityEngine;

public class NativeActor : MonoBehaviour
{
    public float Health = 100f;
    public float maxHealth = 100f;
    public float speed = 1f;

    private float timerAccum = 0f;

    private void FixedUpdate()
    {
        // Regla 1: equivalente a when( Compare(Health > 0) ) do( Edit(Health, Health - 1) )
        if (Health > 0f)
            Health -= 1f;

        // Regla 2: equivalente a when( Timer(2) ) do( Edit(Health, maxHealth) )
        // En FixedUpdate, Time.deltaTime devuelve Time.fixedDeltaTime (0.02s a 50 Hz)
        timerAccum += Time.deltaTime;
        if (timerAccum >= 2f)
        {
            Health = maxHealth;
            timerAccum = 0f;
        }

        // Regla 3: equivalente a do( Move(speed, 0, 90, 0) ) — movimiento en eje X
        // (ry=90 en el DSL produce direction=(1,0,0); aquí usamos la asignación directa)
        transform.position += new Vector3(speed * Time.deltaTime, 0f, 0f);
    }
}