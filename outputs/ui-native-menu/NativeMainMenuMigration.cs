using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// One-time migration/verification. This script is moved outside Assets after use.
public static class NativeMainMenuMigration
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string Output = "outputs/ui-native-menu";
    static readonly string[] Buttons = {"Button__PLAY", "Button__CHOOSE LEVEL", "Icon__Settings", "Icon__Shop", "OpenStudio", "DailyRewardsButton", "AchievementMenuButton", "RoomRewardMenuButton", "PlayerAvatarButton", "LeaderboardButton"};

    [InitializeOnLoadMethod]
    static void RunRequestedMigration()
    {
        EditorApplication.delayCall += () =>
        {
            const string request=Output+"/run-migration.request";
            if(!File.Exists(request)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;
            File.Move(request,Output+"/migration-started.request");
            var current=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(ScenePath);
            if(current.isLoaded && current.isDirty && !EditorSceneManager.SaveScene(current))
                throw new Exception("Cannot save current changes before migration");
            File.Copy(ScenePath,Output+"/before/SampleScene.saved-before-migration.unity",true);
            BakeAndVerify();
        };
    }

    [MenuItem("Tools/Animal Match/Convert Main Menu to Native UI")]
    public static void BakeAndVerify()
    {
        try
        {
            Directory.CreateDirectory(Output);
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var ui = Object.FindObjectOfType<UIManager>(true);
            if (!ui) throw new Exception("UIManager missing");
            var menu = ui.mainMenuPanel;
            var layout = ui.GetComponent<SceneUILayout>();
            if (!layout || layout.authoredMainMenu) throw new Exception("Menu is missing metadata or is already migrated");
            var scaler = ui.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920,1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            layout.authoredMainMenu = menu;
            menu.SetParent(ui.transform,false);
            menu.SetAsFirstSibling();
            menu.anchorMin = Vector2.zero; menu.anchorMax = Vector2.one;
            menu.pivot = new Vector2(.5f,.5f); menu.offsetMin = menu.offsetMax = Vector2.zero;
            menu.localScale = Vector3.one;
            var group = menu.GetComponent<CanvasGroup>() ?? menu.gameObject.AddComponent<CanvasGroup>();
            group.alpha=1; group.interactable=group.blocksRaycasts=true;

            // Preserve the reference composition at 16:9 and let native anchors
            // distribute navigation when the reference canvas expands.
            var left = new HashSet<string> {"PlayerAvatarButton","PlayerProfileCaption","AchievementMenuButton","RoomRewardMenuButton","LeaderboardButton","CareerStarSummary"};
            var right = new HashSet<string> {"Icon__Settings","Icon__Shop","Text__SHOP","OpenStudio","DailyRewardsButton","ApprovedCurrency","ApprovedCoin","ApprovedCoinValue","Plate__Status","Icon__Coin","Text__275"};
            foreach (RectTransform rect in menu)
            {
                if (rect.name == "Background") continue;
                var old = rect.anchoredPosition;
                float x = left.Contains(rect.name) ? 0 : right.Contains(rect.name) ? 1 : .5f;
                float y = .5f;
                if (left.Contains(rect.name) || right.Contains(rect.name))
                    y = -old.y < 250 ? 1 : -old.y < 535 ? .75f : -old.y < 735 ? .5f : .25f;
                rect.anchorMin = rect.anchorMax = new Vector2(x,y);
                rect.anchoredPosition = old + new Vector2(-1920*x,1080*(1-y));
            }
            var background=(RectTransform)menu.Find("Background");
            background.anchorMin=background.anchorMax=background.pivot=new Vector2(.5f,.5f);
            background.anchoredPosition=Vector2.zero;background.sizeDelta=new Vector2(1920,1080);
            background.GetComponent<Image>().preserveAspect=true;
            var fit=background.GetComponent<AspectRatioFitter>() ?? background.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectRatio=16f/9;fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;
            Attach(menu,"Text__SHOP","Icon__Shop",new Vector2(-30,-160));
            Attach(menu,"PlayerProfileCaption","PlayerAvatarButton",new Vector2(-17,-168));
            Attach(menu,"CareerStarSummary","AchievementMenuButton",new Vector2(-75,-199.8f));
            Attach(menu,"ApprovedCoin","ApprovedCurrency",new Vector2(-17,5));
            Attach(menu,"ApprovedCoinValue","ApprovedCurrency",new Vector2(76.8f,-9.6f));

            foreach(var png in menu.GetComponentsInChildren<PngTextView>(true))
            {
                png.enabled=false;
                if(png.source)png.source.enabled=true;
                if(png.wordImage)png.wordImage.gameObject.SetActive(false);
                if(png.dynamicText)png.dynamicText.gameObject.SetActive(false);
            }
            foreach(var label in menu.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                label.raycastTarget=false;
                label.enableAutoSizing=false;
                label.UpdateMeshPadding();
            }
            Bind(menu,"Button__PLAY",ui.PlayLatestLevel);
            Bind(menu,"Button__CHOOSE LEVEL",ui.OpenLevelSelect);
            Bind(menu,"Icon__Settings",ui.OpenSettings);
            Bind(menu,"Icon__Shop",ui.GetComponent<ShopUI>().Open);
            Bind(menu,"OpenStudio",ui.GetComponent<DecorationStudio>().Open);
            Bind(menu,"DailyRewardsButton",ui.GetComponent<ActivityUI>().Open);
            Bind(menu,"AchievementMenuButton",ui.GetComponent<ProgressUI>().Open);
            Bind(menu,"RoomRewardMenuButton",ui.GetComponent<RoomRewardsUI>().Open);
            Bind(menu,"PlayerAvatarButton",ui.GetComponent<PlayerAvatarUI>().Open);
            Bind(menu,"LeaderboardButton",ui.GetComponent<LeaderboardUI>().Open);
            Canvas.ForceUpdateCanvases();
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new Exception("Scene save failed");
            EditorSceneManager.OpenScene(ScenePath);
            ui=Object.FindObjectOfType<UIManager>(true);
            if(ui.GetComponent<SceneUILayout>().authoredMainMenu!=ui.mainMenuPanel)throw new Exception("Authored menu did not survive save/reopen");
            VerifyRatios(ui);
            File.WriteAllText(Output+"/migration-result.txt","PASS: scene saved and reopened; native Canvas Scaler/anchors; 10 persistent menu button actions; 16:9, 4:3 and 21:9 geometry and captures.\n");
            Debug.Log("NATIVE_MENU_MIGRATION_PASS");
            if(Application.isBatchMode)EditorApplication.Exit(0);
        }
        catch(Exception error)
        {
            Debug.LogException(error);File.WriteAllText(Output+"/migration-error.txt",error.ToString());
            if(Application.isBatchMode)EditorApplication.Exit(1);else throw;
        }
    }

    static void Attach(RectTransform menu,string child,string parent,Vector2 position)
    {
        var node=(RectTransform)menu.Find(child);var host=menu.Find(parent);
        if(!node||!host)throw new Exception("Missing menu node "+child);
        node.SetParent(host,false);node.anchorMin=node.anchorMax=node.pivot=new Vector2(0,1);node.anchoredPosition=position;
    }
    static void Bind(RectTransform menu,string name,UnityAction action)
    {
        var button=menu.Find(name).GetComponent<Button>();
        button.onClick=new Button.ButtonClickedEvent();
        UnityEventTools.AddPersistentListener(button.onClick,action);
        EditorUtility.SetDirty(button);
    }
    static void Check(bool condition,string message){if(!condition)throw new Exception(message);}

    public static void VerifyRatios(UIManager ui)
    {
        foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1440,1080),new Vector2Int(2520,1080)})
        {
            float scale=Mathf.Min(size.x/1920f,size.y/1080f);
            Vector2 logical=new Vector2(size.x/scale,size.y/scale);
            var root=new GameObject("Native menu validation",typeof(RectTransform),typeof(Canvas));
            var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.WorldSpace;
            var rect=(RectTransform)root.transform;rect.sizeDelta=logical;
            var copy=Object.Instantiate(ui.mainMenuPanel,rect,false);copy.anchoredPosition=Vector2.zero;
            foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(copy);
            var cameraObject=new GameObject("Native menu capture",typeof(Camera));
            var camera=cameraObject.GetComponent<Camera>();camera.orthographic=true;camera.orthographicSize=logical.y/2;
            camera.transform.position=new Vector3(0,0,-100);camera.nearClipPlane=.1f;camera.farClipPlane=200;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.19f,.30f,.46f);camera.cullingMask=1<<31;
            var target=new RenderTexture(size.x,size.y,24);camera.targetTexture=target;canvas.worldCamera=camera;
            Canvas.ForceUpdateCanvases();
            var report=new List<string>();
            foreach(var name in Buttons)
            {
                var button=copy.Find(name).GetComponent<Button>();
                Check(button.onClick.GetPersistentEventCount()==1,"Missing serialized click: "+name);
                var corners=new Vector3[4];((RectTransform)button.transform).GetWorldCorners(corners);
                foreach(var p in corners)Check(Mathf.Abs(p.x)<=logical.x/2+.5f&&Mathf.Abs(p.y)<=logical.y/2+.5f,size+": off-screen "+name);
                report.Add(name+" "+corners[0]+" "+corners[2]);
            }
            var bg=(RectTransform)copy.Find("Background");
            Check(Mathf.Abs(bg.rect.width/bg.rect.height-16f/9)<.01f,"Background aspect changed");
            // Centre action and side navigation must not overlap even on 4:3.
            var play=(RectTransform)copy.Find("Button__PLAY");
            var left=(RectTransform)copy.Find("RoomRewardMenuButton");
            var right=(RectTransform)copy.Find("OpenStudio");
            Check(play.position.x>left.position.x+left.rect.width&&play.position.x+play.rect.width<right.position.x,"Navigation overlaps Play");
            camera.Render();RenderTexture.active=target;
            var image=new Texture2D(size.x,size.y,TextureFormat.RGBA32,false);image.ReadPixels(new Rect(0,0,size.x,size.y),0,0);image.Apply();
            File.WriteAllBytes(Output+"/menu-"+size.x+"x"+size.y+".png",image.EncodeToPNG());
            File.WriteAllLines(Output+"/layout-"+size.x+"x"+size.y+".txt",report);
            RenderTexture.active=null;camera.targetTexture=null;target.Release();
            Object.DestroyImmediate(image);Object.DestroyImmediate(target);Object.DestroyImmediate(cameraObject);Object.DestroyImmediate(root);
        }
    }
}
