using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

public static class RelicRunnerScene
{
    public const string ScenePath = "Assets/Scenes/RelicRunnerSample.unity";

    [MenuItem("Course/Open Relic Runner Sample")]
    public static void OpenSample()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (SceneManager.GetActiveScene().path != ScenePath)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (File.Exists(ScenePath))
                EditorSceneManager.OpenScene(ScenePath);
            else
                CreateSample(ScenePath, NewSceneMode.Single);
        }

        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        int index = scenes.FindIndex(item => item.path == ScenePath);
        if (index >= 0 && scenes[index].enabled) return;
        var entry = new EditorBuildSettingsScene(ScenePath, true);
        if (index < 0) scenes.Add(entry);
        else scenes[index] = entry;
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    public static Scene CreateSample(string path, NewSceneMode mode)
    {
        if (File.Exists(path))
            throw new IOException("A scene already exists at " + path);

        var sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        if (sprite == null)
            throw new InvalidOperationException("Unity could not load the built-in UI sprite.");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, mode);
        SceneManager.SetActiveScene(scene);
        var camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 0, -10);
        camera.orthographic = true;
        camera.orthographicSize = 6;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.08f, 0.10f, 0.14f);

        var manager = new GameObject("GameManager");
        AddControls(manager.AddComponent<GameManager>(), sprite);

        var player = Marker("Player", -2, Color.cyan, new Vector2(0.65f, 0.9f), sprite);
        player.tag = "Player";
        var body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 0;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        player.AddComponent<PlayerController>();

        for (int index = 0; index < 5; index++)
        {
            var coin = Marker("Coin " + (index + 1), -1 + index, Color.yellow, new Vector2(0.35f, 0.35f), sprite);
            coin.GetComponent<BoxCollider2D>().isTrigger = true;
            coin.AddComponent<Collectible>();
        }
        var hazard = Marker("Hazard", -4, Color.red, new Vector2(0.65f, 0.65f), sprite);
        hazard.transform.rotation = Quaternion.Euler(0, 0, 45);
        hazard.GetComponent<BoxCollider2D>().isTrigger = true;
        hazard.AddComponent<Hazard>();

        if (!EditorSceneManager.SaveScene(scene, path))
            throw new IOException("Could not save the sample scene at " + path);
        return scene;
    }

    private static void AddControls(GameManager manager, Sprite sprite)
    {
        var canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var events = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        events.AddComponent<InputSystemUIInputModule>();
#else
        events.AddComponent<StandaloneInputModule>();
#endif
        var resources = new DefaultControls.Resources { standard = sprite };
        var status = DefaultControls.CreateText(resources).GetComponent<Text>();
        status.gameObject.name = "Score and State";
        status.color = Color.white;
        status.text = "Ready     Score: 0";
        PlaceControl(status.rectTransform, canvas.transform, 12, 12, 240);

        var start = DefaultControls.CreateButton(resources).GetComponent<Button>();
        start.name = "Start";
        start.GetComponentInChildren<Text>().text = "Start";
        PlaceControl((RectTransform)start.transform, canvas.transform, 12, 48, 96);
        UnityEventTools.AddPersistentListener(start.onClick, manager.StartGame);

        var restart = DefaultControls.CreateButton(resources).GetComponent<Button>();
        restart.name = "Restart";
        restart.GetComponentInChildren<Text>().text = "Restart";
        PlaceControl((RectTransform)restart.transform, canvas.transform, 120, 48, 96);
        var controls = manager.gameObject.AddComponent<SampleControls>();
        controls.Connect(status, start);
        UnityEventTools.AddPersistentListener(restart.onClick, controls.Restart);
    }

    private static void PlaceControl(RectTransform control, Transform parent, int x, int y, int width)
    {
        control.SetParent(parent, false);
        control.anchorMin = control.anchorMax = control.pivot = new Vector2(0, 1);
        control.anchoredPosition = new Vector2(x, -y);
        control.sizeDelta = new Vector2(width, 32);
    }

    private static GameObject Marker(string name, float x, Color color, Vector2 size, Sprite sprite)
    {
        var marker = new GameObject(name);
        marker.transform.position = new Vector3(x, 0, 0);
        var display = marker.AddComponent<SpriteRenderer>();
        display.sprite = sprite;
        display.color = color;
        display.drawMode = SpriteDrawMode.Sliced;
        display.size = size;
        marker.AddComponent<BoxCollider2D>().size = size;
        return marker;
    }
}
