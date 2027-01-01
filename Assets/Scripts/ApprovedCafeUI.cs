using TMPro;
using UnityEngine;
using UnityEngine.UI;
using U=UnifiedCafeLayouts;

[DefaultExecutionOrder(10000)]
public sealed class ApprovedCafeUI : MonoBehaviour
{
    ProgressUI progress;int previousPanels=-1,previousCoins=-1;string previousRecords;
    void Start(){progress=GetComponent<ProgressUI>();ApplyScene(progress);var canvas=GetComponent<Canvas>();if(canvas){var responsive=GetComponent<LandscapeResponsiveUI>();if(!responsive)responsive=gameObject.AddComponent<LandscapeResponsiveUI>();responsive.Configure(progress.ui);}}
    void LateUpdate()
    {
        if(!progress)return;var c=progress.GetComponent<CacaoUIController>();var ui=progress.ui;
        int flags=(ui.settingsPanel.gameObject.activeSelf?1:0)|(c.pausePanel.activeSelf?2:0)|(c.winPanel.activeInHierarchy?4:0)|(c.losePanel.activeInHierarchy?8:0)|(ui.GameplayActive?16:0);
        if(flags!=previousPanels){previousPanels=flags;Settings(progress,ui.GameplayActive);if(c.losePanel.activeInHierarchy)Failed(progress);}
        if(c.winPanel.activeInHierarchy&&previousRecords!=progress.resultRecords.text){previousRecords=progress.resultRecords.text;VictoryRecords(progress);}
        int coins=EconomyStore.Inventory.coins;if(coins!=previousCoins){previousCoins=coins;foreach(var label in GetComponentsInChildren<TextMeshProUGUI>(true))if(label.name=="ApprovedCoinValue")label.text=coins.ToString("N0");}
    }
    public static void ApplyScene(ProgressUI p)
    {
        if(p)RepairHeaderSprites(p.transform);
        if(!p)return;Gameplay(p);Menu(p);var selectTitle=p.ui.levelSelectPanel.Find("Text__SELECT_LEVEL");if(selectTitle){var label=selectTitle.GetComponent<TextMeshProUGUI>();label.enableAutoSizing=false;label.fontSize=label.fontSizeMin=label.fontSizeMax=54;label.UpdateMeshPadding();}U.Currency(p.ui.levelSelectPanel,1520/1.2f,48/1.2f);U.Hide(p.ui.levelSelectPanel,"Plate__Status","Icon__Coin","Text__275");Settings(p,false);Pause(p);Victory(p);Failed(p);
        var shop=p.GetComponent<ShopUI>();if(shop){U.Shop(shop);U.Studio(shop.decorations);BackgroundChooser(shop.decorations);Preview(shop.decorations.preview,false,"cafe","moonlight_moonflowerplant");}
        var daily=p.GetComponent<DailyRewardUI>();if(daily)Daily(daily);
    }
    public static void RepairHeaderSprites(Transform root)
    {
        var sprite=U.Sprite("Panel__Header");if(!sprite)return;
        foreach(var image in root.GetComponentsInChildren<Image>(true))
            if(image.name=="Panel__Header" && !SceneUILayout.OwnsMainMenu(image.transform)){
                image.sprite=sprite;image.type=Image.Type.Simple;
                image.preserveAspect=true;image.useSpriteMesh=false;
            }
    }
    public static void Menu(ProgressUI p)
    {
        if (!p || SceneUILayout.OwnsMainMenu(p.ui.mainMenuPanel)) return;
        var r=p.ui.mainMenuPanel;U.Currency(r,1520/1.2f,48/1.2f);U.Hide(r,"Icon__Coin","Plate__Status","Text__275");
        string[] names={"AchievementMenuButton","RoomRewardMenuButton","LeaderboardButton","OpenStudio","Icon__Settings"};string[] captions={"ACHIEVEMENTS","ROOM REWARDS","LEADERBOARD","INVENTORY","SETTINGS"};
        for(int i=0;i<names.Length;i++){var t=r.Find(names[i]) as RectTransform;if(!t)continue;var l=t.Find("Label");if(l)l.gameObject.SetActive(false);float w=t.rect.width/1.2f,h=t.rect.height/1.2f;U.Label(t,"ApprovedFeatureCaption",captions[i],-35,h-3,w+70,32,19,true);}
        var achievements=r.Find("AchievementMenuButton");if(achievements){var rt=(RectTransform)achievements;rt.anchoredPosition=new Vector2(rt.anchoredPosition.x,-305);}
        Text(p.menuStars.transform,40,485,310,31,21,true);
        foreach(var path in new[]{"Text__SHOP","DailyRewardsButton/Caption"}){
            var node=r.Find(path);if(!node)continue;var label=node.GetComponent<TextMeshProUGUI>();
            if(label){label.color=U.Cocoa;label.fontSharedMaterial=Resources.Load<Material>("ApprovedUI/LegacyCoffeeLettering");label.UpdateMeshPadding();}
        }
        foreach(var name in new[]{"Text__ANIMAL","Text__MATCH"}){
            var node=r.Find(name);if(!node)continue;var label=node.GetComponent<TextMeshProUGUI>();
            if(label){label.fontSharedMaterial=Resources.Load<Material>("ApprovedUI/LegacyLogoLettering");label.UpdateMeshPadding();}
        }
        AlignMenuMedals(p);
    }
    public static void AlignMenuMedals(ProgressUI p)
    {
        if (!p || !p.ui || !p.menuStars || !p.ui.mainMenuPanel || SceneUILayout.OwnsMainMenu(p.ui.mainMenuPanel)) return;
        var achievement = p.ui.mainMenuPanel.Find("AchievementMenuButton");
        var caption = achievement ? achievement.Find("ApprovedFeatureCaption") as RectTransform : null;
        if (!caption) return;
        var label = p.menuStars.rectTransform;
        var bottom = caption.TransformPoint(new Vector3(caption.rect.center.x, caption.rect.yMin - 5, 0));
        label.position = bottom - label.TransformVector(new Vector3(label.rect.center.x, label.rect.yMax, 0));
    }
    static void Text(Transform t,float x,float y,float w,float h,float size,bool center=false)=>U.Text(t,x/1.2f,y/1.2f,w/1.2f,h/1.2f,size/1.2f,center);
    static void Move(Transform t,float x,float y,float w,float h){if(t)GameplayHudStyle.Place((RectTransform)t,x,y,w,h);}
    public static void Gameplay(ProgressUI p)
    {
        var r=p.ui.gameplayPanel;var c=p.GetComponent<CacaoUIController>();
        Move(r.Find("LevelPlate"),35,20,396,132);Text(p.ui.gameplayLevelText.transform,65,55,335,56,42,true);
        Text(r.Find("Text__SCORE"),65,188,140,46,28);Text(c.scoreNumber.transform,195,183,230,56,38);
        Text(r.Find("Text__PAIRS"),65,267,130,45,28);Text(c.pairsText.transform,195,267,230,45,32);
        Move(r.Find("Icon__Timer"),55,380,73,73);Text(c.timerText.transform,150,383,200,57,34);Move(p.grid.timeSlider.transform,50,460,270,50);
        var goal=p.goalTitle.transform.parent;Move(goal,510,12,900,160);Text(p.goalTitle.transform,0,0,900,38,23,true);Move(goal.Find("TrackPNG"),0,50,900,54);Text(p.turns.transform,0,113,900,31,22,true);
        U.Hide(goal,"TimeGoal","ChallengeGoal","Backing");
        U.Currency(r,1495/1.2f,30/1.2f);U.Hide(r,"CoinPlate","CoinValue","Icon__Coin");
        Move(r.Find("Icon__Pause"),1780,16,106,106);U.Label(r,"ApprovedPauseCaption","PAUSE",1765/1.2f,128/1.2f,140/1.2f,36/1.2f,22/1.2f,true);
        Move(r.Find("StarGoalHelp"),1788,178,90,90);U.Label(r,"ApprovedHelpCaption","HELP",1763/1.2f,274/1.2f,140/1.2f,36/1.2f,22/1.2f,true);
        Text(r.Find("Text__SHUFFLE"),8,1028,144,40,25,true);Text(r.Find("Text__HINT"),177,1028,144,40,25,true);
        var quiet=r.Find("Overlay__WarmQuiet");if(quiet){var img=quiet.GetComponent<Image>();if(img){var color=img.color;color.a=.25f;img.color=color;}}
        if(c && p.grid) c.PrepareBoardView(p.grid.columns*p.grid.tileSize,p.grid.rows*p.grid.tileSize);
        var companion=p.GetComponent<GameplayCompanionUI>();if(companion) companion.ApplyLayout();
    }
    public static void Settings(ProgressUI p,bool gameplay)
    {
        var r=p.ui.settingsPanel;U.IconButton(r.Find("Icon__Close"),"Back",33,33,75);var home=r.Find("Button__RETURN HOME");var retry=r.Find("RestartLevel");
        if(gameplay){U.IconButton(home,"Home",690/1.2f,758/1.2f,80/1.2f);U.IconButton(retry,"Retry",1150/1.2f,758/1.2f,80/1.2f);U.Label(r,"ApprovedHomeCaption","HOME",650/1.2f,844/1.2f,160/1.2f,38/1.2f,22/1.2f,true);U.Label(r,"ApprovedRetryCaption","RETRY",1110/1.2f,844/1.2f,160/1.2f,38/1.2f,22/1.2f,true);}
        else{U.Button(home,640,671,320,"RETURN HOME");U.Hide(r,"ApprovedHomeCaption","ApprovedRetryCaption");}
        if(retry)retry.gameObject.SetActive(gameplay);
        // Use the complete PNG rather than the legacy cropped sprite mesh.
        var header=r.Find("Panel__Header").GetComponent<Image>();
        header.sprite=U.Sprite("Panel__Header");header.type=Image.Type.Simple;header.preserveAspect=true;header.useSpriteMesh=false;
        Move(header.transform,660,145,600,200);
        var heading=r.Find("Text__SETTINGS").GetComponent<TextMeshProUGUI>();
        Move(heading.transform,710,214,500,72);U.Style(heading,42,true,true);heading.enableAutoSizing=false;heading.fontSize=54;heading.UpdateMeshPadding();
        string[] labels={"Text__Master_volume","Text__Music","Text__Sound_effects"};
        for(int i=0;i<labels.Length;i++){var label=r.Find(labels[i]).GetComponent<TextMeshProUGUI>();Move(label.transform,650,350+i*125,290,58);U.Style(label,30);label.enableAutoSizing=false;label.fontSize=35;label.UpdateMeshPadding();}
        var audio=Object.FindObjectOfType<AudioSettingsUI>(true);
        if(audio){LoadingVolumeStyle.Apply(audio);var values=new[]{audio.masterValueText,audio.musicValueText,audio.sfxValueText};
            for(int i=0;i<values.Length;i++)if(values[i]){var value=values[i];Move(value.transform,1215,323+i*125,100,43);U.Style(value,28,true);value.enableAutoSizing=false;value.fontSize=32;value.UpdateMeshPadding();}}
        foreach(var label in r.GetComponentsInChildren<TextMeshProUGUI>(true))
            if(label.color.r>.8f&&label.color.g>.7f){label.fontSharedMaterial=Resources.Load<Material>("ApprovedUI/LegacySettingsCreamLettering");label.UpdateMeshPadding();}
    }
    public static void Pause(ProgressUI p)
    {
        var r=p.GetComponent<CacaoUIController>().pausePanel.transform;U.IconButton(r.Find("Icon__Close"),"Back",33,33,75);
        U.IconButton(r.Find("Icon__Home"),"Home",714/1.2f,728/1.2f,92/1.2f);U.IconButton(r.Find("Icon__Retry"),"Retry",914/1.2f,728/1.2f,92/1.2f);
        Move(r.Find("PauseSettings"),1119,733,82,82);Text(r.Find("Text__HOME"),675,820,170,44,28,true);Text(r.Find("Text__RETRY"),875,820,170,44,28,true);Text(r.Find("SettingsCaption"),1075,820,170,44,28,true);
    }
    public static void Victory(ProgressUI p)
    {
        var c=p.GetComponent<CacaoUIController>();var r=c.winPanel.transform;U.Hide(r,"ScoreCard","RewardCard");
        Text(p.grid.textTitle.transform,610,304,700,60,44,true);Text(c.winLevelText.transform,690,389,540,48,31,true);
        Move(p.resultStars.transform,715,439,490,105);p.resultStars.UsePngStars();
        Text(r.Find("ScoreLabel"),580,625,340,37,25,true);var sl=r.Find("ScoreLabel");if(sl)sl.GetComponent<TextMeshProUGUI>().text="FINAL SCORE";
        Text(r.Find("RewardLabel"),995,625,340,37,25,true);Text(c.winScoreText.transform,580,666,340,77,65,true);Text(c.winRewardText.transform,1120,671,220,70,54,true);
        U.Art(r,"ApprovedRewardCoin",U.Sprite("Icon__Coin"),1045/1.2f,673/1.2f,69/1.2f,69/1.2f);
        U.Line(r,"ApprovedScoreDivider",960/1.2f,638/1.2f,2/1.2f,106/1.2f);U.Line(r,"ApprovedRecordDivider",580/1.2f,763/1.2f,760/1.2f,2/1.2f);
        p.resultRecords.enabled=false;U.Hide(p.resultRecords.transform,"WordPng","PngCharacters");var png=p.resultRecords.GetComponent<PngTextView>();if(png)png.enabled=false;
        Move(p.grid.btnNextLevel.transform,760,868,400,133);U.Style(c.continueText,28,true,true);
        U.IconButton(r.Find("Icon__Home"),"Home",565/1.2f,891/1.2f,80/1.2f);U.IconButton(r.Find("Icon__Retry"),"Retry",1275/1.2f,891/1.2f,80/1.2f);
        U.Label(r,"ApprovedHomeCaption","HOME",535/1.2f,975/1.2f,140/1.2f,35/1.2f,20/1.2f,true);U.Label(r,"ApprovedRetryCaption","RETRY",1245/1.2f,975/1.2f,140/1.2f,35/1.2f,20/1.2f,true);
        VictoryRecords(p);
    }
    static void VictoryRecords(ProgressUI p)
    {
        var r=p.GetComponent<CacaoUIController>().winPanel.transform;string text=p.resultRecords.text??"";
        string[] headings={"BEST SCORE","BEST TIME","BEST COMBO"};for(int i=0;i<3;i++){
            var match=System.Text.RegularExpressions.Regex.Match(text,headings[i]+@"\s+([^|\r\n]+)");string value=match.Success?match.Groups[1].Value.Trim():"—";
            U.Label(r,"ApprovedRecordTitle"+i,headings[i],(565+i*270)/1.2f,776/1.2f,250/1.2f,28/1.2f,17/1.2f,true);
            U.Label(r,"ApprovedRecordValue"+i,value,(565+i*270)/1.2f,805/1.2f,250/1.2f,36/1.2f,26/1.2f,true);}
    }
    public static void Failed(ProgressUI p)
    {
        var c=p.GetComponent<CacaoUIController>();var r=c.losePanel.transform;U.Hide(r,"Panel__Small","Panel__Header");
        var tray=U.Art(r,"ApprovedFailedTray",Resources.Load<Sprite>("CoffeeEffects/VictoryTray"),400,250,800,554);tray.type=Image.Type.Sliced;tray.preserveAspect=false;tray.pixelsPerUnitMultiplier=2.2f;tray.transform.SetSiblingIndex(1);
        U.Tray(r,"ApprovedFailedHeader",590/1.2f,250/1.2f,740/1.2f,105/1.2f).transform.SetSiblingIndex(2);
        U.Tray(r,"ApprovedFailedSummary",525/1.2f,510/1.2f,870/1.2f,255/1.2f).transform.SetSiblingIndex(2);
        Text(r.Find("Text__TIME_S_UP"),610,268,700,70,43,true);Text(r.Find("Text__One_more_try_"),580,399,760,58,36,true);if(r.Find("Text__One_more_try_"))r.Find("Text__One_more_try_").GetComponent<TextMeshProUGUI>().text="Your next brew is waiting.";
        bool noMoves=p.grid.Session && p.grid.Session.FailureReason==LevelFailureReason.NoMoreMoves;
        var heading=r.Find("Text__TIME_S_UP").GetComponent<TextMeshProUGUI>();
        heading.text=noMoves?"NO MORE MOVES":"TIME'S UP!";
        Move(c.loseIcon.transform,866,95,188,188);U.IconButton(r.Find("Icon__Close"),"Back",33,33,75);
        U.IconButton(r.Find("Button__RETURN HOME"),"Home",722/1.2f,812/1.2f,90/1.2f);U.IconButton(r.Find("Button__TRY AGAIN"),"Retry",1108/1.2f,812/1.2f,90/1.2f);
        U.Label(r,"ApprovedHomeCaption","HOME",680/1.2f,914/1.2f,174/1.2f,38/1.2f,23/1.2f,true);U.Label(r,"ApprovedRetryCaption","RETRY",1066/1.2f,914/1.2f,174/1.2f,38/1.2f,23/1.2f,true);
        string pairs=c.pairsText.text??"0 / 0";float percent=0;var nums=System.Text.RegularExpressions.Regex.Matches(pairs,@"\d+");if(nums.Count>1&&float.TryParse(nums[0].Value,out float done)&&float.TryParse(nums[1].Value,out float total)&&total>0)percent=100*done/total;
        string[] titles={"SCORE","PAIRS MATCHED","COFFEE BREWED"},values={c.scoreNumber.text,pairs,Mathf.RoundToInt(percent)+"%"};
        for(int i=0;i<3;i++){U.Label(r,"ApprovedFailedTitle"+i,titles[i],(565+i*270)/1.2f,537/1.2f,250/1.2f,37/1.2f,23/1.2f,true);U.Label(r,"ApprovedFailedValue"+i,values[i],(565+i*270)/1.2f,584/1.2f,250/1.2f,65/1.2f,46/1.2f,true);}
        U.Art(r,"ApprovedFailedHint",U.Sprite("Icon__Hint"),635/1.2f,682/1.2f,65/1.2f,65/1.2f);U.Label(r,"ApprovedHintMessage","A Hint can help you find your next pair.",715/1.2f,688/1.2f,600/1.2f,50/1.2f,25/1.2f,true);
        var shade=r.Find("Overlay__Modal");if(shade){var img=shade.GetComponent<Image>();if(img)img.color=new Color(.043f,.02f,.008f,.94f);}
    }
    public static void Preview(DecorationPreview d,bool background,string backgroundId,string itemId)
    {
        if(!d||!d.panel)return;var r=d.panel.transform;U.Frame(r.Find("Frame"),"RoomRewards");U.Header(r,"Header","Heading",background?"BACKGROUND PREVIEW":"ACCESSORY PREVIEW",700);U.IconButton(r.Find("Close"),"Back",35,32,72);
        U.Tray(r,"ApprovedRoomMat",75,260,990,580);U.Place(d.room.transform,90,275,960,540);d.room.preserveAspect=true;
        U.Tray(r,"ApprovedPreviewInfo",1090,260,435,580);U.Text(d.title.transform,1120,292,375,68,28,true);U.Text(d.description.transform,1125,558,365,126,21,true);U.Button(d.actionButton.transform,1145,718,325,null,true);U.Text(d.status.transform,1125,785,365,42,16,true);
        var bg=EconomyStore.FindBackground(backgroundId);var item=EconomyStore.FindDecoration(itemId);var sprite=background?(bg==null?null:bg.companionPedestal):(item==null?null:item.sprite);
        U.Art(r,"ApprovedPreviewHero",sprite,1197,370,220,145);U.Label(r,"ApprovedPreviewHeroCaption",background?"MATCHING PEDESTAL INCLUDED":item==null?"":DecorationSlots.Label(item.slot),1125,522,365,29,18,true);
        U.Label(r,"ApprovedPreviewRoomName",bg==null?"":bg.displayName,120,222,900,36,25);
        if(!Application.isPlaying&&bg!=null){d.room.sprite=bg.baseSprite?bg.baseSprite:bg.sprite;d.title.text=background?bg.displayName:item?.displayName;d.description.text=background?"Choose a room, then mix accessories from any collection.":"Try this item in your room before equipping.";}
    }
    public static void BackgroundChooser(DecorationStudio s)
    {
        if(!s||!s.backgroundPanel)return;var r=s.backgroundPanel.transform;U.Hide(r,"Frame","Surface","RoomWorkspace","InventoryWorkspace","Help");
        var bg=r.GetComponent<Image>();if(bg)bg.color=new Color(.97f,.91f,.79f);
        U.Header(r,"Header","Title","CHANGE BACKGROUND",570);U.IconButton(r.Find("Close"),"Back",35,32,72);
        var selected=EconomyStore.FindBackground(s.BrowsedBackground??s.Draft?.backgroundId??"cafe");
        U.Tray(r,"ApprovedChooserMat",44,207,1012,574.5f);var picture=U.Art(r,"ApprovedChooserRoom",selected==null?null:selected.baseSprite?selected.baseSprite:selected.sprite,50,213,1000,562.5f);
        U.Label(r,"ApprovedChooserName",selected==null?"":selected.displayName,54,158,990,40,29);
        for(int i=0;i<s.backgroundCards.Length;i++){
            var c=s.backgroundCards[i];var box=c.preview.transform.parent;U.Place(box,1090+i%2*250,210+i/2*255,220,235);U.Plain(box);U.Tray(box,"ApprovedBackgroundCard",0,0,220,235);U.Text(c.title.transform,12,13,196,39,21,true);U.Place(c.preview.transform,15,58,190,107);U.Text(c.detail.transform,10,170,200,25,16,true);U.Button(c.button.transform,25,192,170);}
        U.Button(s.backgroundPrevious.transform,1110,718,130);U.Button(s.backgroundNext.transform,1390,718,130);U.Text(s.backgroundPageLabel.transform,1100,761,420,30,18,true);
        var use=U.Node(r,"ApprovedUseBackground",1150,802,330,82.5f);if(!use.GetComponent<Image>())use.gameObject.AddComponent<Image>();var b=use.GetComponent<Button>();if(!b){b=use.gameObject.AddComponent<Button>();U.Label(use,"Label","USE THIS ROOM",0,0,330,82.5f,23,true);b.onClick.AddListener(s.UseBrowsedBackground);}U.Button(use,1150,802,330,"USE THIS ROOM",true);
        U.Art(r,"ApprovedChooserPedestal",selected==null?null:selected.companionPedestal,75,790,210,78);U.Label(r,"ApprovedChooserTip","Matching pedestal included. Save in Decorate to apply.",310,795,725,64,22);
    }
    static void DailyMintOutline(Transform parent,string name,Transform frame,float x,float y,float width,float height,float radius,bool visible)
    {
        var rect=U.Node(parent,name,x,y,width,height);var image=rect.GetComponent<RoundedImage>();if(!image)image=rect.gameObject.AddComponent<RoundedImage>();
        image.color=name=="ApprovedTodayFeatureBorder" ? new Color(.25f,.67f,.39f,.65f) : new Color(.57f,.77f,.65f);image.cornerRadius=radius*1.2f;image.raycastTarget=false;rect.gameObject.SetActive(visible);
        int index=frame.GetSiblingIndex();if(rect.GetSiblingIndex()<index)index--;rect.SetSiblingIndex(Mathf.Max(0,index));
    }
    public static void Daily(DailyRewardUI d,DailyRewardStatus? previewState=null)
    {
        if(!d||d.cards==null||d.cards.Length<7)return;var r=d.cards[0].background.transform.parent;var state=previewState??EconomyStore.DailyStatus;foreach(Transform old in d.panel.transform)if(old.name.StartsWith("Approved"))old.gameObject.SetActive(false);U.Place(r,0,0,1600,900);var dailyPanel=r.Find("Panel");if(dailyPanel){U.Place(dailyPanel,50,30,1500,844.2f);dailyPanel.SetAsFirstSibling();}U.Header(r,"Header","Title","DAILY REWARDS",560);U.Text(r.Find("Subtitle"),200,182,1200,40,24,true);U.IconButton(d.closeButton.transform,"Back",35,32,72);
        for(int i=0;i<7;i++){
            var c=d.cards[i];U.Place(c.background.transform,169+i*182,550,170,155);c.background.pixelsPerUnitMultiplier=7;bool claimed=i<state.collected,ready=state.canClaim&&i+1==state.day;c.claimed.SetActive(false);c.locked.SetActive(!claimed&&!ready);c.today.SetActive(false);var tile=U.Tray(c.background.transform,"ApprovedDayFrame",0,0,170,155);RewardFrameArt.Apply(tile,claimed?"Claimed":i==6?"Day7":"Common");tile.pixelsPerUnitMultiplier=7;c.background.enabled=false;DailyMintOutline(c.background.transform,"ApprovedTodayBorder",tile.transform,3,3,164,149,26,ready);
            foreach(var label in c.background.GetComponentsInChildren<TextMeshProUGUI>(true))if(System.Array.IndexOf(c.amounts,label)<0&&label!=c.status)label.gameObject.SetActive(false);
            U.Hide(c.background.transform,"Chest","FashionReward","WeeklyTitle","WeeklyTreat","RewardTray");U.Label(c.background.transform,"ApprovedDay","DAY "+(i+1),15,18,140,28,20,true);
            if(c.rewards)U.Place(c.rewards.transform,0,0,170,155);int count=0;var reward=DailyRewardSchedule.Reward(i+1);int[] values={reward.coins,reward.hints,reward.shuffles};foreach(int v in values)if(v>0)count++;
            int col=0;for(int k=0;k<3;k++){bool visible=values[k]>0;c.icons[k].gameObject.SetActive(visible);c.amounts[k].gameObject.SetActive(visible);if(!visible)continue;float size=count>1?46:64;float x=85+(col-(count-1)*.5f)*54-size/2;if(i==2)x=22;U.Place(c.icons[k].transform,x,49,size,size);U.Text(c.amounts[k].transform,x-8,112,size+16,28,20,true);c.amounts[k].text=(k==0?"+":"x")+values[k];col++;}
            if(i==2)U.Art(c.background.transform,"ApprovedHat",Resources.Load<Sprite>("AvatarFashion/Chef"),96,50,50,50);
            if(i==6){foreach(var icon in c.icons)icon.gameObject.SetActive(false);foreach(var amount in c.amounts)amount.gameObject.SetActive(false);U.Art(c.background.transform,"ApprovedCat",Resources.Load<Sprite>("PlayerAvatars/Cat"),47,46,76,70);U.Label(c.background.transform,"ApprovedCatCaption","CAFE CAT",15,118,140,25,18,true);}
            U.Place(c.locked.transform,137,7,25,25);U.Place(c.claimed.transform,132,5,30,30);U.Place(c.today.transform,117,3,45,25);c.status.gameObject.SetActive(false);
        }
        var todayFrame=U.Tray(r,"ApprovedTodayFeature",155,226,610,280);
        DailyMintOutline(r,"ApprovedTodayFeatureBorder",todayFrame.transform,151,222,618,288,43,true);
        int day=Mathf.Clamp(state.day,1,7);var gift=DailyRewardSchedule.Reward(day);
        var heading=U.Label(r,"ApprovedTodayHeading","DAY "+day+(state.canClaim?" · TODAY":" · COLLECTED"),180,244,560,44,30,true);heading.color=new Color(.322f,.522f,.412f);
        var readyText=U.Label(r,"ApprovedTodayState",state.canClaim?"Ready to collect":"Collected today",584,343,160,54,20,true);readyText.color=new Color(.459f,.592f,.451f);
        U.Art(r,"ApprovedTodayCheck",CafeUIDetailArt.Check,642,391,44,44);
        string[] art={"Reward__Coins","Icon__Hint","Icon__Shuffle"};int[] amounts={gift.coins,gift.hints,gift.shuffles};int visibleCount=0;foreach(int value in amounts)if(value>0)visibleCount++;
        bool fashionDay=day==3||day==7;int j=0;
        for(int k=0;k<3;k++){
            float size=day==7?76:120,x=day==7?200+j*95:visibleCount==1&&!fashionDay?400:205+j*155;
            float width=day==3?135:size;var img=U.Art(r,"ApprovedTodayGift"+k,U.Sprite(art[k]),x,day==7?326:303,width,size);
            float labelWidth=day==7?90:150;var label=U.Label(r,"ApprovedTodayAmount"+k,(k==0?"+":"x")+amounts[k],x+(width-labelWidth)/2,437,labelWidth,42,day==7?23:27,true);
            img.gameObject.SetActive(amounts[k]>0);label.gameObject.SetActive(amounts[k]>0);if(amounts[k]>0)j++;
        }
        var fashion=U.Art(r,"ApprovedTodayFashion",Resources.Load<Sprite>("AvatarFashion/"+(day==3?"Chef":"Sakura")),day==7?485:423,day==7?326:305,day==7?76:130,day==7?76:118);fashion.gameObject.SetActive(fashionDay);
        var fashionLabel=U.Label(r,"ApprovedTodayFashionLabel",day==3?"CAFE CHEF HAT":"SAKURA BOW",day==7?470:403,437,day==7?106:170,42,day==7?16:22,true);fashionLabel.gameObject.SetActive(fashionDay);
        U.Tray(r,"ApprovedWeekFeature",800,226,640,280);U.Label(r,"ApprovedWeekHeading","DAY 7 · CAFE CAT",820,244,600,44,30,true);U.Label(r,"ApprovedWeekCaption","YOUR WEEKLY GRAND GIFT",820,285,600,29,19,true);U.Art(r,"ApprovedWeekCat",Resources.Load<Sprite>("PlayerAvatars/Cat"),820,310,178,178);U.Art(r,"ApprovedWeekHat",Resources.Load<Sprite>("AvatarFashion/Sakura"),1005,347,67,65);U.Label(r,"ApprovedWeekHatCaption","SAKURA BOW",991,425,95,42,14,true);
        var weekly=DailyRewardSchedule.Reward(7);int[] weekValues={weekly.coins,weekly.hints,weekly.shuffles};for(int k=0;k<3;k++){U.Art(r,"ApprovedWeekGift"+k,U.Sprite(art[k]),1100+k*101,344,67,67);U.Label(r,"ApprovedWeekValue"+k,(k==0?"+":"x")+weekValues[k],1100+k*101,425,67,42,26,true);}
        d.progress.text=state.collected+" / 7 COLLECTED";for(int i=0;i<d.progressDots.Length;i++)d.progressDots[i].color=i<state.collected?new Color(.49f,.71f,.31f):new Color(.89f,.8f,.65f);U.Text(d.progress.transform,152,759,310,42,24,true);for(int i=0;i<d.progressDots.Length;i++)U.Place(d.progressDots[i].transform,159+i*33,811,18,18);
        U.Button(d.claimButton.transform,610,752,380,null,true);U.Text(d.reminder.transform,1100,755,370,62,20,true);U.Text(d.notice.transform,400,710,800,32,18,true);
        foreach(var text in r.GetComponentsInChildren<TextMeshProUGUI>(true))if(text.name=="WeeklyTitle"||text.name=="WeeklyTreat")text.gameObject.SetActive(false);
    }
}

