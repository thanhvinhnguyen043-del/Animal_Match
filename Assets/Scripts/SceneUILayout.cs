using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class SceneUILayout : MonoBehaviour
{
    public Image starFill;
    public int decoratedFramesVersion;

    [Header("Scene-authored UI")]
    [Tooltip("Edit this menu in the scene. Legacy layout/style factories leave its presentation alone.")]
    public RectTransform authoredMainMenu;

    public static bool OwnsMainMenu(Transform target)
    {
        if (!target) return false;
        var layout = target.GetComponentInParent<SceneUILayout>(true);
        return layout && layout.authoredMainMenu &&
            (target == layout.authoredMainMenu || target.IsChildOf(layout.authoredMainMenu));
    }
}
