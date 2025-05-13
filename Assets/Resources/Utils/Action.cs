using B83.LogicExpressionParser;
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public static class Action
{
    public static void Edit(string property, string valueExp, Dictionary<string, GameObject> scopeList)
    {
        Parser parser = new Parser();
        foreach (KeyValuePair<string, GameObject> s in scopeList)
        {
            parser.ExpressionContext[s.Key].Set(Utils.GetProperty(s));
        }
        float value = (float)parser.ParseNumber(valueExp).GetNumber();
        GameObject obj = scopeList[property];
        Utils.SetProperty(property, value, obj);
    }

    public static void Spawn(string prefabName, GameObject me)
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/" + prefabName);
        GameObject newObj = Object.Instantiate(prefab);
        newObj.name = prefab.name;
        newObj.SetActive(true);

        //Obtener el tipo del script generado (por nombre de clase)
        System.Type scriptType = System.Type.GetType(prefabName);

        //Si falla, buscar en todos los tipos cargados (fallback)
        if (scriptType == null)
        {
            foreach (var assembly in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                scriptType = assembly.GetType(prefabName);
                if (scriptType != null) break;
            }
        }

        //Si encontramos el tipo, añadirlo como componente
        if (scriptType != null && scriptType.IsSubclassOf(typeof(MonoBehaviour)))
        {
            var script = newObj.AddComponent(scriptType);

            // Activar y aplicar propiedades
            var activeField = scriptType.GetField("Active");
            if (activeField != null) activeField.SetValue(script, true);

            var propListField = scriptType.GetField("propertyList");
            if (propListField != null)
            {
                Dictionary<string, float> propertyList = (Dictionary<string, float>)propListField.GetValue(script);
                if (propertyList != null)
                {
                    foreach (var pair in propertyList)
                    {
                        var field = scriptType.GetField(pair.Key);
                        if (field != null)
                            field.SetValue(script, pair.Value);
                    }
                }
            }
        }

        // Posicionamiento
        newObj.transform.position = me.transform.position;
        newObj.transform.eulerAngles = me.transform.eulerAngles;
        newObj.transform.localScale = prefab.transform.localScale;

        // Lógica especial si tiene LineRenderer (para el rayo visual)
        LineRenderer lr = newObj.GetComponent<LineRenderer>();
        if (lr != null)
        {
            Vector3 start = newObj.transform.position;
            float angle = newObj.transform.eulerAngles.y * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Sin(angle), 0, Mathf.Cos(angle));

            Vector3 end = start + dir * 100f;
            if (Physics.Raycast(start, dir, out RaycastHit hit, 100f))
            {
                end = hit.point;
            }

            lr.SetPosition(0, start);
            lr.SetPosition(1, end);
        }
    }

    public static void Animation(string state, GameObject obj)
    {
        obj.GetComponent<Animator>().SetInteger("State", int.Parse(state));
    }

    public static void Move(string angleExp, string speedExp, GameObject obj, Dictionary<string, GameObject> scopeList)
    {
        Parser parser = new Parser();
        foreach (KeyValuePair<string, GameObject> s in scopeList)
            parser.ExpressionContext[s.Key].Set(Utils.GetProperty(s));
        float angle = (float)parser.ParseNumber(angleExp).GetNumber() * Mathf.Deg2Rad;
        float speed = (float)parser.ParseNumber(speedExp).GetNumber();
        Utils.SetProperty("this.x", obj.transform.position.x + speed * Mathf.Sin(angle) * Time.deltaTime, obj); //Intercambiado Sin x Cos z
        Utils.SetProperty("this.z", obj.transform.position.z + speed * Mathf.Cos(angle) * Time.deltaTime, obj);
    }

    public static void MoveTo(string xExp, string zExp, string speedExp, GameObject obj, Dictionary<string, GameObject> scopeList)
    {
        Parser parser = new Parser();
        foreach (KeyValuePair<string, GameObject> s in scopeList)
            parser.ExpressionContext[s.Key].Set(Utils.GetProperty(s));
        float x = (float)parser.ParseNumber(xExp).GetNumber();
        float z = (float)parser.ParseNumber(zExp).GetNumber();
        float speed = (float)parser.ParseNumber(speedExp).GetNumber();
        Utils.SetProperty("this.x", obj.transform.position.x + speed * (x - obj.transform.position.x) * Time.deltaTime, obj);
        Utils.SetProperty("this.z", obj.transform.position.z + speed * (z - obj.transform.position.z) * Time.deltaTime, obj);
    }

    public static void NavigateTo(string xExp, string zExp, string speedExp, GameObject obj, Dictionary<string, GameObject> scopeList)
    {
        Parser parser = new Parser();
        foreach (KeyValuePair<string, GameObject> s in scopeList)
            parser.ExpressionContext[s.Key].Set(Utils.GetProperty(s));

        float x = (float)parser.ParseNumber(xExp).GetNumber();
        float z = (float)parser.ParseNumber(zExp).GetNumber();
        float speed = (float)parser.ParseNumber(speedExp).GetNumber();
        NavMeshAgent agent = obj.GetComponent<NavMeshAgent>();
        agent.speed = speed;
        agent.SetDestination(new Vector3(x, obj.transform.position.y, z));
    }

    public static void LoadScene()
    {
        SceneManager.LoadScene(0);
    }

    public static void QuitGame()
    {
        Application.Quit();
    }

    public static void PlaySound(string audioClip, GameObject obj)
    {
        AudioSource[] audios = obj.GetComponents<AudioSource>();
        foreach (AudioSource audio in audios)
            if (audio.clip.name == audioClip && !audio.isPlaying) audio.Play();
    }

    public static void StopSound(string audioClip, GameObject obj)
    {
        AudioSource[] audios = obj.GetComponents<AudioSource>();
        foreach (AudioSource audio in audios)
            if (audio.clip.name == audioClip) audio.Stop();
    }

    //Nuevo
    public static void Delete(GameObject me)
    {
        Utils.RemoveFromCollisions(me);
        Object.Destroy(me);
    }

    public static void UpdateMousePosition()
    {
        GameObject mouseScreen = GameObject.Find("MouseScreen");
        GameObject mouseWorld = GameObject.Find("MouseWorld");
        if (mouseScreen == null || mouseWorld == null)
        {
            Debug.LogWarning("[UpdateMousePosition] MouseScreen o MouseWorld no encontrados.");
            return;
        }

        // Actualiza MouseScreen
        Vector3 screenPos = Input.mousePosition;
        mouseScreen.transform.position = screenPos;

        // Lanza un rayo desde la cámara al punto del mouse
        Ray ray = Camera.main.ScreenPointToRay(screenPos);

        // Define el plano donde se moverá el mouse en el mundo
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0, 0, 0)); // y=0, cambia si necesitas otro nivel

        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 worldPos = ray.GetPoint(enter);
            mouseWorld.transform.position = worldPos;

            Debug.Log($"[UpdateMousePosition] MouseScreen: {screenPos} → MouseWorld: {worldPos}");
        }
        else
        {
            Debug.LogWarning("[UpdateMousePosition] El rayo no colisionó con el plano.");
        }
    }

    public static void LookAt(string targetName, GameObject obj, Dictionary<string, GameObject> scopeList)
    {
        GameObject target = GameObject.Find(targetName);
        if (target == null)
        {
            Debug.LogWarning("LookAt: No se encontró el GameObject con nombre: " + targetName);
            return;
        }

        Vector3 direction = target.transform.position - obj.transform.position;
        direction.y = 0f; // solo rotación en el plano horizontal

        if (direction == Vector3.zero)
        {
            Debug.Log("LookAt: El objeto ya está en la posición del objetivo.");
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.MoveRotation(targetRotation); // usar física si existe Rigidbody
        }
        else
        {
            obj.transform.rotation = targetRotation;
        }

        Debug.Log($"[LookAt] '{obj.name}' rotado hacia '{target.name}' en dirección: {direction}");
    }
}