using TMPro;
using UnityEngine;
using UnityEngine.UI;
using W=ReviewedCafeWidgets;

public static class ReviewedMechanicUI
{
    static RectTransform Root(Transform owner,string name)
    {var r=W.Rect(owner,name,0,0,1920,1080);W.PreviewRoot(r);if(!r.GetComponent<Canvas>()){var c=r.gameObject.AddComponent<Canvas>();c.overrideSorting=true;c.sortingOrder=1100;r.gameObject.AddComponent<GraphicRaycaster>();}var shade=r.GetComponent<Image>()??r.gameObject.AddComponent<Image>();shade.color=new Color(.176f,.125f,.098f,.72f);shade.raycastTarget=true;return r;}
    public static void Water(WaterTutorialUI water,Sprite animal=null)
    {
        var root=water.panel?(RectTransform)water.panel.transform:Root(water.transform,"WaterTutorial");water.panel=root.gameObject;var shade=root.GetComponent<Image>()??root.gameObject.AddComponent<Image>();shade.color=new Color(.176f,.125f,.098f,.72f);shade.raycastTarget=true;W.HideChildren(root);var page=W.Page(root);page.gameObject.SetActive(true);W.Frame(page,"Frame",205,168,1190,570);W.Header(page,"WATER TILES",530,37);
        W.Fill(page,"Category",681,203,238,31,"#d5e8df",15);W.Label(page,"CategoryLabel","NEW MECHANIC",681,203,238,31,17,true,false,"#527a72");W.Baseline(page,"Intro","Water takes two matches to clear.",300,272,1000,28,true);
        if(!animal)animal=W.Sprite("Dog");
        for(int k=0;k<2;k++){
            float y=294+k*170;var row=W.Fill(page,"Step"+k,261,y,1078,150,k==0?"#f2efe1":"#faf0d9",24).transform;
            W.Fill(row,"NumberDisc",23,26,46,46,k==0?"#7faeaa":"#b68a50",23);W.Label(row,"Number",(k+1).ToString(),23,26,46,46,26,true,true);
            W.Baseline(row,"Title",k==0?"BREAK THE WATER":"MATCH ONCE MORE",90,42,480,25);
            W.Baseline(row,"Line1",k==0?"Match with the same normal animal.":"The uncovered animal stays.",90,82,480,22,false,false,"#855d3a");W.Baseline(row,"Line2",k==0?"Only the normal animal clears.":"Match it again to clear the pair.",90,113,480,22,false,false,"#855d3a");
            var first=Tile(row,"First",594,23,animal,k==0);var second=Tile(row,"Second",739,23,animal,false);
            W.Label(row,"Plus","+",687,28,50,70,35,true,false,"#9a723f");if(row.Find("Arrow"))row.Find("Arrow").gameObject.SetActive(false);W.Art(row,"ArrowArt","Arrow",849,45,48,44);
            if(k==0){water.waterAnimal=first;water.normalAnimal=second;water.uncoveredAnimal=Tile(row,"Result",924,23,animal,false);}
            else{W.Fill(row,"CheckDisc",929,28,78,78,"#dcebd9",39);if(row.Find("Check"))row.Find("Check").gameObject.SetActive(false);W.Art(row,"CheckArt","Check",929,28,78,78);}
            W.Baseline(row,"BeforeLabel",k==0?"WATER":"UNCOVERED",567,135,142,14,true,false,"#71918a");W.Baseline(row,"NormalLabel","NORMAL",712,135,142,14,true,false,"#9b7953");W.Baseline(row,"ResultLabel",k==0?"UNCOVERED":"PAIR CLEARED",897,135,142,14,true,false,"#71918a");
        }
        W.Baseline(page,"Note","Use the same animal kind for both matches.",350,648,900,21,true,false,"#8d6844");W.Art(page,"Timer","Timer",647,663,26,26);W.Baseline(page,"Paused","Timer paused while you learn",686,684,400,20,false,false,"#8b704f");W.Button(page,"Continue","GOT IT!",625,700,350,water.Dismiss,true,36);root.gameObject.SetActive(false);
    }
    static Image Tile(Transform p,string n,float x,float y,Sprite animal,bool wet)
    {var bg=W.Fill(p,n,x,y,88,88,"#fff4d9",19).transform;var i=W.Art(bg,"Animal","Dog",6,6,76,76);i.sprite=animal;if(wet){var overlay=W.Art(bg,"Water","Water",-5,-5,98,98);overlay.color=new Color(1,1,1,.57f);}return i;}
    public static GameObject Goals(ProgressUI progress)
    {
        var r=Root(progress.transform,"MedalGoalsPopup");W.HideChildren(r);var page=W.Page(r);page.gameObject.SetActive(true);W.Frame(page,"Frame",275,168,1050,570);W.Header(page,"COFFEE MEDAL GOALS",540,30);W.Fill(page,"LevelPill",734,203,132,31,"#ead7ae",15);W.Label(page,"Level","LEVEL 1",734,203,132,31,18,true);W.Baseline(page,"Intro","Brew your way to gold.",350,272,900,29,true);
        string[] tiers={"Bronze","Silver","Gold"},headings={"A GOOD START","FRESH & ON TIME","THE PERFECT BREW"},colors={"#93603b","#697f7b","#a0742e"};
        for(int k=0;k<3;k++){
            float y=298+k*104,h=k==2?134:90;var row=W.Fill(page,tiers[k],330,y,940,h,k==0?"#f7e5d0":k==1?"#ecebe4":"#fff0bd",22).transform;W.Art(row,"Medal",tiers[k],14,(h-86)/2,86,86);W.Baseline(row,"Title",tiers[k].ToUpperInvariant()+" · "+headings[k],127,32,660,22,false,false,colors[k]);
            W.Baseline(row,"Condition",k==0?"Clear the board.":k==1?"Clear the board with at least 00:54 left.":"Meet the time goal above, AND\nreach combo x3 within 8 turns.",127,64,650,23).rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,k==2?69:33);
            for(int i=0;i<=k;i++)W.Art(row,"Reward"+i,tiers[k],891-k*44+i*44,(h-47)/2-9,43,47);W.Baseline(row,"Count",(k+1)+(k==0?" MEDAL":" MEDALS"),820-k*22,(h+47)/2+8,150,13,true,false,colors[k]);
        }
        W.Art(page,"Timer","Timer",452,664,25,25);W.Baseline(page,"Paused","Timer paused",489,684,160,19,false,false,"#8b704f");W.Baseline(page,"Help","Tap HELP during play to see these goals again.",670,684,560,19,false,false,"#8b704f");W.Button(page,"Continue","LET'S PLAY!",625,700,350,null,true,33);r.gameObject.SetActive(false);return r.gameObject;
    }
    public static void UpdateGoals(GameObject panel,GameManager game,int level)
    {var p=panel.transform.Find("ReviewedPage");p.Find("Level").GetComponent<TextMeshProUGUI>().text="LEVEL "+level;p.Find("Silver/Condition").GetComponent<TextMeshProUGUI>().text="Clear the board with at least "+ProgressUI.Clock(game.TimeLimit*game.Challenge.timeRemainingFraction)+" left.";string goal=game.ActiveGoal==StarGoal.Water?"Break all water covers":game.ActiveGoal==StarGoal.Stone?"Break all stone covers":game.ActiveGoal==StarGoal.WaterAndStone?"Break all water and stone covers":"Reach combo x"+game.Challenge.comboTarget;p.Find("Gold/Condition").GetComponent<TextMeshProUGUI>().text="Meet the time goal above, AND\n"+goal+" within "+game.Challenge.turnLimit+" turns.";}
}
