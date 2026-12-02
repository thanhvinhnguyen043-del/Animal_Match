using TMPro;
using UnityEngine;
using UnityEngine.UI;
using W=ReviewedCafeWidgets;

public sealed partial class LeaderboardUI
{
    public void PrepareReviewedScene()
    {
        progress=GetComponent<ProgressUI>();PreparePanelSceneView();var root=transform.Find("OnlineLeaderboard");W.HideChildren(root);var p=W.Page(root);p.gameObject.SetActive(true);
        W.Art(p,"Background","CafeBackground",0,0,1600,900);W.Fill(p,"Wash",0,0,1600,900,"#fff4dc").color=new Color(1,.957f,.863f,.65f);
        W.Header(p,"CAFE LEADERBOARD",600,34);W.Rect(p.Find("Header"),"Unused",0,0,0,0);var header=(RectTransform)p.Find("Header");GameplayHudStyle.Place(header,500,-10,600,200);W.Rect(p,"Heading",540,73,520,54);
        W.Baseline(p,"Caption","Make every match count.",400,177,800,22,true,false,"#95734d");var back=W.Art(p,"Back","Back",35,32,72,72);back.raycastTarget=true;var close=back.GetComponent<Button>()??back.gameObject.AddComponent<Button>();close.onClick.RemoveAllListeners();close.onClick.AddListener(Close);
        W.Button(p,"Refresh","REFRESH",1300,54,244,Reload,false,23);W.Label(p,"Status","GLOBAL · BEST SCORE",1070,137,470,65,16,true,false,"#8d6a47");
        W.Frame(p,"ChampionsFrame",48,228,600,534,"Common",38);W.Baseline(p,"ChampionsTitle","TOP BARISTAS",84,273,500,24);W.Baseline(p,"ChampionsSubtitle","THE COFFEE HALL OF FAME",84,302,500,18,false,false,"#a07d54");
        var stage=W.Rect(p,"Stage",69,315,558,354);if(!stage.GetComponent<RectMask2D>())stage.gameObject.AddComponent<RectMask2D>();var garden=W.Art(stage,"Garden","Garden",-35,0,629,354);garden.preserveAspect=false;W.Fill(stage,"Floor",0,277,558,77,"#dfad72",10);
        int[] ranks={2,1,3};float[] centers={150,348,546},feet={527,458,568},heights={157.8f,230.2f,112};string[] tiers={"Silver","Gold","Bronze"},animals={"Cat","Fox","Bunny"};
        for(int i=0;i<3;i++){int index=ranks[i]-1;float cx=centers[i],size=i==1?151:145;var leader=W.Rect(p,"Champion"+index,0,0,1600,900);W.Art(leader,"Podium","Rank"+tiers[i],cx-85,660-heights[i],170,heights[i]);W.Art(leader,"Character",animals[i],cx-size/2,feet[i]-size*.992f,size,size);W.Baseline(leader,"Name","#"+ranks[i]+" · —",cx-96,694,192,21,true);W.Baseline(leader,"Score","—",cx-90,725,180,i==1?29:25,true,false,"#92704c");}
        W.Frame(p,"RankingsFrame",682,228,870,534,"Common",38);W.Baseline(p,"RankHeading","RANK",711,273,60,17,true,false,"#9b7851");W.Baseline(p,"PlayerHeading","PLAYER",855,273,400,17,false,false,"#9b7851");W.Label(p,"ScoreHeading","BEST SCORE",1300,248,190,35,17,true,false,"#9b7851");W.Fill(p,"Rule",716,291,801,1.5f,"#d6bd96");
        var viewport=W.Rect(p,"RankViewport",710,309,808,407);if(!viewport.GetComponent<RectMask2D>())viewport.gameObject.AddComponent<RectMask2D>();var hit=viewport.GetComponent<Image>()??viewport.gameObject.AddComponent<Image>();hit.color=Color.clear;hit.raycastTarget=true;var content=W.Rect(viewport,"Content",0,0,808,469);var scroll=viewport.GetComponent<ScrollRect>()??viewport.gameObject.AddComponent<ScrollRect>();scroll.viewport=viewport;scroll.content=content;scroll.horizontal=false;scroll.vertical=true;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=35;
        for(int i=3;i<10;i++){float y=(i-3)*67;var row=W.Fill(content,"Entry"+i,0,y,808,64,i%2==0?"#fff7e5":"#f3e4c8",17).transform;W.Label(row,"Rank",(i+1).ToString(),0,7,62,50,27,true,false,"#9d7950");PortraitReviewed(row,"Portrait",70,4,56);W.Baseline(row,"Name","—",145,29,460,23);W.Baseline(row,"Detail","GLOBAL PLAYER",145,52,420,15,false,false,"#a17d56");var score=W.Label(row,"Score","—",595,7,181,50,27,false);score.alignment=TextAlignmentOptions.MidlineRight;}
        W.Baseline(p,"RankFooter","Keep brewing. Your next place is waiting.",741,733,720,16,false,false,"#9b7953");
        W.Frame(p,"PersonalFrame",51,786,1498,95,"Common",27);PortraitReviewed(p,"PersonalPortrait",76,801,64);W.Baseline(p,"PersonalName","YOUR CAFE",159,829,300,25);W.Baseline(p,"PersonalRank","RANK —",159,855,300,16,false,false,"#719473");W.Baseline(p,"PersonalBestHeading","PERSONAL BEST",420,819,260,16,true,false,"#a17d56");W.Baseline(p,"PersonalBest","—",420,854,260,34,true);W.Label(p,"PersonalNote","Finish a level to join the cafe ranking.",775,807,430,55,19,false,false,"#64836a");W.Button(p,"Play","PLAY",1255,804,240,()=>{Close();progress.ui.PlayLatestLevel();},true,29);
    }
    static Image PortraitReviewed(Transform p,string n,float x,float y,float size){var frame=W.Fill(p,n,x,y,size,size,"#fff0ce",size*.22f).transform;if(!frame.GetComponent<RectMask2D>())frame.gameObject.AddComponent<RectMask2D>();return W.Art(frame,"Face","FaceFox",-size*.175f,0,size*1.35f,size);}
    static string OwnAnimalReviewed(){string id=EconomyStore.Inventory.avatar.selected;return char.ToUpperInvariant(id[0])+id.Substring(1);}
    void SetReviewedRow(int index,int rank,string player,string score,bool own)
    {
        var p=transform.Find("OnlineLeaderboard/ReviewedPage");if(!p)return;
        if(index<3){var champion=p.Find("Champion"+index);champion.Find("Name").GetComponent<TextMeshProUGUI>().text="#"+rank+" · "+player;champion.Find("Score").GetComponent<TextMeshProUGUI>().text=score;champion.Find("Character").GetComponent<Image>().enabled=player!="—";}
        else{var row=p.Find("RankViewport/Content/Entry"+index);row.GetComponent<Image>().color=W.Color(own?"#e4ecd4":index%2==0?"#fff7e5":"#f3e4c8");row.Find("Rank").GetComponent<TextMeshProUGUI>().text=rank.ToString();row.Find("Name").GetComponent<TextMeshProUGUI>().text=player;row.Find("Score").GetComponent<TextMeshProUGUI>().text=score;row.Find("Detail").GetComponent<TextMeshProUGUI>().text=own?"YOUR CAFE":"GLOBAL PLAYER";}
        if(own){if(index<3)p.Find("Champion"+index+"/Character").GetComponent<Image>().sprite=W.Sprite(OwnAnimalReviewed());else p.Find("RankViewport/Content/Entry"+index+"/Portrait/Face").GetComponent<Image>().sprite=W.Sprite("Face"+OwnAnimalReviewed());SetReviewedPersonal(rank,player,score);}
    }
    void SetReviewedPersonal(int rank,string name,string score)
    {var p=transform.Find("OnlineLeaderboard/ReviewedPage");if(!p)return;p.Find("PersonalPortrait/Face").GetComponent<Image>().sprite=W.Sprite("Face"+OwnAnimalReviewed());p.Find("PersonalName").GetComponent<TextMeshProUGUI>().text=name;p.Find("PersonalRank").GetComponent<TextMeshProUGUI>().text=rank>0?"YOUR CAFE · RANK #"+rank:"YOUR CAFE · RANK —";p.Find("PersonalBest").GetComponent<TextMeshProUGUI>().text=score;p.Find("PersonalNote").GetComponent<TextMeshProUGUI>().text="Your best score is saved online.";}
}
