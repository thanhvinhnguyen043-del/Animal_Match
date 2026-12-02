using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Native, editable counterparts of the approved 1600 x 900 SVG review layouts.
public static class UnifiedCafeLayouts
{
    public const float AchievementRowHeight=112;
    public static readonly Color Cocoa=new Color(.39f,.22f,.12f);
    public static bool Owns(Transform node)
    {for(var p=node;p;p=p.parent)if(p.Find("UnifiedShopTray")||p.Find("UnifiedAchievementTray")||p.Find("UnifiedRoomTray")||p.Find("UnifiedWardrobeTray")||p.Find("UnifiedStudioTray"))return true;return false;}
    public static void Place(Transform t,float x,float y,float w,float h)
    {if(t)GameplayHudStyle.Place((RectTransform)t,x*1.2f,y*1.2f,w*1.2f,h*1.2f);}
    public static RectTransform Node(Transform p,string n,float x,float y,float w,float h)
    {var t=p.Find(n) as RectTransform;if(!t){t=new GameObject(n,typeof(RectTransform)).GetComponent<RectTransform>();t.SetParent(p,false);}Place(t,x,y,w,h);return t;}
    public static void Hide(Transform p,params string[] names)
    {if(!p)return;foreach(var n in names){var t=p.Find(n);if(t)t.gameObject.SetActive(false);}}
    public static void Style(TextMeshProUGUI t,float size,bool center=false,bool light=false)
    {
        if(!t)return;var png=t.GetComponent<PngTextView>();if(png){png.enabled=false;if(png.wordImage)png.wordImage.gameObject.SetActive(false);if(png.dynamicText)png.dynamicText.gameObject.SetActive(false);}
        t.enabled=true;t.font=GameTypography.Current.font;t.fontSharedMaterial=t.font.material;t.fontStyle=FontStyles.Normal;
        var material=Resources.Load<Material>("ApprovedUI/Legacy"+(light?"CreamLettering":"CoffeeLettering"));if(material)t.fontSharedMaterial=material;
        t.color=light?new Color(1,.976f,.88f):Cocoa;t.fontSize=t.fontSizeMax=LegacyUIReadability.Size(size)*1.2f;t.fontSizeMin=size*1.05f;t.enableAutoSizing=true;
        t.alignment=center?TextAlignmentOptions.Center:TextAlignmentOptions.MidlineLeft;t.margin=Vector4.zero;t.raycastTarget=false;t.enableWordWrapping=true;
    }
    public static void Text(Transform t,float x,float y,float w,float h,float size,bool center=false)
    {if(!t)return;Place(t,x,y,w,h);Style(t.GetComponent<TextMeshProUGUI>(),size,center);}
    public static TextMeshProUGUI Label(Transform p,string n,string value,float x,float y,float w,float h,float size=20,bool center=false)
    {var t=Node(p,n,x,y,w,h);var l=t.GetComponent<TextMeshProUGUI>();if(!l)l=t.gameObject.AddComponent<TextMeshProUGUI>();l.gameObject.SetActive(true);l.text=value;Style(l,size,center);return l;}
    public static Image Art(Transform p,string n,Sprite sprite,float x,float y,float w,float h)
    {var t=Node(p,n,x,y,w,h);var i=t.GetComponent<Image>();if(!i)i=t.gameObject.AddComponent<Image>();t.gameObject.SetActive(true);i.enabled=true;i.sprite=sprite;i.type=Image.Type.Simple;i.preserveAspect=true;i.color=Color.white;i.raycastTarget=false;return i;}
    public static Sprite Sprite(string name){var art=Resources.Load<ApprovedCafeArt>("ApprovedUI/Art");return art?art.Find(name):Resources.Load<Sprite>("ApprovedUI/"+name);}
    public static Image Tray(Transform p,string n,float x,float y,float w,float h)
    {var i=RewardFrameArt.Create(p,n,"Common",x*1.2f,y*1.2f,w*1.2f,h*1.2f);i.pixelsPerUnitMultiplier=7;i.transform.SetAsFirstSibling();if(p.Find("Header")||p.Find("Panel__Header"))i.transform.SetSiblingIndex(2);return i;}
    public static void Plain(Transform t)
    {foreach(var i in t.GetComponents<Image>())i.enabled=false;foreach(var i in t.GetComponents<RoundedImage>())i.enabled=false;foreach(var o in t.GetComponents<Outline>())o.enabled=false;Hide(t,"CardFrame","WarmTrim","CreamInset","ThemedFrame","CafePanelPNG","UnifiedRowDivider","StudioItemDivider");}
    public static void Button(Transform t,float x,float y,float w,string caption=null,bool? green=null)
    {
        if(!t)return;Place(t,x,y,w,w/4);var i=t.GetComponent<Image>();if(!i)i=t.gameObject.AddComponent<Image>();
        bool selected=green??(i.sprite&&(i.sprite.name.Contains("Green")||i.sprite.name.Contains("Primary")));
        i.enabled=true;i.sprite=Resources.Load<Sprite>("TabButtons/"+(selected?"Green":"Blue"));i.type=Image.Type.Simple;i.preserveAspect=true;i.color=Color.white;
        var b=t.GetComponent<Button>();if(b)b.targetGraphic=i;
        var l=t.GetComponentInChildren<TextMeshProUGUI>(true);if(l){l.gameObject.SetActive(true);if(caption!=null)l.text=caption;Style(l,w>=340?28:w>=280?24:w>=180?21:18,true,true);var r=l.rectTransform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=new Vector2(10,3);r.offsetMax=new Vector2(-10,-3);}
    }
    public static void IconButton(Transform t,string art,float x,float y,float size)
    {if(!t)return;Place(t,x,y,size,size);var i=t.GetComponent<Image>();if(i){i.enabled=true;i.sprite=art=="Back"?Resources.Load<Sprite>("MenuIcons/Back"):Sprite("Icon__"+art);i.color=Color.white;i.type=Image.Type.Simple;i.preserveAspect=true;var b=t.GetComponent<Button>();if(b)b.targetGraphic=i;}foreach(var l in t.GetComponentsInChildren<TextMeshProUGUI>(true))l.gameObject.SetActive(false);}
    public static void Frame(Transform t,string art)
    {if(!t)return;t.gameObject.SetActive(true);Place(t,25,96,1550,775);var i=CafeFrameLayouts.Panel(t,art);i.gameObject.SetActive(true);i.enabled=true;i.type=Image.Type.Simple;i.preserveAspect=true;}
    public static void Header(Transform root,string art,string title,string caption,float width=560)
    {var t=root.Find(art);Place(t,800-width/2,-10,width,width/3);if(t){var i=t.GetComponent<Image>();i.sprite=Sprite("Panel__Header");i.type=Image.Type.Simple;i.preserveAspect=true;}var l=root.Find(title);Text(l,800-width*.4f,width/6-39,width*.8f,58,34,true);if(l){var text=l.GetComponent<TextMeshProUGUI>();text.text=caption;Style(text,34,true,true);}}
    public static void Line(Transform p,string n,float x,float y,float w,float h)
    {var i=Art(p,n,null,x,y,w,h);i.color=new Color(.80f,.65f,.43f,.7f);i.preserveAspect=false;}
    public static void Currency(Transform root,float x=1380,float y=32)
    {
        var bg=Art(root,"ApprovedCurrency",Sprite("Plate__Status"),x,y,208.333f,55);bg.raycastTarget=false;Capsule(bg);
        Art(root,"ApprovedCoin",Sprite("Icon__Coin"),x-14.167f,y-4.167f,63.333f,63.333f);
        Label(root,"ApprovedCoinValue",EconomyStore.Inventory.coins.ToString("N0"),x+64,y+8,112,41,31.667f,true);
    }
    public static void Shop(ShopUI s)
    {
        s.decorations.PrepareApprovedCards();var r=s.panel.transform;Frame(r.Find("ShopWorkspace"),"Shop");Header(r,"Panel__Header","Text__SHOP","SHOP",500);IconButton(r.Find("Icon__Back"),"Back",28,22,72);
        s.shopStock.gameObject.SetActive(false);Hide(r,"Icon__Coin","Panel__Currency","Plate__Status");foreach(var l in s.coinLabels)if(l&&l.transform.IsChildOf(r))l.gameObject.SetActive(false);
        Currency(r,1380,25);Counter(r,"Hint",s.hintCount,1060,EconomyStore.Inventory.hints);Counter(r,"Shuffle",s.shuffleCount,1220,EconomyStore.Inventory.shuffles);
        var tabs=new[]{s.boosterTab.transform,s.backgroundTab.transform,s.decorationTab.transform,r.Find("OpenStudio")};
        for(int i=0;i<4;i++)Button(tabs[i],177+i*317,255,295,null,i==0?s.boosterPage.activeSelf:i==1?System.Array.Exists(s.backgroundPages,p=>p.activeSelf):i==2?s.decorationPage.activeSelf:false);
        Tray(r,"UnifiedShopTray",139,335,1322,410);Line(r,"ShopProductDivider",800,362,2,354);r.Find("ShopProductDivider").gameObject.SetActive(s.boosterPage.activeSelf);
        if(s.productScroll){Place(s.productScroll.viewport,0,0,1600,900);Place(s.productScroll.content,0,0,1600,900);s.productScroll.vertical=false;}
        Place(s.boosterPage.transform,0,0,1600,900);foreach(Transform t in s.boosterPage.transform)if(t.name=="Panel__ItemCard")t.gameObject.SetActive(false);
        var bg=r.Find("Background");if(bg)bg.SetAsFirstSibling();var quiet=r.Find("Overlay__WarmQuiet");if(quiet)quiet.SetSiblingIndex(1);r.Find("ShopWorkspace").SetSiblingIndex(2);r.Find("UnifiedShopTray").SetSiblingIndex(3);
        var b=s.boosterPage.transform;Text(b.Find("Text__HINT"),300,358,350,44,31,true);Text(b.Find("Text__SHUFFLE"),950,358,350,44,31,true);
        Place(b.Find("Icon__Hint"),390,420,170,170);Place(b.Find("Icon__Shuffle"),1040,420,170,170);
        Text(b.Find("Text__Add_1_hint"),275,602,400,36,24,true);Text(b.Find("Text__Add_1_shuffle"),925,602,400,36,24,true);
        Button(s.hintBuyButton.transform,328,659,294,null,true);Button(s.shuffleBuyButton.transform,978,659,294,null,true);
        Button(s.previousPageButton.transform,470,790,194);Button(s.nextPageButton.transform,937,790,194);Text(s.backgroundPageText.transform,720,795,160,40,24,true);Text(s.statusText.transform,300,749,1000,30,18,true);
        foreach(var card in s.backgroundCards)
        {
            int i=System.Array.IndexOf(s.backgroundCards,card)%4;var box=card.button.transform.parent;Place(box,171+i*321,343,292,373);Plain(box);Tray(box,"UnifiedProductFrame",0,0,292,373);
            Text(box.Find("Name"),14,17,264,42,24,true);Place(card.preview.transform,23,65,245,138);card.preview.preserveAspect=true;
            Text(card.description.transform,18,218,256,66,18,true);Button(card.button.transform,27,297,238);
            if(card.lockIcon)Place(card.lockIcon.transform,240,175,30,30);if(card.actionIcon)card.actionIcon.gameObject.SetActive(false);
        }
        for(int i=0;i<s.decorations.shopCards.Length;i++)
        {
            var c=s.decorations.shopCards[i];var box=c.button.transform.parent;Place(box,171+i*321,343,292,373);Plain(box);Tray(box,"UnifiedProductFrame",0,0,292,373);
            Text(c.title.transform,14,18,264,48,24,true);Place(c.preview.transform,60,78,172,154);c.preview.preserveAspect=true;
            Text(c.detail.transform,18,242,256,43,18,true);Button(c.button.transform,27,297,238,"PREVIEW");
        }
    }
    static void Capsule(Image i){i.type=Image.Type.Sliced;i.preserveAspect=false;if(i.sprite)i.pixelsPerUnitMultiplier=i.sprite.rect.height/Mathf.Max(1,i.rectTransform.rect.height);}
    static void Counter(Transform r,string name,TextMeshProUGUI old,float x,int value)
    {if(old&&old.transform.IsChildOf(r))old.gameObject.SetActive(false);Capsule(Art(r,"Approved"+name+"Counter",Sprite("Plate__Status"),x,28,140,50));Art(r,"Approved"+name+"Icon",Sprite("Icon__"+name),x-10,17,70,70);Label(r,"Approved"+name+"Value",value.ToString(),x+62,33,76,36,25,true);}
    public static void Achievements(ProgressUI p)
    {
        if(!p.achievementScroll)return;var r=p.panel.transform.Find("Popup");Place(r,0,0,1600,900);Frame(r.Find("Frame"),"Achievements");Header(r,"Header","Title","ACHIEVEMENTS",740);IconButton(p.closeButton.transform,"Back",28,22,72);
        Tray(r,"UnifiedAchievementTray",139,302,1322,373);Text(p.summary.transform,300,215,1000,34,22,true);
        string[] captions={"ALL","MEDALS","COMBOS","PLAY","COLLECTION","READY"};for(int i=0;i<p.filters.Length;i++)Button(p.filters[i].transform,159+i*214,255,205,captions[i]);
        Place(p.achievementScroll.viewport,150,315,1284,350);p.achievementScroll.horizontal=false;p.achievementScroll.vertical=true;p.achievementScroll.movementType=ScrollRect.MovementType.Clamped;p.achievementScroll.scrollSensitivity=45;
        CafeUIDetailArt.AchievementScroll(p.achievementScroll,r);
        var content=p.achievementScroll.content;var pos=content.anchoredPosition;float height=Mathf.Max(350,content.rect.height/1.2f);Place(content,0,0,1284,height);content.anchoredPosition=new Vector2(0,pos.y);
        for(int i=0;i<p.cards.Length;i++)
        {
            var c=p.cards[i];Place(c.root.transform,0,i*112,1267,100);Plain(c.root.transform);Tray(c.root.transform,"ApprovedRowFrame",0,0,1267,100);
            Place(c.icon.transform,17,10,85,80);Text(c.title.transform,130,10,630,31,24);Text(c.description.transform,130,40,630,29,19);
            Text(c.progress.transform,620,64,140,28,19,true);Text(c.reward.transform,780,19,225,62,18,true);Place(c.fill.transform.parent,130,83,420,8);Button(c.button.transform,1025,25,210);
        }
        Tray(r,"ApprovedBonusFrame",160,690,1274,130);Art(r,"BonusChestArt",Resources.Load<Sprite>("ActivityIcons/Chest"),182,698,110,112);
        Place(p.milestoneButton.transform,320,699,1086,104);var img=p.milestoneButton.GetComponent<Image>();if(img)img.color=Color.clear;
        Text(p.milestoneLabel.transform,0,3,735,43,29);Text(p.milestoneProgress.transform,0,52,735,43,20);
        var a=Art(p.milestoneButton.transform,"UnifiedChestAction",Resources.Load<Sprite>("TabButtons/Blue"),825,21,231,58);a.raycastTarget=false;p.milestoneButton.targetGraphic=a;
        var l=Label(p.milestoneButton.transform,"UnifiedChestActionLabel","CLAIM CHEST",825,21,231,58,21,true);Style(l,21,true,true);
        Text(p.notice.transform,300,826,1000,30,18,true);p.previousButton.gameObject.SetActive(false);p.nextButton.gameObject.SetActive(false);p.pageLabel.gameObject.SetActive(false);
    }
    public static void Rooms(RoomRewardsUI p)
    {
        var r=p.panel.transform;Frame(r.Find("RoomRewardSurface"),"RoomRewards");Header(r,"Header","Title","PLAY, COLLECT, DECORATE",740);IconButton(r.Find("Close"),"Back",28,22,72);
        Hide(r,"UnifiedRoomTray","RoomFeatureDivider","RoomFeatureHeading","RoomFeaturePhoto","RoomFeatureTitle","RoomFeatureDetail","RoomFeatureProgress");
        Text(p.summary.transform,200,215,1200,34,22,true);for(int i=0;i<p.filters.Length;i++)Button(p.filters[i].transform,177+i*317,255,295,i==1?"MEDALS":null);
        for(int i=0;i<p.cards.Length;i++)
        {
            var c=p.cards[i];if(c.action.text=="LOCKED")c.action.text="COMPLETE GOAL";else if(c.action.text=="USE"||c.action.text=="EQUIPPED"||c.action.text=="COMPLETE")c.action.text="DECORATE";Place(c.root.transform,171+i*321,343,292,373);Plain(c.root.transform);Tray(c.root.transform,"ApprovedRoomCard",0,0,292,373);
            Place(c.preview.transform,23,63,245,138);c.preview.preserveAspect=true;Text(c.title.transform,14,15,264,42,24,true);Text(c.detail.transform,18,217,256,57,19,true);Text(c.progress.transform,20,274,252,25,18,true);Button(c.button.transform,27,310,238);
        }
        Text(p.notice.transform,175,744,1250,34,18,true);Button(p.previous.transform,470,790,194);Button(p.next.transform,937,790,194);Text(p.pageLabel.transform,720,795,160,40,24,true);
    }
    public static void RoomFeature(RoomRewardsUI p) {Rooms(p);}
    public static void Avatar(Transform r)
    {
        Frame(r.Find("Surface"),"Avatar");Header(r,"Header","Title","MY CHARACTER",560);IconButton(r.Find("CLOSE"),"Back",35,32,72);
        Hide(r,"PreviewArea","UnifiedWardrobeTray","WardrobeDivider","WardrobeIntro");
        Text(r.Find("CharacterName"),160,216,400,50,33,true);Text(r.Find("UnlockCondition"),155,709,410,52,21,true);
        Place(r.Find("CharacterPreview"),205,305,310,310);Place(r.Find("HeadwearPreview"),275,291,172,117);Place(r.Find("CharacterLock"),316,441,88,88);
        var bg=EconomyStore.FindBackground(EconomyStore.Inventory.selectedBackground);var ped=Art(r,"WardrobePedestal",bg!=null&&bg.companionPedestal?bg.companionPedestal:Resources.Load<Sprite>("CompanionArt/Pedestal"),190,572,340,126.5f);
        ped.transform.SetAsLastSibling();foreach(string n in new[]{"CharacterPreview","HeadwearPreview","CharacterLock"})if(r.Find(n))r.Find(n).SetAsLastSibling();
        Button(r.Find("CHARACTERS"),710,245,300);Button(r.Find("HEADWEAR"),1060,245,300);
        foreach(Transform c in r)
        {
            bool character=c.name.StartsWith("Character_"),hat=c.name.StartsWith("Headwear_");if(!character&&!hat)continue;int i=0;if(character)i=PlayerAvatarStore.Index(c.name.Substring(10));else int.TryParse(c.name.Substring(9),out i);
            int slot=i%6;float x=character?(i<3?650+i*260:780+(i-3)*260):650+(slot%3)*260;float y=character?(i<3?330:550):330+(slot/3)*220;
            Place(c,x,y,240,205);Plain(c);Tray(c,"ApprovedCharacterCard",0,0,240,205);
            Text(c.Find("Name"),12,9,216,35,20,true);Place(c.Find("FullBody"),65,40,110,105);Place(c.Find("Hat"),65,40,110,105);Place(c.Find("Lock"),101,107,38,38);Text(c.Find("None"),20,47,200,65,25,true);
            Text(c.Find("Unlock"),14,144,212,51,17,true);var action=c.Find("Action");if(action){Button(action,0,0,240);Place(action,0,0,240,205);action.GetComponent<Image>().color=Color.clear;foreach(var l in action.GetComponentsInChildren<TextMeshProUGUI>(true))l.gameObject.SetActive(false);action.SetAsLastSibling();}
            if(hat){Text(c.Find("Name"),12,121,216,31,19,true);var l=action?action.GetComponentInChildren<TextMeshProUGUI>(true):null;if(l){l.gameObject.SetActive(true);Place(l.transform,15,157,210,32);Style(l,17,true);}}
        }
        Text(r.Find("Notice"),165,780,430,60,19,true);Button(r.Find("REMOVE HAT"),735,782,230);Button(r.Find("SAVE & USE"),1110,770,300,null,true);Button(r.Find("PREV"),710,706,155);Button(r.Find("NEXT"),1220,706,155);Text(r.Find("PageLabel"),935,712,200,35,19,true);
    }
    public static void Studio(DecorationStudio s)
    {
        if(!s||!s.room)return;var r=s.panel.transform;Hide(r,"RoomWorkspace","InventoryWorkspace","ActionShelf","FixedAreaHelp","StudioSlotFrame","StudioActionFrame","StudioPreviewHeading","StudioPreviewDisk","StudioItemPreview","StudioPreviewHint","StudioPreviewGlow");s.coins.gameObject.SetActive(false);
        var bg=r.GetComponent<Image>();if(bg){bg.color=new Color(.97f,.91f,.79f);bg.raycastTarget=true;}
        Header(r,"Header","Title","DECORATE YOUR CAFE",540);IconButton(r.Find("Close"),"Back",35,32,72);Button(r.Find("ChangeBackground"),1190,34,360,"CHANGE BACKGROUND");
        Label(r,"StudioRoomCaption","ROOM PREVIEW",790,137,260,30,18,true);Text(s.roomName.transform,54,132,700,42,29);
        Tray(r,"UnifiedStudioTray",44,183,1012,574.5f);Place(s.room.transform,50,189,1000,562.5f);s.room.preserveAspect=true;
        var slots=r.Find("SlotButtons");Place(slots,0,0,1600,900);for(int i=0;i<s.slotButtons.Length;i++)Button(s.slotButtons[i].transform,50+(i%4)*254,765+(i/4)*62,238);
        Tray(r,"StudioInventoryFrame",1090,180,470,710);Text(r.Find("InventoryTitle"),1120,197,410,44,30,true);Text(s.pageLabel.transform,1120,240,410,35,20,true);
        var viewport=Node(r,"StudioOwnedList",1120,281,406,356);var scroll=viewport.GetComponent<ScrollRect>();if(scroll)scroll.enabled=false;
        var content=Node(viewport,"Items",0,0,406,356);
        for(int i=0;i<s.inventoryCards.Length;i++)
        {
            var c=s.inventoryCards[i];var box=c.preview.transform.parent;box.SetParent(content,false);Place(box,i%2*208,i/2*181,198,170);Plain(box);Tray(box,"ApprovedInventoryCard",0,0,198,170);
            Place(c.preview.transform,43,16,112,106);Text(c.title.transform,9,128,180,34,17,true);c.detail.gameObject.SetActive(false);Place(c.button.transform,0,0,198,170);var image=c.button.GetComponent<Image>();image.enabled=true;image.color=Color.clear;c.action.gameObject.SetActive(false);
        }
        Text(s.selection.transform,1120,698,410,36,19,true);Button(s.previous.transform,1127,655,130);Button(s.next.transform,1393,655,130);
        Button(s.remove.transform,1128,740,185,"REMOVE ITEM");Button(s.clear.transform,1337,740,185,"CLEAR ROOM");Button(s.save.transform,1150,797,350,"SAVE ROOM",true);
        Text(s.status.transform,65,877,980,22,15,true);
        // Retain the existing equip control for scene and event compatibility; card clicks equip directly.
        var e=Node(r,"StudioEquip",1128,740,185,46.25f);if(!e.GetComponent<Image>())e.gameObject.AddComponent<Image>();if(!e.GetComponent<Button>())e.gameObject.AddComponent<Button>();e.gameObject.SetActive(false);
    }
    public static void StudioItem(DecorationStudio s,DecorationItem item,bool equipped)
    {if(!s.panel.transform.Find("StudioEquip"))Studio(s);s.panel.transform.Find("StudioEquip").gameObject.SetActive(false);}
}
