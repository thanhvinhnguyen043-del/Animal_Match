using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class CafeUIDetailArt
{
    static Sprite check,notification,thumb;
    public static Sprite Check => check ? check : check=Resources.Load<Sprite>("CafeUIDetails/Check");
    static Sprite Notification => notification ? notification : notification=Resources.Load<Sprite>("CafeUIDetails/Notification");
    static Sprite Thumb => thumb ? thumb : thumb=Resources.Load<Sprite>("CafeUIDetails/ScrollThumb");

    public static void Notifications(Transform root)
    {
        foreach(var mark in root.GetComponentsInChildren<TextMeshProUGUI>(true)){
            if(SceneUILayout.OwnsMainMenu(mark.transform))continue;
            if(mark.name!="Mark" || mark.text!="!")continue;
            var parent=mark.transform.parent;
            if(!parent || !Notification)continue;
            var old=parent.GetComponent<Image>();
            if(old)old.enabled=false;
            mark.enabled=false;
            var node=parent.Find("CafeNotification");
            var image=node?node.GetComponent<Image>():new GameObject("CafeNotification",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent,false);
            var rect=image.rectTransform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
            image.sprite=Notification;image.preserveAspect=true;image.raycastTarget=false;
        }
    }

    public static void AchievementScroll(ScrollRect scroll,Transform parent)
    {
        if(!scroll||!Thumb)return;
        var node=parent.Find("CafeScrollbar");
        Scrollbar bar;
        if(node)bar=node.GetComponent<Scrollbar>();
        else{
            var root=new GameObject("CafeScrollbar",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image),typeof(Scrollbar));
            root.transform.SetParent(parent,false);
            var track=root.GetComponent<Image>();track.color=new Color(.72f,.53f,.31f,.25f);
            bar=root.GetComponent<Scrollbar>();bar.direction=Scrollbar.Direction.BottomToTop;
            var grip=new GameObject("Grip",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));grip.transform.SetParent(root.transform,false);
            var rect=(RectTransform)grip.transform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
            grip.GetComponent<Image>().color=Color.clear;
            bar.handleRect=rect;
            var navigation=bar.navigation;navigation.mode=Navigation.Mode.None;bar.navigation=navigation;
        }
        var visual=bar.handleRect.Find("CafeThumb");
        if(!visual){
            visual=new GameObject("CafeThumb",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)).transform;
            visual.SetParent(bar.handleRect,false);
        }
        var visualRect=(RectTransform)visual;
        visualRect.anchorMin=visualRect.anchorMax=visualRect.pivot=new Vector2(.5f,.5f);
        visualRect.anchoredPosition=Vector2.zero;visualRect.sizeDelta=new Vector2(30,66);
        var art=visual.GetComponent<Image>();art.sprite=Thumb;art.preserveAspect=true;
        bar.handleRect.GetComponent<Image>().color=Color.clear;
        bar.targetGraphic=art;
        UnifiedCafeLayouts.Place(bar.transform,1448,315,25,350);
        scroll.verticalScrollbar=bar;scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
    }
}
