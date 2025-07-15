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

    public static void Spawn(string prefabName, GameObject me, string offsetXExp, string offsetYExp, string offsetZExp, string extraAngleExp, Dictionary<string, GameObject> scopeList)
    {
        Parser parser = new Parser();
        foreach (var pair in scopeList)
            parser.ExpressionContext[pair.Key].Set(Utils.GetProperty(pair));

        float offsetX = (float)parser.ParseNumber(offsetXExp).GetNumber();
        float offsetY = (float)parser.ParseNumber(offsetYExp).GetNumber();
        float offsetZ = (float)parser.ParseNumber(offsetZExp).GetNumber();
        float extraAngle = (float)parser.ParseNumber(extraAngleExp).GetNumber();

        GameObject prefab = Resources.Load<GameObject>($"Prefabs/{prefabName}");
        if (prefab == null)
        {
            Debug.LogWarning($"Prefab '{prefabName}' no encontrado en Resources/Prefabs.");
            return;
        }

        GameObject newObj = Object.Instantiate(prefab);
        newObj.name = prefab.name;
        newObj.SetActive(true);

        System.Type scriptType = System.Type.GetType(prefabName);
        if (scriptType?.IsSubclassOf(typeof(MonoBehaviour)) == true)
        {
            var script = newObj.AddComponent(scriptType);
            scriptType.GetField("Active")?.SetValue(script, true);

            var propList = scriptType.GetField("propertyList")?.GetValue(script) as Dictionary<string, float>;
            if (propList != null)
            {
                foreach (var kvp in propList)
                    scriptType.GetField(kvp.Key)?.SetValue(script, kvp.Value);
            }
        }

        Vector3 spawnerPos = me.transform.position;
        float spawnerAngle = me.transform.eulerAngles.z;
        float radians = spawnerAngle * Mathf.Deg2Rad;

        Vector3 spawnPos = new Vector3(
            spawnerPos.x + offsetX * Mathf.Cos(radians) - offsetY * Mathf.Sin(radians),
            spawnerPos.y + offsetX * Mathf.Sin(radians) + offsetY * Mathf.Cos(radians),
            spawnerPos.z + offsetZ
        );

        newObj.transform.position = spawnPos;
        newObj.transform.eulerAngles = new Vector3(0, spawnerAngle + prefab.transform.eulerAngles.z + extraAngle, 0);
        newObj.transform.localScale = prefab.transform.localScale;

        if (newObj.TryGetComponent(out LineRenderer lr))
        {
            Vector3 start = spawnPos;
            float angleRad = newObj.transform.eulerAngles.y * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Sin(angleRad), 0, Mathf.Cos(angleRad));
            Vector3 end = Physics.Raycast(start, dir, out RaycastHit hit, 100f) ? hit.point : start + dir * 100f;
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
        Utils.SetProperty("this.x", obj.transform.position.x + speed * Mathf.Sin(angle) * Time.deltaTime, obj);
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

    public static void PlayParticles(string particleSystemName, GameObject obj)
    {
        ParticleSystem ps = obj.GetComponent<ParticleSystem>();
        if (ps != null && obj.name == particleSystemName && !ps.isPlaying)
        {
            ps.Play();
            return;
        }

        ParticleSystem[] systems = obj.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem childPs in systems)
        {
            if (childPs.gameObject == obj) continue;
            if (childPs.gameObject.name == particleSystemName && !childPs.isPlaying)
            {
                childPs.Play();
            }
        }
    }

    public static void StopParticles(string particleSystemName, GameObject obj)
    {
        ParticleSystem ps = obj.GetComponent<ParticleSystem>();
        if (ps != null && obj.name == particleSystemName && ps.isPlaying)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            return;
        }

        ParticleSystem[] systems = obj.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem childPs in systems)
        {
            if (childPs.gameObject == obj) continue;
            if (childPs.gameObject.name == particleSystemName && childPs.isPlaying)
            {
                childPs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }
    }

    //Nuevo
    public static void Delete(GameObject me)
    {
        Utils.RemoveFromCollisions(me);
        Object.Destroy(me);
    }

    public static void UpdateMousePosition()
    {
        var screen = GameObject.Find("MouseScreen");
        var world = GameObject.Find("MouseWorld");
        if (screen == null || world == null) return;

        screen.transform.position = Input.mousePosition;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float enter))
            world.transform.position = ray.GetPoint(enter);
    }

    public static void LookAt(string targetName, GameObject obj)
    {
        var target = GameObject.Find(targetName);
        if (target == null || obj == null) return;

        Vector3 dir = target.transform.position - obj.transform.position;
        dir.y = 0f;

        if (dir == Vector3.zero) return;

        obj.transform.rotation = Quaternion.LookRotation(dir);

        Utils.SetProperty(obj.name + ".ry", obj.transform.eulerAngles.y, obj);
    }
}