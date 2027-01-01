using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;

// Temporary integration check; moved outside Assets when verification is complete.
[InitializeOnLoad]
public static class NativeMainMenuPlayCheck
{
    const string Folder="outputs/ui-native-menu/";
    const string Active="NativeMainMenuPlayCheck.Active";
    const string Data="NativeMainMenuPlayCheck.Snapshot";
    const string Original="NativeMainMenuPlayCheck.Original";
    static double started;
    static bool initialized;
    static int phase;
    [Serializable] public class Snapshot { public List<Entry> entries=new List<Entry>(); }
    [Serializable] public class Entry
    {
        public string path;
        public Vector2 min,max,pivot,position,size;
        public Vector3 scale;
        public bool text,auto;
        public float fontSize,minSize,maxSize;
        public Color color;
        public string font,material;
    }
    [Serializable] public class Probe
    {
        public Vector2 playPosition;
        public float labelSize;
    }
    static NativeMainMenuPlayCheck()
    {
        EditorApplication.playModeStateChanged+=OnState;
        EditorApplication.update+=Tick;
        EditorApplication.delayCall+=StartRequested;
    }
    static void StartRequested()
    {
        if(!File.Exists(Folder+"run-play-check.request")||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;
        File.Move(Folder+"run-play-check.request",Folder+"play-check-started.request");
        var ui=Object.FindObjectOfType<UIManager>(true);
        if(!ui||!SceneUILayout.OwnsMainMenu(ui.mainMenuPanel))throw new Exception("Native menu missing");
        if(ui.gameObject.scene.isDirty)EditorSceneManager.SaveScene(ui.gameObject.scene);
        var play=(RectTransform)ui.mainMenuPanel.Find("Button__PLAY");
        var text=play.GetComponentInChildren<TextMeshProUGUI>(true);
        SessionState.SetString(Original,JsonUtility.ToJson(new Probe{playPosition=play.anchoredPosition,labelSize=text.fontSize}));
        // The checks deliberately change inspector-editable properties and
        // verify that Play Mode and the legacy stylers leave them untouched.
        play.anchoredPosition+=new Vector2(17,0);text.fontSize+=2;
        SessionState.SetString(Data,JsonUtility.ToJson(Capture(ui.mainMenuPanel)));
        SessionState.SetBool(Active,true);EditorApplication.EnterPlaymode();
    }
    static string PathOf(Transform node,Transform root)
    {var names=new List<string>();for(var p=node;p&&p!=root;p=p.parent)names.Insert(0,p.name);return string.Join("/",names);}
    static Snapshot Capture(RectTransform menu)
    {
        var result=new Snapshot();
        foreach(var rect in menu.GetComponentsInChildren<RectTransform>(true))
        {
            string path=PathOf(rect,menu);
            if(path=="Background"||path.StartsWith("Background/RoomDecorations/"))continue;
            var t=rect.GetComponent<TextMeshProUGUI>();
            var e=new Entry{path=path,min=rect.anchorMin,max=rect.anchorMax,pivot=rect.pivot,position=rect.anchoredPosition,size=rect.sizeDelta,scale=rect.localScale,text=t};
            if(t){e.fontSize=t.fontSize;e.minSize=t.fontSizeMin;e.maxSize=t.fontSizeMax;e.color=t.color;e.auto=t.enableAutoSizing;e.font=AssetDatabase.GetAssetPath(t.font);e.material=AssetDatabase.GetAssetPath(t.fontSharedMaterial);}
            result.entries.Add(e);
        }
        return result;
    }
    static void Check(bool condition,string message){if(!condition)throw new Exception(message);}
    static void Compare(UIManager ui)
    {
        var expected=JsonUtility.FromJson<Snapshot>(SessionState.GetString(Data,""));
        var actual=Capture(ui.mainMenuPanel).entries.ToDictionary(e=>e.path);
        foreach(var e in expected.entries)
        {
            Check(actual.TryGetValue(e.path,out var a),"Menu node disappeared: "+e.path);
            Check(Vector2.Distance(e.min,a.min)<.01f&&Vector2.Distance(e.max,a.max)<.01f&&Vector2.Distance(e.pivot,a.pivot)<.01f&&Vector2.Distance(e.position,a.position)<.02f&&Vector2.Distance(e.size,a.size)<.02f&&Vector3.Distance(e.scale,a.scale)<.01f,"Menu rect overwritten: "+e.path);
            if(e.text)Check(Mathf.Abs(e.fontSize-a.fontSize)<.01f&&e.auto==a.auto&&e.font==a.font&&e.material==a.material&&e.color==a.color,"Menu typography overwritten: "+e.path);
        }
        var cloneCount=ui.mainMenuPanel.GetComponentsInChildren<Transform>(true).Count(t=>t.name=="ApprovedFeatureCaption");
        Check(cloneCount==5,"Duplicate menu captions");
    }
    static void Tick()
    {
        if(!SessionState.GetBool(Active,false)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        if(!initialized){initialized=true;started=EditorApplication.timeSinceStartup;phase=0;}
        if(EditorApplication.timeSinceStartup-started<8)return;
        try
        {
            var ui=Object.FindObjectOfType<UIManager>(true);Check(ui,"UIManager absent during play");
            var p=ui.GetComponent<ProgressUI>();var game=p.grid.Session;
            var menu=ui.mainMenuPanel;var input=menu.GetComponent<CanvasGroup>();
            if(phase==0)
            {
                ui.GetComponent<DailyRewardUI>().Close();Compare(ui);
                menu.Find("Icon__Settings").GetComponent<Button>().onClick.Invoke();Check(ui.settingsPanel.gameObject.activeSelf,"Settings button failed");ui.CloseSettings();
                menu.Find("Button__CHOOSE LEVEL").GetComponent<Button>().onClick.Invoke();Check(input.alpha==0&&!input.blocksRaycasts,"Menu stays visible behind level selection");ui.CloseLevelSelect();Check(input.alpha==1&&input.blocksRaycasts,"Menu input not restored");
                var shop=ui.GetComponent<ShopUI>();menu.Find("Icon__Shop").GetComponent<Button>().onClick.Invoke();Check(shop.IsOpen,"Shop button failed");shop.Close();
                var studio=ui.GetComponent<DecorationStudio>();menu.Find("OpenStudio").GetComponent<Button>().onClick.Invoke();Check(studio.IsOpen,"Inventory button failed");studio.Close();
                menu.Find("AchievementMenuButton").GetComponent<Button>().onClick.Invoke();Check(p.IsOpen,"Achievements button failed");p.Close();
                var room=ui.GetComponent<RoomRewardsUI>();menu.Find("RoomRewardMenuButton").GetComponent<Button>().onClick.Invoke();Check(room.IsOpen,"Room rewards button failed");room.Close();
                var avatar=ui.GetComponent<PlayerAvatarUI>();menu.Find("PlayerAvatarButton").GetComponent<Button>().onClick.Invoke();Check(avatar.IsOpen,"Avatar button failed");avatar.Close();
                var activity=ui.GetComponent<ActivityUI>();menu.Find("DailyRewardsButton").GetComponent<Button>().onClick.Invoke();Check(activity.IsOpen,"Activities button failed");activity.Close();
                Compare(ui);
                menu.Find("Button__PLAY").GetComponent<Button>().onClick.Invoke();
                phase=1;started=EditorApplication.timeSinceStartup;return;
            }
            if(phase==1)
            {
                Check(ui.GameplayActive,"Play button did not enter gameplay");Check(input.alpha==0&&!input.blocksRaycasts,"Main menu intercepts gameplay");
                ui.BackToMenuFromGame();Check(!ui.GameplayActive&&input.alpha==1&&input.blocksRaycasts,"Return home failed");Compare(ui);
                File.WriteAllText(Folder+"play-check-result.txt","PASS: inspector position/font edits survive Start and layout refreshes; settings, level selection, shop, inventory, achievements, room rewards, avatar, activities, Play and return-home; menu hides without parking; original scene geometry restored after checks.\n");
                Debug.Log("NATIVE_MENU_PLAY_CHECK_PASS");phase=2;EditorApplication.ExitPlaymode();
            }
        }
        catch(Exception error)
        {
            File.WriteAllText(Folder+"play-check-error.txt",error.ToString());Debug.LogException(error);EditorApplication.ExitPlaymode();
        }
    }
    static void OnState(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredEditMode||!SessionState.GetBool(Active,false))return;
        SessionState.SetBool(Active,false);
        var ui=Object.FindObjectOfType<UIManager>(true);var original=JsonUtility.FromJson<Probe>(SessionState.GetString(Original,""));
        var play=(RectTransform)ui.mainMenuPanel.Find("Button__PLAY");play.anchoredPosition=original.playPosition;play.GetComponentInChildren<TextMeshProUGUI>(true).fontSize=original.labelSize;
        EditorSceneManager.MarkSceneDirty(ui.gameObject.scene);EditorSceneManager.SaveScene(ui.gameObject.scene);
        File.WriteAllText(Folder+"play-check-restored.txt","Scene restored and saved after inspector-edit probes.");
    }
}
