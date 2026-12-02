using UnityEngine;
using UnityEngine.UI;

public static class LoadingVolumeStyle
{
    public static void Apply(AudioSettingsUI audio)
    {
        var loading=Object.FindObjectOfType<LoadingUI>(true);if(!loading) return;
        var track=loading.startup.panel.transform.Find("Content/ProgressTrack").GetComponent<Image>();
        foreach(var slider in new[]{audio.masterSlider,audio.musicSlider,audio.sfxSlider})
        {
            if(!slider)continue;
            var handle=slider.handleRect?slider.handleRect.GetComponent<Image>():null;
            if(handle){
                handle.enabled=false;GameplayHudStyle.Place((RectTransform)slider.handleRect.parent,9,0,372,52);var rect=slider.handleRect;rect.anchorMin=new Vector2(rect.anchorMin.x,0);rect.anchorMax=new Vector2(rect.anchorMax.x,1);rect.pivot=new Vector2(.5f,.5f);rect.sizeDelta=new Vector2(52,10);rect.anchoredPosition=Vector2.zero;
                var saved=rect.Find("CoffeeKnob");var knob=saved?saved.GetComponent<UnityEngine.UI.Image>():Image(rect,"CoffeeKnob",Resources.Load<Sprite>("ApprovedUI/VolumeKnob"),0,0,52,62);
                knob.enabled=true;knob.sprite=Resources.Load<Sprite>("ApprovedUI/VolumeKnob");knob.preserveAspect=true;knob.rectTransform.anchorMin=Vector2.zero;knob.rectTransform.anchorMax=Vector2.one;knob.rectTransform.offsetMin=knob.rectTransform.offsetMax=Vector2.zero;slider.targetGraphic=knob;
            }
            if(slider.transform.Find("LoadingVolumeTrack"))continue;
            foreach(var image in slider.GetComponentsInChildren<Image>(true))
                if(!image.transform.IsChildOf(slider.handleRect)) image.enabled=false;
            var backing=Image(slider.transform,"LoadingVolumeTrack",track.sprite,0,9,390,34);backing.raycastTarget=true;backing.transform.SetAsFirstSibling();
            var area=new GameObject("LoadingVolumeArea",typeof(RectTransform)).GetComponent<RectTransform>();area.SetParent(slider.transform,false);
            GameplayHudStyle.Place(area,9,16,372,18);
            var fill=Image(area,"Fill",loading.startup.fill.sprite,0,0,372,18);fill.type=UnityEngine.UI.Image.Type.Sliced;
            fill.rectTransform.anchorMin=Vector2.zero;fill.rectTransform.anchorMax=Vector2.one;fill.rectTransform.offsetMin=fill.rectTransform.offsetMax=Vector2.zero;
            slider.fillRect=fill.rectTransform;slider.handleRect.parent.SetAsLastSibling();slider.SetValueWithoutNotify(slider.value);
        }
    }
    private static Image Image(Transform parent,string name,Sprite sprite,float x,float y,float w,float h)
    {
        var image=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)).GetComponent<Image>();image.transform.SetParent(parent,false);
        GameplayHudStyle.Place(image.rectTransform,x,y,w,h);image.sprite=sprite;image.raycastTarget=false;return image;
    }
}
