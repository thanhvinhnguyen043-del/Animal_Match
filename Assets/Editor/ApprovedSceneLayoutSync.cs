using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Explicit legacy conversion only. Opening/recompiling must not overwrite authored UI.
public static class ApprovedSceneLayoutSync
{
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
