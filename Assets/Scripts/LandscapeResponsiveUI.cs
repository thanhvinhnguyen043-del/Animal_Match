using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

// Keeps the designed 16:9 composition visible on narrower landscape screens.
[DisallowMultipleComponent]
public sealed class LandscapeResponsiveUI : MonoBehaviour
{
    private const float DesignAspect = 16f / 9f;
    private CanvasScaler scaler;
    private RectTransform[] pages;
    private Vector3[] originalScales;
    private int lastWidth, lastHeight;
    private Image backdrop;
    private UIManager owner;
    private readonly Dictionary<RectTransform, Vector2> menuPositions = new Dictionary<RectTransform, Vector2>();
    private readonly Dictionary<RectTransform, CanvasGroup> parked = new Dictionary<RectTransform, CanvasGroup>();

    public void Configure(UIManager ui)
    {
        scaler = GetComponent<CanvasScaler>();
        if (!scaler || !ui) return;
        owner = ui;
        pages = new[] { ui.mainMenuPanel, ui.gameplayPanel, ui.levelSelectPanel, ui.settingsPanel };
        originalScales = new Vector3[pages.Length];
        for (int i = 0; i < pages.Length; i++)
            originalScales[i] = pages[i] ? pages[i].localScale : Vector3.one;
        Apply();
    }

    private void LateUpdate()
    {
        HideParkedScreens();
        if (pages == null) return;
        AdaptMenu();
        if (Screen.width == lastWidth && Screen.height == lastHeight) return;
        Apply();
    }

    private void Apply()
    {
        if (!scaler || pages == null || Screen.height <= 0) return;
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        // Expand exposes at least the complete reference rectangle on both axes.
        // Applying this at the canvas also covers dynamically created popup roots.
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        for (int i = 0; i < pages.Length; i++)
            if (pages[i]) pages[i].localScale = originalScales[i];
        ClipDesignViewport();
        var extraBackground = transform.Find("ResponsiveBackdrop");
        if (extraBackground) extraBackground.gameObject.SetActive(false);
        var canvasRect = (RectTransform)transform;
        float width = Mathf.Max(1920, canvasRect.rect.width);
        float height = Mathf.Max(1080, canvasRect.rect.height);
        var viewport = transform.Find("ResponsiveViewport") as RectTransform;
        if (viewport) viewport.sizeDelta = new Vector2(width, height);
        var shop = GetComponent<ShopUI>();
        if (shop && shop.backgroundTargets != null)
            foreach (var background in shop.backgroundTargets)
                if (background) background.enabled = true;
    }

    private void AdaptMenu()
    {
        if (!owner || !owner.mainMenuPanel) return;
        var canvasRect = (RectTransform)transform;
        float extraWidth = Mathf.Max(0, canvasRect.rect.width - 1920);
        float extraHeight = Mathf.Max(0, canvasRect.rect.height - 1080);
        foreach (Transform child in owner.mainMenuPanel)
        {
            var rect = child as RectTransform;
            if (!rect) continue;
            var image = rect.GetComponent<Image>();
            if (image && image.sprite && rect.rect.width >= 1800) continue;
            if (!menuPositions.TryGetValue(rect, out var initial))
            { initial = rect.anchoredPosition; menuPositions.Add(rect, initial); }
            // Retain the center composition; spread side controls toward the screen edges.
            float horizontal = Mathf.Clamp((initial.x - 960) / 700, -1, 1);
            float vertical = Mathf.Clamp((-initial.y - 540) / 420, -1, 1);
            rect.anchoredPosition = initial + new Vector2(horizontal * extraWidth * .5f, -vertical * extraHeight * .42f);
        }
        var progress = GetComponent<ProgressUI>();
        var achievement = owner.mainMenuPanel.Find("AchievementMenuButton");
        var caption = achievement ? achievement.Find("ApprovedFeatureCaption") as RectTransform : null;
        if (progress && progress.menuStars && caption)
        {
            var label = progress.menuStars.rectTransform;
            // Keep the counter attached to the caption even when responsive spacing changes.
            var bottom = caption.TransformPoint(new Vector3(caption.rect.center.x, caption.rect.yMin - 5, 0));
            label.position = bottom - label.TransformVector(new Vector3(label.rect.center.x, label.rect.yMax, 0));
        }
    }

    private void FitBackground()
    {
        if (!backdrop || !backdrop.sprite) return;
        var canvasRect = (RectTransform)transform;
        var source = backdrop.sprite.rect.size;
        // Cover with the original aspect ratio. Wider screens reveal the spare
        // room at the sides; narrower screens crop evenly around the window.
        float cover = Mathf.Max(canvasRect.rect.width / source.x, canvasRect.rect.height / source.y);
        backdrop.rectTransform.sizeDelta = source * cover;
        backdrop.rectTransform.anchoredPosition = Vector2.zero;
    }

    private void HideParkedScreens()
    {
        var viewport = transform.Find("ResponsiveViewport");
        if (!viewport) return;
        foreach (Transform child in viewport)
        {
            var rect = child as RectTransform;
            if (!rect) continue;
            bool outside = Mathf.Abs(rect.anchoredPosition.x) >= 1900 || Mathf.Abs(rect.anchoredPosition.y) >= 1070;
            if (outside && !parked.ContainsKey(rect))
            {
                var group = rect.GetComponent<CanvasGroup>();
                if (!group) group = rect.gameObject.AddComponent<CanvasGroup>();
                parked.Add(rect, group);
            }
            if (parked.TryGetValue(rect, out var visibility)) visibility.alpha = outside ? 0 : 1;
        }
    }

    private void ClipDesignViewport()
    {
        // Navigation parks hidden screens directly outside the 1920x1080 page.
        // Keep those screens outside the visible viewport at wider/taller ratios.
        var viewport = transform.Find("ResponsiveViewport") as RectTransform;
        if (!viewport)
        {
            viewport = new GameObject("ResponsiveViewport", typeof(RectTransform), typeof(RectMask2D)).GetComponent<RectTransform>();
            viewport.SetParent(transform, false);
            viewport.anchorMin = viewport.anchorMax = viewport.pivot = new Vector2(.5f, .5f);
            viewport.sizeDelta = new Vector2(1920, 1080);
        }
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i) as RectTransform;
            if (!child || child == viewport || child.name == "ResponsiveBackdrop") continue;
            child.SetParent(viewport, false);
            child.SetAsFirstSibling();
        }
    }
}
