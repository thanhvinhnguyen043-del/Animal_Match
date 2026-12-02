using FMODUnity;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
[DisallowMultipleComponent]
public class UIButtonClickSound : MonoBehaviour, IPointerDownHandler, ISelectHandler
{
    public EventReference clickSound;

    private Button button;
    private Button.ButtonClickedEvent boundClick;
    private UnityAction callback;

    private void Awake() { Bind(); }
    private void OnEnable() { Bind(); }

    // Own only our listener. UI factories are free to replace or clear onClick.
    public void Bind()
    {
        if (!button) button = GetComponent<Button>();
        if (callback == null) callback = PlayClick;
        if (boundClick != null) boundClick.RemoveListener(callback);
        boundClick = button.onClick;
        boundClick.RemoveListener(callback);
        boundClick.AddListener(callback);
    }

    public static UIButtonClickSound Ensure(Button target, EventReference fallback)
    {
        if (!target || target.GetComponentInParent<AnimalTile>()) return null;
        var sound = target.GetComponent<UIButtonClickSound>();
        if (!sound) sound = target.gameObject.AddComponent<UIButtonClickSound>();
        if (sound.clickSound.IsNull) sound.clickSound = fallback;
        sound.Bind();
        return sound;
    }

    // Rebind before activation, but never play for a cancelled press or a scroll.
    public void OnPointerDown(PointerEventData data) { if (data.button == PointerEventData.InputButton.Left) Bind(); }
    public void OnSelect(BaseEventData data) { Bind(); }

    private void PlayClick()
    {
        CafeSound.PlayEvent(clickSound);
    }

    private void OnDestroy()
    {
        if (boundClick != null && callback != null) boundClick.RemoveListener(callback);
    }
}
