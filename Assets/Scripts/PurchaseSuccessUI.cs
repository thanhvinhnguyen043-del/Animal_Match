using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DefaultExecutionOrder(225)]
[DisallowMultipleComponent]
public sealed class PurchaseSuccessUI : MonoBehaviour
{
    public GameObject panel;
    public Image hero;
    public TextMeshProUGUI itemName,subtitle;
    public Button continueButton;
    private readonly Queue<PurchaseReceipt> pending=new Queue<PurchaseReceipt>();
    private readonly List<Image> sparkles=new List<Image>(10);
    private Coroutine animationRoutine;
    private GameObject previousSelection;
    public bool IsOpen=>panel&&panel.activeSelf;

    private RectTransform Rect(Transform parent,string name,float x,float y,float w,float h)
    {
        var rect=parent.Find(name) as RectTransform;
        if(!rect){rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();rect.SetParent(parent,false);}
        GameplayHudStyle.Place(rect,x,y,w,h);return rect;
    }
    private Image Art(Transform parent,string name,Sprite sprite,float x,float y,float w,float h)
    {
        var rect=Rect(parent,name,x,y,w,h);var image=rect.GetComponent<Image>();if(!image)image=rect.gameObject.AddComponent<Image>();
        image.sprite=sprite;image.type=Image.Type.Simple;image.preserveAspect=true;image.color=Color.white;image.raycastTarget=false;return image;
    }
    private TextMeshProUGUI Label(Transform parent,string name,string value,float x,float y,float w,float h,float size,bool white=false)
    {
        var rect=Rect(parent,name,x,y,w,h);var t=rect.GetComponent<TextMeshProUGUI>();if(!t)t=rect.gameObject.AddComponent<TextMeshProUGUI>();
        t.font=GameTypography.Current.font;t.fontSharedMaterial=Resources.Load<Material>(white?"ApprovedUI/LegacyCreamLettering":"ApprovedUI/LegacyCoffeeLettering");
        t.text=value;t.fontSize=t.fontSizeMax=size;t.fontSizeMin=size*.7f;t.enableAutoSizing=true;t.enableWordWrapping=false;
        t.overflowMode=TextOverflowModes.Ellipsis;t.alignment=TextAlignmentOptions.Center;t.margin=Vector4.zero;
        t.color=white?new Color(1,.976f,.9f):UnifiedCafeLayouts.Cocoa;t.raycastTarget=false;t.UpdateMeshPadding();return t;
    }
    public void PrepareSceneView()
    {
        var root=Rect(transform,"PurchaseSuccess",0,0,1920,1080);panel=root.gameObject;
        var canvas=panel.GetComponent<Canvas>();if(!canvas)canvas=panel.AddComponent<Canvas>();canvas.overrideSorting=true;canvas.sortingOrder=800;
        if(!panel.GetComponent<GraphicRaycaster>())panel.AddComponent<GraphicRaycaster>();
        var shade=panel.GetComponent<Image>();if(!shade)shade=panel.AddComponent<Image>();shade.color=new Color(.045f,.018f,.008f,.94f);shade.raycastTarget=true;
        var halo=Rect(root,"RewardHalo",500,140,920,720);var rays=halo.GetComponent<RewardHaloGraphic>();if(!rays)rays=halo.gameObject.AddComponent<RewardHaloGraphic>();rays.raycastTarget=false;
        RewardFrameArt.Create(root,"TitleFrame","Common",700,125,520,100).pixelsPerUnitMultiplier=8.4f;
        Label(root,"Title","PURCHASE SUCCESSFUL!",720,143,480,67,37);
        Label(root,"Celebration","A lovely little upgrade!",560,235,800,75,45,true);
        var sample=EconomyStore.FindDecoration("moonlight_moonflowerplant");
        hero=Art(root,"PurchasedItem",sample==null?null:sample.sprite,785,322,350,350);
        hero.rectTransform.pivot=new Vector2(.5f,.5f);hero.rectTransform.anchoredPosition=new Vector2(960,-497);
        RewardFrameArt.Create(root,"NameFrame","Common",700,686,520,100).pixelsPerUnitMultiplier=8.4f;
        itemName=Label(root,"ItemName",sample==null?"YOUR NEW ITEM":sample.displayName.ToUpperInvariant(),715,705,490,60,31);
        subtitle=Label(root,"Subtitle","Added to your inventory.",600,765,720,45,24,true);
        var buttonImage=Art(root,"Continue",Resources.Load<Sprite>("ActivityIcons/Primary"),751,817,418,139);buttonImage.raycastTarget=true;
        continueButton=buttonImage.GetComponent<Button>();if(!continueButton)continueButton=buttonImage.gameObject.AddComponent<Button>();continueButton.targetGraphic=buttonImage;
        Label(buttonImage.transform,"Label","CONTINUE",0,0,418,139,43,true);
        continueButton.onClick.RemoveListener(Close);continueButton.onClick.AddListener(Close);
        var progress=GetComponent<ProgressUI>();if(progress&&progress.grid)UIButtonClickSound.Ensure(continueButton,progress.grid.sfxClick);
        Vector2[] positions={new Vector2(1295,480),new Vector2(1227,624),new Vector2(1280,710),new Vector2(600,710),new Vector2(652,624),new Vector2(585,480),new Vector2(652,336),new Vector2(740,305),new Vector2(1140,305),new Vector2(1227,336)};
        sparkles.Clear();var star=Resources.Load<Sprite>("StarBar/StarGold");
        for(int i=0;i<positions.Length;i++){
            float size=24+i%3*10;var image=Art(root,"Sparkle"+i,star,positions[i].x,positions[i].y,size,size);
            image.rectTransform.pivot=new Vector2(.5f,.5f);image.rectTransform.anchoredPosition=new Vector2(positions[i].x,-positions[i].y);sparkles.Add(image);
        }
        panel.SetActive(false);
    }
    private void Awake(){PrepareSceneView();EconomyStore.PurchaseCompleted+=Show;}
    public void Show(PurchaseReceipt receipt)
    {
        if(!panel||!hero)PrepareSceneView();
        if(IsOpen){pending.Enqueue(receipt);return;}
        previousSelection=EventSystem.current?EventSystem.current.currentSelectedGameObject:null;
        hero.sprite=receipt.sprite;hero.enabled=receipt.sprite;
        hero.rectTransform.sizeDelta=receipt.background?new Vector2(580,326):new Vector2(350,350);
        hero.rectTransform.anchoredPosition=new Vector2(960,-497);hero.rectTransform.localScale=Vector3.one;
        itemName.text=receipt.name.ToUpperInvariant();subtitle.text=receipt.background?"Background + matching pedestal added.":"Added to your inventory.";
        panel.transform.SetAsLastSibling();panel.SetActive(true);
        if(Application.isPlaying){continueButton.Select();animationRoutine=StartCoroutine(Animate());}
    }
    private IEnumerator Animate()
    {
        float elapsed=0;
        while(IsOpen){
            elapsed+=Time.unscaledDeltaTime;float t=Mathf.Clamp01(elapsed/.4f);
            float pop=t-1;float size=1+2.70158f*pop*pop*pop+1.70158f*pop*pop;
            hero.rectTransform.localScale=Vector3.one*Mathf.LerpUnclamped(.78f,1,size);
            for(int i=0;i<sparkles.Count;i++){
                float wave=.5f+.5f*Mathf.Sin(elapsed*3+i*.8f);var image=sparkles[i];image.color=new Color(1,1,1,.4f+.6f*wave);
                image.rectTransform.localScale=Vector3.one*(.8f+.25f*wave);
            }
            yield return null;
        }
        animationRoutine=null;
    }
    public void Close()
    {
        if(animationRoutine!=null){StopCoroutine(animationRoutine);animationRoutine=null;}
        if(panel)panel.SetActive(false);
        if(pending.Count>0){Show(pending.Dequeue());return;}
        if(EventSystem.current&&previousSelection&&previousSelection.activeInHierarchy){var selectable=previousSelection.GetComponent<Selectable>();if(selectable&&selectable.IsInteractable())selectable.Select();}
        previousSelection=null;
    }
    private void OnDestroy(){EconomyStore.PurchaseCompleted-=Show;}
}
