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
    Vector2 lastMousePosition;
    GameObject hoveredTarget;
    float nextHoverTime;

    void Start()
    {
        progress = GetComponent<ProgressUI>();
        foreach (var button in GetComponentsInChildren<Button>(true)) Prepare(button);
        lastMousePosition=Input.mousePosition;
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
        // Raycast on presses or mouse movement; no scans while the pointer rests.
        if (Input.touchCount > 0)
        {
            hoveredTarget=null;
            lastMousePosition=Input.mousePosition;
            for (int i = 0; i < Input.touchCount; i++)
            {
                var touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Began) PrepareAt(events, touch.position);
            }
        }
        else
        {
            var position=(Vector2)Input.mousePosition;
            if(Input.mousePresent && position!=lastMousePosition){
                lastMousePosition=position;
                if(!Input.GetMouseButton(0))HoverAt(events,position);
            }
            if(Input.GetMouseButtonDown(0))PrepareAt(events,position);
        }
    }

    public void PrepareAt(EventSystem events, Vector2 position)
    {
        RaycastAt(events,position);
        // Respect the top raycast hit; never wire through a modal blocker.
        if (hits.Count > 0) Prepare(hits[0].gameObject.GetComponentInParent<Button>());
    }

    private void RaycastAt(EventSystem events,Vector2 position)
    {
        if (pointer == null || pointerSystem != events)
        { pointer = new PointerEventData(events); pointerSystem = events; }
        pointer.Reset();
        pointer.position = position;
        hits.Clear();
        events.RaycastAll(pointer, hits);
    }

    // Resolve hover centrally: covers dynamically created UI without scanning
    // every button each frame, and respects modal raycast blockers.
    public bool HoverAt(EventSystem events,Vector2 position)
    {
        RaycastAt(events,position);
        GameObject target=null;
        if(hits.Count>0){
            var hit=hits[0];var selectable=hit.gameObject.GetComponentInParent<Selectable>();
            if(selectable && selectable.IsActive() && selectable.IsInteractable())target=selectable.gameObject;
            else if(!selectable){
                var board=hit.gameObject.GetComponentInParent<TileColliderInput>();
                var tile=board?board.PickForHover(position,hit.module?hit.module.eventCamera:null):null;
                if(tile)target=tile.gameObject;
            }
        }
        if(target==hoveredTarget)return false;
        hoveredTarget=target;
        if(!target || Time.unscaledTime<nextHoverTime)return false;
        bool played=CafeSound.Play(CafeSoundCue.Point);
        if(played)nextHoverTime=Time.unscaledTime+.035f;
        return played;
    }
    void OnDisable(){hoveredTarget=null;}
}
