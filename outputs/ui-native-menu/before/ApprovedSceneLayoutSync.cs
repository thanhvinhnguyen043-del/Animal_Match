using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Bake the shared UI layout into the scene, not just the Play Mode copy.
[InitializeOnLoad]
public static class ApprovedSceneLayoutSync
{
    static ApprovedSceneLayoutSync()
    {
        EditorApplication.delayCall += Sync;
        EditorSceneManager.sceneOpened += OnSceneOpened;
    }

    private static void OnSceneOpened(Scene scene, OpenSceneMode mode)
    {
        EditorApplication.delayCall += Sync;
    }

    [MenuItem("Tools/Animal Match/Sync Scene UI With Play Layout")]
    public static void Sync()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
        foreach (var progress in Object.FindObjectsOfType<ProgressUI>(true))
        {
            var scene = progress.gameObject.scene;
            if (!scene.IsValid() || !scene.isLoaded || string.IsNullOrEmpty(scene.path) || !progress.ui) continue;
            ApprovedCafeUI.ApplyScene(progress);
            Canvas.ForceUpdateCanvases();
            ApprovedCafeUI.AlignMenuMedals(progress);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        SceneView.RepaintAll();
    }
}
