using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditorInternal;

public static class Scripts
{
    public static void Create(List<ActorJson> actorList)
    {
        foreach (ActorJson actor in actorList)
        {
            List<string> tags = new List<string>(InternalEditorUtility.tags);
            List<string> mouseEvents = new List<string>();
            List<string> scope = new List<string>();
            List<string> spawns = new List<string>();
            List<string> properties = new List<string>();
            string scriptsPath = "Assets/Resources/Scripts/" + actor.ActorName + ".cs";
            StreamWriter outfile = new StreamWriter(scriptsPath);
            bool hasCollision = false;

            // Header
            outfile.WriteLine("using UnityEngine;");
            outfile.WriteLine("using System.Collections.Generic;");
            outfile.WriteLine("");
            outfile.WriteLine("public class " + actor.ActorName + " : MonoBehaviour {");

            // Properties
            outfile.WriteLine("    public bool Active = " + actor.Active.ToString().ToLower() + ";");
            foreach (string p in actor.Properties)
            {
                properties.Add(p);
                outfile.WriteLine("    public float " + p + "f;");
            }

            // Acumuladores de estructuras
            string joinProperties = string.Join(";", properties);
            string joinSpawns = string.Join(",", spawns);
            string joinScope = "";

            // Diccionarios
            if (joinProperties.Length > 0)
                outfile.WriteLine("    public Dictionary<string, float> propertyList = new Dictionary<string, float>();");

            // Separar sentencias en Update y FixedUpdate
            List<SentenceJson> updateSentences = new List<SentenceJson>();
            List<SentenceJson> fixedSentences = new List<SentenceJson>();

            foreach (SentenceJson s in actor.Script)
            {
                bool isUpdate = s.When.Any(w => w.Contains("Keyboard") || w.Contains("Touch"));
                if (isUpdate) updateSentences.Add(s);
                else fixedSentences.Add(s);
            }

            if (fixedSentences.Any())
            {
                outfile.WriteLine("    void FixedUpdate(){");
                foreach (SentenceJson s in fixedSentences)
                {
                    if (s.When.Any())
                    {
                        outfile.Write("        if(");
                        foreach (string c in s.When)
                        {
                            string newC = c;
                            if (c.Contains("Collision")) hasCollision = true;
                            else if (c.Contains("Touch")) mouseEvents.Add(StringToElement(c));
                            else
                            {
                                scope.Add(c);
                                newC = c;
                            }
                            outfile.Write("Condition." + StringToCommand(newC));
                            if (s.When.Last() != c) outfile.Write(" && ");
                        }
                        outfile.WriteLine("){");
                    }
                    else
                    {
                        outfile.WriteLine("        {");
                    }

                    foreach (string a in s.Do)
                    {
                        string newA = a;
                        if (a.Contains("Spawn")) spawns.Add(StringToElement(newA));
                        scope.Add(a);

                        outfile.WriteLine("            Action." + StringToCommand(newA) + ";");
                    }
                    outfile.WriteLine("        }");
                }
                outfile.WriteLine("    }");
            }

            // Update
            if (updateSentences.Any())
            {
                outfile.WriteLine("    void Update(){");
                foreach (SentenceJson s in updateSentences)
                {
                    if (s.When.Any())
                    {
                        outfile.Write("        if(");
                        foreach (string c in s.When)
                        {
                            string newC = c;
                            if (c.Contains("Collision")) hasCollision = true;
                            else if (c.Contains("Touch")) mouseEvents.Add(StringToElement(c));
                            else
                            {
                                scope.Add(c);
                                newC = c;
                            }
                            outfile.Write("Condition." + StringToCommand(newC));
                            if (s.When.Last() != c) outfile.Write(" && ");
                        }
                        outfile.WriteLine("){");
                    }
                    else
                    {
                        outfile.WriteLine("        {");
                    }

                    foreach (string a in s.Do)
                    {
                        string newA = a;
                        if (a.Contains("Spawn")) spawns.Add(StringToElement(newA));
                        scope.Add(a);

                        outfile.WriteLine("            Action." + StringToCommand(newA) + ";");
                    }
                    outfile.WriteLine("        }");
                }
                outfile.WriteLine("    }");
            }

            // Awake (acumulador)
            List<string> awakeLines = new List<string>();
            if (joinProperties.Length != 0)
                awakeLines.Add("        propertyList = Utils.CreateProperties(\"" + joinProperties + "\");");
            if (spawns.Count > 0)
            {
                string joinSpawnsNow = string.Join(",", spawns);
            }

            // Start
            scope = scope.Distinct().ToList();
            joinScope = string.Join(";", scope);
            if (joinScope.Length != 0)
                outfile.WriteLine("    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();");

            outfile.WriteLine("    void Start() {");
            if (joinScope.Length != 0)
                outfile.WriteLine("        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),\"" + joinScope + "\");");
            outfile.WriteLine("        if (Active) gameObject.SetActive(true);");
            outfile.WriteLine("        else gameObject.SetActive(false);");
            outfile.WriteLine("    }");

            // Collisions
            if (hasCollision)
            {
                tags = tags.Distinct().ToList();
                outfile.WriteLine("    public Dictionary<string, HashSet<GameObject>> TagCollisions = new Dictionary<string, HashSet<GameObject>>();");
                foreach (string t in tags)
                    awakeLines.Add("        TagCollisions[\"" + t + "\"] = new HashSet<GameObject>();");
                outfile.WriteLine("    void OnTriggerEnter(Collider other) {");
                outfile.WriteLine("        if (TagCollisions.ContainsKey(other.tag))");
                outfile.WriteLine("            TagCollisions[other.tag].Add(other.gameObject);");
                outfile.WriteLine("    }");

                outfile.WriteLine("    void OnTriggerExit(Collider other) {");
                outfile.WriteLine("        if (TagCollisions.ContainsKey(other.tag))");
                outfile.WriteLine("            TagCollisions[other.tag].Remove(other.gameObject);");
                outfile.WriteLine("    }");
            }

            // Escribir Awake
            if (awakeLines.Any())
            {
                outfile.WriteLine("    void Awake() {");
                foreach (string line in awakeLines)
                    outfile.WriteLine(line);
                outfile.WriteLine("    }");
            }

            // Mouse Events
            if (mouseEvents.Any())
            {
                foreach (string e in mouseEvents)
                {
                    outfile.WriteLine("    public bool Mouse" + e + " = false;");
                    outfile.WriteLine("    void OnMouse" + e + "(){");
                    outfile.WriteLine("        Mouse" + e + "=true;");
                    outfile.WriteLine("    }");
                }
            }

            // Cierre clase
            outfile.WriteLine("}");
            outfile.Close();
        }
    }

    private static string StringToCommand(string element)
    {// traslate a game.json comand into a valid unity command
        int init = element.IndexOf("(");
        int end = element.LastIndexOf(")");
        string name = element.Substring(0, init);
        string command = name;
        string rest = element.Substring(init + 1, end - init - 1);
        string[] parameters = rest.Split(new string[] { "," }, StringSplitOptions.None);
        command += "(";
        int counter = 0;
        foreach (string s in parameters)
        {
            counter++;
            command += "\"" + s + "\"";
            if (parameters.Length != counter) command += ",";
        }
        if (name == "Compare" || name == "Edit" || name == "Check") command += ",scopeList)";
        else if (name == "Move" || name == "MoveTo" || name == "NavigateTo" || name == "RotateTo" || name == "Rotate" || name == "Push" || name == "PushTo" || name == "Torque") command += ",gameObject,scopeList)";
        else if (name == "Collision" || name == "Animate" || name == "PlaySound" || name == "StopSound" || name == "PlayParticles" || name == "StopParticles") command += ",gameObject)";
        else if (name == "Keyboard" || name == "Touch") command += ")";
        else if (name == "Delete") command = "Delete(gameObject)";
        else if (name == "QuitGame" || name == "LoadScene") command = name + "()";
        else if (name == "Spawn")
        {
            string prefab = parameters[0];
            command = $"Spawn(\"{prefab}\", gameObject";

            List<string> extraParams = new List<string>();
            for (int i = 2; i < parameters.Length; i++)
                extraParams.Add($"\"{parameters[i].Trim()}\"");

            while (extraParams.Count < 6)
                extraParams.Add("\"0\"");

            foreach (string param in extraParams)
                command += $", {param}";

            command += ", scopeList)";
        }
        return (command);
    }

    private static string StringToElement(string element)
    {
        int init = element.IndexOf("(");
        int end = element.LastIndexOf(")");
        string tag = element.Substring(init + 1, end - init - 1);
        return (tag);
    }

    public static void CreateGameManager(SceneJson scene)
    {
        string path = "Assets/Resources/Scripts/GameManager.cs";

        using (StreamWriter outfile = new StreamWriter(path))
        {
            outfile.WriteLine("using UnityEngine;");
            outfile.WriteLine("");
            outfile.WriteLine("public class GameManager : MonoBehaviour");
            outfile.WriteLine("{");
            outfile.WriteLine("    public static GameManager Instance { get; private set; }");
            outfile.WriteLine("    private Camera mainCamera;");
            outfile.WriteLine("    private Light sunLight;");
            outfile.WriteLine("    private AudioSource audioSource;");
            outfile.WriteLine("");

            outfile.WriteLine($"    public string GameName = \"{scene.GameName ?? "Unknown"}\";");

            // ScreenResolution 1920x1080 default
            if (scene.ScreenResolution != null && scene.ScreenResolution.Length >= 2)
                outfile.WriteLine($"    public Vector2 ScreenResolution = new Vector2({scene.ScreenResolution[0].ToString(System.Globalization.CultureInfo.InvariantCulture)}f, {scene.ScreenResolution[1].ToString(System.Globalization.CultureInfo.InvariantCulture)}f);");
            else
                outfile.WriteLine("    public Vector2 ScreenResolution = new Vector2(1920f, 1080f);");

            // CameraPosition (0, 1, -10) default
            if (scene.CameraPosition != null && scene.CameraPosition.Length >= 3)
                outfile.WriteLine($"    public Vector3 CameraPosition = new Vector3({scene.CameraPosition[0].ToString(System.Globalization.CultureInfo.InvariantCulture)}f, {scene.CameraPosition[1].ToString(System.Globalization.CultureInfo.InvariantCulture)}f, {scene.CameraPosition[2].ToString(System.Globalization.CultureInfo.InvariantCulture)}f);");
            else
                outfile.WriteLine("    public Vector3 CameraPosition = new Vector3(0f, 1f, -10f);");

            // CameraRotation (0, 0, 0) default
            if (scene.CameraRotation != null && scene.CameraRotation.Length >= 3)
                outfile.WriteLine($"    public Vector3 CameraRotation = new Vector3({scene.CameraRotation[0].ToString(System.Globalization.CultureInfo.InvariantCulture)}f, {scene.CameraRotation[1].ToString(System.Globalization.CultureInfo.InvariantCulture)}f, {scene.CameraRotation[2].ToString(System.Globalization.CultureInfo.InvariantCulture)}f);");
            else
                outfile.WriteLine("    public Vector3 CameraRotation = new Vector3(0f, 0f, 0f);");

            // SunPosition (0, 3, 0) default
            if (scene.SunPosition != null && scene.SunPosition.Length >= 3)
                outfile.WriteLine($"    public Vector3 SunPosition = new Vector3({scene.SunPosition[0].ToString(System.Globalization.CultureInfo.InvariantCulture)}f, {scene.SunPosition[1].ToString(System.Globalization.CultureInfo.InvariantCulture)}f, {scene.SunPosition[2].ToString(System.Globalization.CultureInfo.InvariantCulture)}f);");
            else
                outfile.WriteLine("    public Vector3 SunPosition = new Vector3(0f, 3f, 0f);");

            // SunRotation (50, -30, 0) default
            if (scene.SunRotation != null && scene.SunRotation.Length >= 3)
                outfile.WriteLine($"    public Vector3 SunRotation = new Vector3({scene.SunRotation[0].ToString(System.Globalization.CultureInfo.InvariantCulture)}f, {scene.SunRotation[1].ToString(System.Globalization.CultureInfo.InvariantCulture)}f, {scene.SunRotation[2].ToString(System.Globalization.CultureInfo.InvariantCulture)}f);");
            else
                outfile.WriteLine("    public Vector3 SunRotation = new Vector3(50f, -30f, 0f);");

            // SunColor (255, 255, 255) default
            if (scene.SunColor != null && scene.SunColor.Length >= 3)
                outfile.WriteLine($"    public Color SunColor = new Color32({scene.SunColor[0]}, {scene.SunColor[1]}, {scene.SunColor[2]}, 255);");
            else
                outfile.WriteLine("    public Color SunColor = new Color32(255, 255, 255, 255);");

            // SunAmbientColor (128, 128, 128) default
            if (scene.SunAmbientColor != null && scene.SunAmbientColor.Length >= 3)
                outfile.WriteLine($"    public Color SunAmbientColor = new Color32({scene.SunAmbientColor[0]}, {scene.SunAmbientColor[1]}, {scene.SunAmbientColor[2]}, 255);");
            else
                outfile.WriteLine("    public Color SunAmbientColor = new Color32(128, 128, 128, 255);");

            // BackgroundColor (0, 0, 0) default
            if (scene.BackgroundColor != null && scene.BackgroundColor.Length >= 3)
                outfile.WriteLine($"    public Color BackgroundColor = new Color32({scene.BackgroundColor[0]}, {scene.BackgroundColor[1]}, {scene.BackgroundColor[2]}, 255);");
            else
                outfile.WriteLine("    public Color BackgroundColor = new Color32(0, 0, 0, 255);");

            // Gravity (0, -9.81, 0) default
            if (scene.Gravity != null && scene.Gravity.Length >= 3)
                outfile.WriteLine($"    public Vector3 Gravity = new Vector3({scene.Gravity[0].ToString(System.Globalization.CultureInfo.InvariantCulture)}f, {scene.Gravity[1].ToString(System.Globalization.CultureInfo.InvariantCulture)}f, {scene.Gravity[2].ToString(System.Globalization.CultureInfo.InvariantCulture)}f);");
            else
                outfile.WriteLine("    public Vector3 Gravity = new Vector3(0f, -9.81f, 0f);");

            outfile.WriteLine("    public string SoundTrack");
            outfile.WriteLine("    {");
            outfile.WriteLine("        get");
            outfile.WriteLine("        {");
            outfile.WriteLine("            if (audioSource != null && audioSource.clip != null)");
            outfile.WriteLine("                return audioSource.clip.name;");
            outfile.WriteLine("            return \"\";");
            outfile.WriteLine("        }");
            outfile.WriteLine("    }");

            outfile.WriteLine("    public float FPS { get; private set; }");

            outfile.WriteLine("    public float TimeValue { get; private set; }");
            outfile.WriteLine("    public float DeltaTime { get; private set; }");

            outfile.WriteLine("    public Vector3 Mouse = Vector3.zero;");
            outfile.WriteLine("    public Vector3 MouseWorld = Vector3.zero;");
            outfile.WriteLine("");

            // Custom variables
            if (scene.CustomVariables != null && scene.CustomVariables.Count > 0)
            {
                outfile.WriteLine("    // Custom Global Variables");

                foreach (var customVar in scene.CustomVariables)
                {
                    if (!string.IsNullOrEmpty(customVar.name) && !string.IsNullOrEmpty(customVar.type))
                    {
                        string fieldDeclaration = GenerateCustomVariableDeclaration(customVar);
                        if (!string.IsNullOrEmpty(fieldDeclaration))
                        {
                            outfile.WriteLine($"    {fieldDeclaration}");
                        }
                    }
                }
            }

            outfile.WriteLine("    void Start()");
            outfile.WriteLine("    {");
            outfile.WriteLine("        if (Instance == null)");
            outfile.WriteLine("        {");
            outfile.WriteLine("            Instance = this;");
            outfile.WriteLine("            DontDestroyOnLoad(gameObject);");
            outfile.WriteLine("        }");
            outfile.WriteLine("        else");
            outfile.WriteLine("            Destroy(gameObject);");
            outfile.WriteLine("        ");
            outfile.WriteLine("        mainCamera = GetComponentInChildren<Camera>();");
            outfile.WriteLine("        sunLight = GetComponentInChildren<Light>();");
            outfile.WriteLine("        audioSource = GetComponent<AudioSource>();");
            outfile.WriteLine("        ");
            outfile.WriteLine("        ApplyCameraSettings();");
            outfile.WriteLine("        ApplySunSettings();");
            outfile.WriteLine("        ApplyGlobalSettings();");
            outfile.WriteLine("    }");
            outfile.WriteLine("");

            outfile.WriteLine("    void Update()");
            outfile.WriteLine("    {");
            outfile.WriteLine("        UpdateRuntimeVariables();");
            outfile.WriteLine("    }");
            outfile.WriteLine("");

            outfile.WriteLine("    void FixedUpdate()");
            outfile.WriteLine("    {");
            outfile.WriteLine("        UpdateMousePosition();");
            outfile.WriteLine("        ApplyCameraSettings();");
            outfile.WriteLine("        ApplySunSettings();");
            outfile.WriteLine("    }");
            outfile.WriteLine("");

            outfile.WriteLine("    private void UpdateRuntimeVariables()");
            outfile.WriteLine("    {");
            outfile.WriteLine("        TimeValue = Time.time;");
            outfile.WriteLine("        DeltaTime = Time.deltaTime;");
            outfile.WriteLine("        FPS = 1.0f / Time.deltaTime;");
            outfile.WriteLine("    }");
            outfile.WriteLine("");

            outfile.WriteLine("    private void UpdateMousePosition()");
            outfile.WriteLine("    {");
            outfile.WriteLine("        if (mainCamera != null)");
            outfile.WriteLine("        {");
            outfile.WriteLine("            Mouse = Input.mousePosition;");
            outfile.WriteLine("            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);");
            outfile.WriteLine("            if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float enter))");
            outfile.WriteLine("                MouseWorld = ray.GetPoint(enter);");
            outfile.WriteLine("        }");
            outfile.WriteLine("    }");
            outfile.WriteLine("");

            outfile.WriteLine("    private void ApplyCameraSettings()");
            outfile.WriteLine("    {");
            outfile.WriteLine("        if (mainCamera != null)");
            outfile.WriteLine("        {");
            outfile.WriteLine("            mainCamera.transform.position = CameraPosition;");
            outfile.WriteLine("            mainCamera.transform.eulerAngles = CameraRotation;");
            outfile.WriteLine("            mainCamera.backgroundColor = BackgroundColor;");
            outfile.WriteLine("        }");
            outfile.WriteLine("    }");
            outfile.WriteLine("");

            outfile.WriteLine("    private void ApplySunSettings()");
            outfile.WriteLine("    {");
            outfile.WriteLine("        if (sunLight != null)");
            outfile.WriteLine("        {");
            outfile.WriteLine("            sunLight.transform.position = SunPosition;");
            outfile.WriteLine("            sunLight.transform.eulerAngles = SunRotation;");
            outfile.WriteLine("            sunLight.color = SunColor;");
            outfile.WriteLine("            RenderSettings.ambientLight = SunAmbientColor;");
            outfile.WriteLine("        }");
            outfile.WriteLine("        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;");
            outfile.WriteLine("    }");
            outfile.WriteLine("");

            outfile.WriteLine("    private void ApplyGlobalSettings()");
            outfile.WriteLine("    {");
            outfile.WriteLine("        Physics.gravity = Gravity;");
            outfile.WriteLine("        if (ScreenResolution != Vector2.zero)");
            outfile.WriteLine("            Screen.SetResolution((int)ScreenResolution.x, (int)ScreenResolution.y, true);");
            outfile.WriteLine("    }");
            outfile.WriteLine("");

            outfile.WriteLine("}");
        }
    }

    private static string GenerateCustomVariableDeclaration(CustomVariable customVar)
    {
        string name = customVar.name;
        string type = customVar.type.ToLower();

        switch (type)
        {
            case "int":
                return $"public int {name} = {customVar.intValue};";
            case "float":
                return $"public float {name} = {customVar.floatValue.ToString(System.Globalization.CultureInfo.InvariantCulture)}f;";
            case "string":
                return $"public string {name} = \"{customVar.stringValue}\";";
            case "bool":
                return $"public bool {name} = {customVar.boolValue.ToString().ToLower()};";
            case "vector2":
                if (customVar.arrayValue != null && customVar.arrayValue.Length >= 2)
                {
                    string x = customVar.arrayValue[0].ToString(System.Globalization.CultureInfo.InvariantCulture);
                    string y = customVar.arrayValue[1].ToString(System.Globalization.CultureInfo.InvariantCulture);
                    return $"public Vector2 {name} = new Vector2({x}f, {y}f);";
                }
                break;

            case "vector3":
                if (customVar.arrayValue != null && customVar.arrayValue.Length >= 3)
                {
                    string x = customVar.arrayValue[0].ToString(System.Globalization.CultureInfo.InvariantCulture);
                    string y = customVar.arrayValue[1].ToString(System.Globalization.CultureInfo.InvariantCulture);
                    string z = customVar.arrayValue[2].ToString(System.Globalization.CultureInfo.InvariantCulture);
                    return $"public Vector3 {name} = new Vector3({x}f, {y}f, {z}f);";
                }
                break;
        }
        return null;
    }
}