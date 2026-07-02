using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.UIElements;

[InitializeOnLoad]

public class FPSHelper
{

    private static Rect fpsRect = new Rect(5, 5, 100, 30);
    private static bool showInGameView = true;
    private static bool showInSceneView = true;


    private static readonly float updateInterval = 0.75f;
    private static float lastInterval;
    private static int frames;
    private static float fps;


    private static Dictionary<float, Color> fpsColors = new Dictionary<float, Color>
    {
        { 5, Color.red },
        { 20, Color.yellow },
        { 30, Color.green },
        { 60, Color.cyan }
    };

    private static GUIStyle style;

    static FPSHelper()
    {

        lastInterval = Time.realtimeSinceStartup;
        frames = 0;


        EditorApplication.update += Update;


        SceneView.duringSceneGui += OnSceneGUI;


        System.Reflection.Assembly assembly = typeof(EditorWindow).Assembly;
        System.Type type = assembly.GetType("UnityEditor.GameView");
        EditorApplication.delayCall += () => {
            EditorApplication.delayCall += () => {
                EditorWindow.GetWindow(type).rootVisualElement.RegisterCallback<GeometryChangedEvent>(OnGameViewResized);
            };
        };

    }

    private static void OnGameViewResized(GeometryChangedEvent evt)
    {

        fpsRect = new Rect(5, 5, fpsRect.width, fpsRect.height);
    }

    private static void Update()
    {
        frames++;
        float timeNow = Time.realtimeSinceStartup;
        float timeDelta = timeNow - lastInterval;

        if (timeDelta >= updateInterval)
        {
            fps = frames / timeDelta;
            frames = 0;
            lastInterval = timeNow;
        }
    }

    private static void OnSceneGUI(SceneView sceneView)
    {
        if (!showInSceneView || fps <= 0) return;

        Handles.BeginGUI();
        {
            DrawFPSDisplay(sceneView.position);
        }
        Handles.EndGUI();
    }

    private static void DrawFPSDisplay(Rect viewRect)
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                alignment = TextAnchor.UpperLeft,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white },
                padding = new RectOffset(10, 10, 5, 5),
                richText = true
            };
        }


        Color color = Color.white;
        foreach (var kvp in fpsColors)
        {
            if (fps < kvp.Key)
            {
                color = kvp.Value;
                break;
            }
        }


        string text = $"<color=#{ColorUtility.ToHtmlStringRGBA(color)}>FPS: {fps:0.0}</color>";


        Rect bgRect = fpsRect;
        GUI.backgroundColor = new Color(0.15f, 0.15f, 0.15f, 0.65f);
        GUI.Box(bgRect, GUIContent.none, EditorStyles.helpBox);
        //GUI.backgroundColor = Color.white;


        GUI.Label(bgRect, text, style);
    }

#if UNITY_EDITOR
    [MenuItem("Window/Performance/Show FPS", priority = 2100)]
    private static void ShowFPS()
    {
        showInGameView = !showInGameView;
        showInSceneView = !showInSceneView;

        if (showInGameView && showInSceneView)
            Debug.Log("FPS display enabled");
        else
            Debug.Log("FPS display disabled");
    }

    [MenuItem("Window/Performance/Show FPS", true)]
    private static bool ShowFPSValidate()
    {
        Menu.SetChecked("Window/Performance/Show FPS", showInGameView || showInSceneView);
        return true;
    }
#endif
}
