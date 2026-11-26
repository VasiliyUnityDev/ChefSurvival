using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace SurvivalGame.EditorTools
{
    /// <summary>
    /// Orange button next to Play in the editor toolbar: starts the game from the first scene in Build Settings (loading),
    /// without closing the open scene. After leaving Play the editor returns to what was open.
    /// </summary>
    [InitializeOnLoad]
    public static class PlayFromFirstScene
    {
        private const string ButtonName = "PlayFromFirstSceneButton";
        private static readonly Color Orange = new Color(1f, 0.55f, 0.12f);

        static PlayFromFirstScene()
        {
            EditorApplication.update -= TryAttach;
            EditorApplication.update += TryAttach;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            // A regular Play runs the open scene again.
            if (state == PlayModeStateChange.EnteredEditMode) EditorSceneManager.playModeStartScene = null;
        }

        private static void TryAttach()
        {
            Type toolbarType = typeof(Editor).Assembly.GetType("UnityEditor.Toolbar");
            if (toolbarType == null) { EditorApplication.update -= TryAttach; return; }
            UnityEngine.Object[] toolbars = Resources.FindObjectsOfTypeAll(toolbarType);
            if (toolbars.Length == 0) return;

            FieldInfo rootField = toolbarType.GetField("m_Root", BindingFlags.NonPublic | BindingFlags.Instance);
            if (!(rootField?.GetValue(toolbars[0]) is VisualElement root)) return;
            VisualElement zone = root.Q("ToolbarZonePlayMode") ?? root.Q("ToolbarZoneLeftAlign");
            if (zone == null) return;

            EditorApplication.update -= TryAttach;
            zone.Q(ButtonName)?.RemoveFromHierarchy();   // after a recompile - replace the old button

            // Drawn like the native Play buttons: "Command" style and the Play icon, only orange.
            var button = new IMGUIContainer(DrawButton) { name = ButtonName };
            button.style.width = 34;
            button.style.height = 22;
            button.style.marginLeft = 6;
            zone.Add(button);
        }

        private static GUIContent content;

        private static void DrawButton()
        {
            if (content == null)
            {
                content = new GUIContent(EditorGUIUtility.IconContent("PlayButton").image, "Play the game from the first scene (loading screen)");
            }
            Color background = GUI.backgroundColor;
            Color tint = GUI.contentColor;
            GUI.backgroundColor = EditorApplication.isPlaying ? new Color(1f, 0.4f, 0.05f) : Orange;
            GUI.contentColor = Color.white;
            if (GUI.Button(new Rect(0f, 0f, 32f, 22f), content, "Command")) Play();
            GUI.backgroundColor = background;
            GUI.contentColor = tint;
        }

        private static void Play()
        {
            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
                return;
            }
            if (EditorBuildSettings.scenes.Length == 0)
            {
                Debug.LogWarning("No scenes in Build Settings");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var first = AssetDatabase.LoadAssetAtPath<SceneAsset>(EditorBuildSettings.scenes[0].path);
            EditorSceneManager.playModeStartScene = first;
            EditorApplication.isPlaying = true;
        }
    }
}
