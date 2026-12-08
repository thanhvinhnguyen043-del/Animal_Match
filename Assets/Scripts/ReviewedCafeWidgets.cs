using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Coordinates match the approved 1600x900 review files; only this root scales to 1920x1080.
public static class ReviewedCafeWidgets
{
    public static bool Owns(Transform node)
    {for(var p=node;p;p=p.parent)if(p.name=="ReviewedPage"||p.Find("ReviewedActivitiesSurface"))return true;return false;}
    public static Sprite Sprite(string key) {if(key=="Check"&&CafeUIDetailArt.Check)return CafeUIDetailArt.Check;var a=Resources.Load<ApprovedCafeArt>("ReviewedUI/Art");return a?a.Find(key):null;}
    public static Color Color(string hex){ColorUtility.TryParseHtmlString(hex,out var c);return c;}
    public static RectTransform Rect(Transform p,string n,float x,float y,float w,float h)
    {var r=p.Find(n) as RectTransform;if(!r){r=new GameObject(n,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(p,false);}GameplayHudStyle.Place(r,x,y,w,h);return r;}
    public static RectTransform Page(Transform p,string n="ReviewedPage")
    {var r=Rect(p,n,0,0,1600,900);r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=Vector2.zero;r.localScale=Vector3.one*1.2f;return r;}
    public static Image Art(Transform p,string n,string key,float x,float y,float w,float h)
    {var r=Rect(p,n,x,y,w,h);var i=r.GetComponent<Image>();if(!i)i=r.gameObject.AddComponent<Image>();i.enabled=true;i.sprite=Sprite(key);i.color=UnityEngine.Color.white;i.type=Image.Type.Simple;i.preserveAspect=true;i.raycastTarget=false;return i;}
    public static Image Fill(Transform p,string n,float x,float y,float w,float h,string color,float radius=0)
    {var r=Rect(p,n,x,y,w,h);var i=r.GetComponent<Image>();if(!i)i=radius>0?r.gameObject.AddComponent<RoundedImage>():r.gameObject.AddComponent<Image>();i.enabled=true;i.sprite=null;i.color=Color(color);i.raycastTarget=false;if(i is RoundedImage round)round.cornerRadius=radius;return i;}
    public static Image Frame(Transform p,string n,float x,float y,float w,float h,string key="Tray",float corner=92)
    {var i=Art(p,n,key,x,y,w,h);i.type=Image.Type.Sliced;i.preserveAspect=false;i.pixelsPerUnitMultiplier=300/corner;return i;}
    public static TextMeshProUGUI Label(Transform p,string n,string value,float x,float y,float w,float h,float size=24,bool center=false,bool cream=false,string color=null)
    {var r=Rect(p,n,x,y,w,h);var t=r.GetComponent<TextMeshProUGUI>();if(!t)t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=GameTypography.Current.font;t.fontSharedMaterial=Resources.Load<Material>("ApprovedUI/"+(cream?"CreamLettering":"CoffeeLettering"));t.text=value;t.color=Color(color??(cream?"#fff8df":"#65391f"));t.fontSize=t.fontSizeMin=t.fontSizeMax=size;t.enableAutoSizing=false;t.enableWordWrapping=true;t.overflowMode=TextOverflowModes.Ellipsis;t.alignment=center?TextAlignmentOptions.Center:TextAlignmentOptions.MidlineLeft;t.margin=Vector4.zero;t.raycastTarget=false;return t;}
    public static TextMeshProUGUI Baseline(Transform p,string n,string value,float x,float baseline,float w,float size=24,bool center=false,bool cream=false,string color=null)
    {return Label(p,n,value,x,baseline-size*1.08f,w,size*1.38f,size,center,cream,color);}
    public static Button Button(Transform p,string n,string value,float x,float y,float w,UnityEngine.Events.UnityAction action,bool green=true,float size=25)
    {bool primary=n=="Continue";float height=primary?w/3:w/4;var i=Art(p,n,primary?"Primary":green?"Green":"Blue",x,y,w,height);i.raycastTarget=true;var b=i.GetComponent<Button>();if(!b)b=i.gameObject.AddComponent<Button>();b.targetGraphic=i;b.onClick.RemoveAllListeners();if(action!=null)b.onClick.AddListener(action);var progress=p.GetComponentInParent<ProgressUI>();if(progress&&progress.grid)UIButtonClickSound.Ensure(b,progress.grid.sfxClick);Label(i.transform,"Label",value,8,0,w-16,height,size,true,true);return b;}
    public static void Header(Transform p,string caption,float width=540,float font=33)
    {Art(p,"Header","Header",800-width/2,43,width,width/3);Baseline(p,"Heading",caption,800-width*.43f,140,width*.86f,font*1.12f,true,true);}
    public static void HideChildren(Transform t){foreach(Transform c in t)c.gameObject.SetActive(false);}
    public static void PreviewRoot(RectTransform r){r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=Vector2.zero;r.sizeDelta=new Vector2(1920,1080);}
}
