using Seguay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builds Assets/Scenes/Main.unity: an empty scene with camera, lighting, and
/// the GameManager that constructs the mall + actors procedurally at runtime.
/// Run via: unity ... -executeMethod SeguayTools.BuildScene -quit
/// </summary>
public static class SeguayTools
{
    public static void SmokeTest()
    {
        var sb = new System.Text.StringBuilder();
        try
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            var gm = UnityEngine.Object.FindFirstObjectByType<GameManager>();
            if (gm == null) { sb.AppendLine("FAIL: no GameManager in Main.unity"); }
            else
            {
                var start = typeof(GameManager).GetMethod("Start",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                start.Invoke(gm, null);
                int lambo = UnityEngine.Object.FindObjectsByType<LamborghiniAI>(UnityEngine.FindObjectsSortMode.None).Length;
                int segway = UnityEngine.Object.FindObjectsByType<SegwayPlayer>(UnityEngine.FindObjectsSortMode.None).Length;
                int renderers = UnityEngine.Object.FindObjectsByType<MeshRenderer>(UnityEngine.FindObjectsSortMode.None).Length;
                sb.AppendLine($"lambo={lambo} segway={segway} renderers={renderers} player={gm.Player != null}");
                sb.AppendLine(lambo == 6 && segway == 1 && renderers > 50 ? "PASS" : "FAIL counts");
            }
        }
        catch (System.Exception e)
        {
            sb.AppendLine("EXCEPTION: " + e);
        }
        System.IO.File.WriteAllText("smoke-out.txt", sb.ToString());
    }

    [MenuItem("Seguay/Build Main Scene")]
    public static void BuildScene()
    {
        var scene = NewSceneScene();

        // Main camera.
        var cam = new GameObject("Main Camera");
        cam.tag = "MainCamera";
        var c = cam.AddComponent<Camera>();
        c.clearFlags = CameraClearFlags.SolidColor;
        c.backgroundColor = new Color(0.55f, 0.6f, 0.7f);
        c.nearClipPlane = 0.3f;
        c.farClipPlane = 400f;
        cam.transform.position = new Vector3(0, 6f, -40f);
        cam.transform.rotation = Quaternion.identity;
        cam.AddComponent<AudioListener>();

        // Sun through the skylights + ambient fill.
        var sun = new GameObject("Sun");
        sun.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
        var light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.4f;
        light.color = new Color(1f, 0.97f, 0.9f);
        light.shadows = LightShadows.Soft;

        RenderSettings.ambientLight = new Color(0.75f, 0.76f, 0.8f);
        RenderSettings.fog = false;

        // Game manager builds everything at Start().
        var gm = new GameObject("GameManager");
        gm.AddComponent<GameManager>();

        // Enable BOTH input systems so the runtime code can use classic Input.GetAxis
        // while the project keeps the new Input System package (template default = New only).
        // Same serialized-property route the Input System package uses internally.
        var psComponent = UnityEditor.Build.Profile.BuildProfile.GetActiveComponent<UnityEditor.PlayerSettings>();
        if (psComponent != null)
        {
            var so = new SerializedObject(psComponent);
            var prop = so.FindProperty("activeInputHandler"); // 0=Old, 1=New, 2=Both
            if (prop != null && prop.intValue != 2)
            {
                prop.intValue = 2;
                so.ApplyModifiedProperties();
                Debug.Log("[SeguayTools] activeInputHandler set to Both");
            }
        }
        else
        {
            Debug.LogWarning("[SeguayTools] Could not find PlayerSettings component; input handling left as-is.");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        string path = "Assets/Scenes/Main.unity";
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };

        Debug.Log($"[SeguayTools] Scene saved to {path}");
    }

    static UnityEngine.SceneManagement.Scene NewSceneScene()
    {
        // Reuse Main if open, else make a fresh empty one.
        var existing = UnityEngine.SceneManagement.SceneManager.GetSceneByName("Main");
        if (existing.isLoaded) return existing;
        return EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
    }
}