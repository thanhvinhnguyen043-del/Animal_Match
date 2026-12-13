using TMPro;
using UnityEngine;
using UnityEngine.UI;
using W=ReviewedCafeWidgets;

public sealed partial class ActivityUI
{
    public void PrepareReviewedScene(){PrepareSceneView();ReviewedLayout(EconomyStore.Inventory);}
    static void MoveReviewed(Transform t,float x,float y,float w,float h){if(t)GameplayHudStyle.Place((RectTransform)t,x,y,w,h);}
    static void LabelReviewed(Transform t,float x,float y,float w,float h,float size,bool center=false)
    {if(!t)return;MoveReviewed(t,x,y,w,h);var l=t.GetComponent<TextMeshProUGUI>();if(l){l.font=GameTypography.Current.font;l.fontSharedMaterial=Resources.Load<Material>("ApprovedUI/CoffeeLettering");l.fontSizeMin=l.fontSizeMax=l.fontSize=size;l.enableAutoSizing=false;l.margin=Vector4.zero;l.alignment=center?TextAlignmentOptions.Center:TextAlignmentOptions.MidlineLeft;l.color=W.Color("#63391f");}}
    static void ButtonReviewed(Button b,float x,float y,float w,float size=23,bool violet=false)
    {if(!b)return;MoveReviewed(b.transform,x,y,w,w/4);var i=b.GetComponent<Image>();i.type=Image.Type.Simple;i.preserveAspect=true;if(violet&&i.sprite&&!i.sprite.name.Contains("Primary")&&!i.sprite.name.Contains("Green"))i.sprite=W.Sprite("VioletBlue");else i.sprite=W.Sprite(i.sprite&&(i.sprite.name.Contains("Primary")||i.sprite.name.Contains("Green"))?"Green":"Blue");var l=b.transform.Find("Label");LabelReviewed(l,3,0,w-6,w/4,size,true);if(l){var t=l.GetComponent<TextMeshProUGUI>();t.color=W.Color("#fff9e5");t.fontSharedMaterial=Resources.Load<Material>("ApprovedUI/CreamLettering");}}
    void ReviewedLayout(PlayerInventory p)
    {
        foreach(string n in new[]{"Surface","Trim","Paper"})if(page.Find(n))page.Find(n).gameObject.SetActive(false);
        var surface=W.Art(page,"ReviewedActivitiesSurface",tab==2?"VioletActivities":"Activities",50,100,1500,750);surface.transform.SetAsFirstSibling();
        W.Art(page,"Header","Header",520,-10,560,186.67f);W.Label(page,"Title","CAFE ACTIVITIES",555,64,490,68,40,true,true);var back=page.Find("X").GetComponent<Image>();back.sprite=W.Sprite("Back");back.type=Image.Type.Simple;back.preserveAspect=true;MoveReviewed(back.transform,35,32,72,72);if(back.transform.Find("Label"))back.transform.Find("Label").gameObject.SetActive(false);
        W.Label(page,"ReviewedIntro",tab==0?"Play a little. Collect a little.":tab==1?"Make it a great cafe week.":tab==2?"A special welcome, just for you.":"A little gift. A little more cafe time.",245,207,650,36,21);LabelReviewed(timer.transform,1070,207,395,36,18,true);LabelReviewed(notice.transform,180,804,1240,35,18,true);
        for(int i=0;i<tabs.Count;i++){ButtonReviewed(tabs[i],172+i*254,250,240,22,i==2);if(i==2)tabs[i].GetComponent<Image>().sprite=W.Sprite("VioletBlue");}W.Fill(page,"LimitedBadge",846,237,76,25,"#f6d88d",12);W.Label(page,"LimitedCaption","LIMITED",846,237,76,25,13,true);
        if(tab==3){ReviewedGifts(p);return;}
        var tasks=ActivityStore.Tasks(tab,day);
        for(int i=0;i<tasks.Count;i++){
            var task=tasks[i];var row=body.transform.Find("Task_"+task.id);if(!row)continue;float x=tab==2?150:150+i%2*450,y=tab==2?470+i*103:335+i/2*230,w=tab==2?890:430,h=tab==2?92:205;
            MoveReviewed(row,x,y,w,h);var img=row.GetComponent<Image>();img.sprite=W.Sprite("Common");img.enabled=true;img.color=Color.white;img.type=Image.Type.Sliced;img.pixelsPerUnitMultiplier=300/(tab==2?28:32);foreach(var outline in row.GetComponents<Outline>())outline.enabled=false;
            MoveReviewed(row.Find(task.icon),tab==2?20:22,tab==2?12:22,tab==2?67:83,tab==2?67:83);LabelReviewed(row.Find("Title"),tab==2?106:120,tab==2?4:14,tab==2?430:288,42,24);LabelReviewed(row.Find("Progress"),tab==2?106:120,tab==2?37:55,tab==2?430:288,30,tab==2?17:20);
            int value=Mathf.Min(task.target,ActivityStore.Value(p,tab,task));float bx=tab==2?106:28,by=tab==2?70:106,bw=tab==2?430:374;var track=W.Fill(row,"ReviewedTrack",bx,by,bw,tab==2?8:12,"#dfd0ab",6);var fill=W.Fill(row,"ProgressFill",bx,by,Mathf.Max(1,bw*value/task.target),tab==2?8:12,tab==2?"#b9a1d3":"#80b99d",6);fill.enabled=value>0;fill.transform.SetAsLastSibling();
            if(row.Find("ProgressTrack"))row.Find("ProgressTrack").gameObject.SetActive(false);
            MoveReviewed(row.Find("Coins"),tab==2?555:28,tab==2?14:144,39,39);LabelReviewed(row.Find("Reward"),tab==2?605:77,tab==2?7:144,100,40,tab==2?22:25);LabelReviewed(row.Find("Points"),tab==2?555:147,tab==2?55:148,130,32,tab==2?15:17);ButtonReviewed(row.Find("TaskAction").GetComponent<Button>(),tab==2?691:242,tab==2?23:140,tab==2?169:160,tab==2?21:24,tab==2);
        }
        if(tab==2){var banner=body.transform.Find("WelcomeBanner");MoveReviewed(banner,152,327,875,70);MoveReviewed(body.transform.Find("Plant"),0,0,0,0);LabelReviewed(body.transform.Find("WelcomeTitle"),180,334,835,32,23);LabelReviewed(body.transform.Find("WelcomeInfo"),180,365,835,28,18);body.transform.Find("WelcomeTitle").GetComponent<TextMeshProUGUI>().text="YOUR FIRST WEEK · A ONE-TIME WELCOME";for(int i=1;i<=7;i++){var b=body.transform.Find("DAY "+i);if(b)ButtonReviewed(b.GetComponent<Button>(),152+(i-1)*126,414,118,17,true);}}
        ReviewedMilestones(p);
    }
    void ReviewedMilestones(PlayerInventory p)
    {
        var side=body.transform.Find("MilestoneRewards");MoveReviewed(side,1090,315,332,485);var frame=side.Find("MilestoneFramePNG").GetComponent<Image>();frame.sprite=W.Sprite(tab==2?"VioletMilestone":"Milestone");frame.type=Image.Type.Sliced;frame.preserveAspect=false;frame.pixelsPerUnitMultiplier=frame.sprite.rect.width/332;MoveReviewed(frame.transform,0,0,332,485);
        LabelReviewed(side.Find("Title"),15,41,302,39,tab==2?20:21,true);if(tab==2)side.Find("Title").GetComponent<TextMeshProUGUI>().text="EXCLUSIVE REWARDS";
        // Square bounds keep preserveAspect artwork centered even with a top-left pivot.
        MoveReviewed(side.Find("Chest"),tab==2?112:104,tab==2?74:76,tab==2?108:124,tab==2?108:124);
        LabelReviewed(side.Find("CharacterReward"),20,188,292,22,15,true);if(side.Find("CharacterReward"))side.Find("CharacterReward").GetComponent<TextMeshProUGUI>().text="BLOSSOM BUNNY";
        MoveReviewed(side.Find("ProgressTrack"),38,211,256,14);int pts=ActivityStore.Points(p,tab);var targets=ActivityStore.Milestones(tab);MoveReviewed(side.Find("ProgressFill"),40,213,Mathf.Max(1,252*pts/(float)targets[2]),10);LabelReviewed(side.Find("Points"),41,433,250,39,22,true);
        for(int i=0;i<3;i++){MoveReviewed(side.Find("RewardSlot"+i),24+i*99,243,86,82);string icon=i==0?"Coins":i==1?"Hint":"Shuffle";MoveReviewed(side.Find(icon),42+i*99,258,50,50);LabelReviewed(side.Find("RewardDetails"+i),23+i*99,326,88,68,tab==2?11:12,true);side.Find("RewardDetails"+i).GetComponent<TextMeshProUGUI>().alignment=TextAlignmentOptions.Top;if(tab==2&&i==2)side.Find("Shuffle").GetComponent<Image>().sprite=W.Sprite("Bunny");ButtonReviewed(side.Find("MilestoneAction"+i).GetComponent<Button>(),24+i*99,384,86,15);}
    }
    void ReviewedGifts(PlayerInventory p)
    {
        var gift=body.transform.Find("FreeGift");MoveReviewed(gift,150,335,430,435);var gf=gift.Find("GiftFramePNG").GetComponent<Image>();gf.sprite=W.Sprite("Common");gf.type=Image.Type.Sliced;gf.pixelsPerUnitMultiplier=300/36f;MoveReviewed(gf.transform,0,0,430,435);
        W.Fill(gift,"DailyPill",89,19,252,34,"#d8e7cc",17);W.Label(gift,"DailyPillText","FREE EVERY DAY",89,19,252,34,19,true,false,"#5e8365");LabelReviewed(gift.Find("Title"),20,52,390,43,26,true);MoveReviewed(gift.Find("Chest"),117,96,196,151);LabelReviewed(gift.Find("Amount"),20,253,390,54,36,true);gift.Find("Amount").GetComponent<TextMeshProUGUI>().text="+50 COINS";W.Label(gift,"Note","No tasks. Just a thank-you for visiting.",20,305,390,35,17,true,false,"#92704e");foreach(var b in gift.GetComponentsInChildren<Button>(true))ButtonReviewed(b,55,347,320,27);
        var tasks=ActivityStore.Tasks(0);for(int i=1;i<tasks.Count;i++){var task=tasks[i];var row=body.transform.Find("DailyGiftTask_"+task.id);if(!row)continue;MoveReviewed(row,620,335+(i-1)*147,800,132);var img=row.GetComponent<Image>();img.sprite=W.Sprite("Common");img.type=Image.Type.Sliced;img.color=Color.white;img.pixelsPerUnitMultiplier=10;img.enabled=false;W.Frame(row,"ReviewedGiftFrame",0,0,800,132,"Common",30).transform.SetAsFirstSibling();MoveReviewed(row.Find(task.icon),21,27,82,82);LabelReviewed(row.Find("Title"),122,14,450,40,26);LabelReviewed(row.Find("Progress"),122,53,450,34,20);int v=Mathf.Min(task.target,ActivityStore.Value(p,0,task));W.Fill(row,"ReviewedTrack",122,96,410,10,"#dfd0ab",5);W.Fill(row,"ProgressFill",122,96,Mathf.Max(1,410*v/(float)task.target),10,"#80b99d",5);row.Find("ProgressFill").SetAsLastSibling();if(row.Find("ProgressTrack"))row.Find("ProgressTrack").gameObject.SetActive(false);foreach(var b in row.GetComponentsInChildren<Button>(true))ButtonReviewed(b,590,75,178,23);W.Art(row,"RewardCoin","Coins",580,22,37,37);W.Label(row,"RewardAmount","+"+task.reward.coins,629,18,150,43,26);}
    }
}
