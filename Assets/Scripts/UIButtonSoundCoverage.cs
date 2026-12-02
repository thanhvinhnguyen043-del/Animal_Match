using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Run before EventSystem: even a button created this frame is wired before click/submit.
[DefaultExecutionOrder(-10000)]
[DisallowMultipleComponent]
[RequireComponent(typeof(ProgressUI))]
public sealed class UIButtonSoundCoverage : MonoBehaviour
{
    ProgressUI progress;
    readonly List<RaycastResult> hits = new List<RaycastResult>();
    PointerEventData pointer;
    EventSystem pointerSystem;

    void Start()
    {
        progress = GetComponent<ProgressUI>();
        foreach (var button in GetComponentsInChildren<Button>(true)) Prepare(button);
    }

    public void Prepare(Button button)
    {
        if (!progress) progress = GetComponent<ProgressUI>();
        if (button && button.transform.IsChildOf(transform) && progress.grid)
            UIButtonClickSound.Ensure(button, progress.grid.sfxClick);
    }

    void Update()
    {
        var events = EventSystem.current;
        if (!events) return;
        // Factories may clear listeners after selection. Repair before submit,
        // without rebuilding UnityEvent listener lists on every idle frame.
        var input = events.currentInputModule as StandaloneInputModule;
        if (events.currentSelectedGameObject && input && Input.GetButtonDown(input.submitButton))
            Prepare(events.currentSelectedGameObject.GetComponent<Button>());
        // Only raycast on a press; no hierarchy scans on idle frames.
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                var touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Began) PrepareAt(events, touch.position);
            }
        }
        else if (Input.GetMouseButtonDown(0)) PrepareAt(events, Input.mousePosition);
    }

    public void PrepareAt(EventSystem events, Vector2 position)
    {
        if (pointer == null || pointerSystem != events)
        { pointer = new PointerEventData(events); pointerSystem = events; }
        pointer.Reset();
        pointer.position = position;
        hits.Clear();
        events.RaycastAll(pointer, hits);
        // Respect the top raycast hit; never wire through a modal blocker.
        if (hits.Count > 0) Prepare(hits[0].gameObject.GetComponentInParent<Button>());
    }
}
