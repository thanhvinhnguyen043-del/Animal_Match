using UnityEditor;
using UnityEngine;
using System.IO;

public class InventoryAdminWindow : EditorWindow
{
    [SerializeField] private int coinAmount=1000;
    [SerializeField] private int hintAmount=10;
    [SerializeField] private int shuffleAmount=10;
    private string lastAction;
    private Vector2 scroll;

    [InitializeOnLoadMethod]
    private static void ProcessPendingBackgroundReset()
    {
        EditorApplication.delayCall+=()=>
        {
            string request=Path.GetFullPath(Path.Combine(Application.dataPath,"../Logs/ResetPurchasedBackgrounds.request"));
            if(!File.Exists(request)) return;
            var inventory=EconomyStore.AdminResetBackgrounds();
            File.Delete(request);
            File.WriteAllText(Path.ChangeExtension(request,"done"),JsonUtility.ToJson(inventory,true));
            Debug.Log("Purchased backgrounds reset for demo. Coins, boosters and level progress preserved.");
        };
    }

    [MenuItem("Tools/Inventory Admin")]
    public static void Open()
    {
        var window=GetWindow<InventoryAdminWindow>("Inventory Admin");
        window.minSize=new Vector2(440,550);
    }

    private void OnEnable() { minSize=new Vector2(440,550);EconomyStore.InventoryChanged+=Repaint; }
    private void OnDisable() { EconomyStore.InventoryChanged-=Repaint; }
    private void OnInspectorUpdate() { Repaint(); }

    private void OnGUI()
    {
        scroll=EditorGUILayout.BeginScrollView(scroll);
        try{DrawGUI();}finally{EditorGUILayout.EndScrollView();}
    }
    private void DrawGUI()
    {
        EditorGUILayout.Space(12);
        EditorGUILayout.LabelField("Inventory Admin",EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Edit this computer's saved inventory. Changes are saved immediately and remain after stopping Play mode. This tool is only available in the Unity Editor.",MessageType.Info);
        bool busy=EditorApplication.isCompiling || EditorApplication.isUpdating ||
            (EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying);
        using(new EditorGUI.DisabledScope(busy))
        {
            if(busy)
            {
                EditorGUILayout.LabelField("Waiting for the Editor...");
                return;
            }
            var inventory=EconomyStore.Inventory;
            EditorGUILayout.Space(8);
            DrawResource("Coins",inventory.coins,ref coinAmount,0);
            DrawResource("Hint",inventory.hints,ref hintAmount,1);
            DrawResource("Shuffle",inventory.shuffles,ref shuffleAmount,2);
            EditorGUILayout.Space(10);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField("Level testing", EditorStyles.boldLabel);
                EditorGUILayout.HelpBox("Mở toàn bộ màn để chơi thử trong Unity Editor. Tắt để quay lại mốc mở khoá thật. Các màn thắng khi thử vẫn lưu kết quả bình thường. Chế độ này không đi vào bản build.", MessageType.Info);
                bool unlockAll = LevelProgress.UnlockAllForTesting;
                EditorGUI.BeginChangeCheck();
                unlockAll = EditorGUILayout.ToggleLeft("Mở toàn bộ level để chơi thử", unlockAll);
                if (EditorGUI.EndChangeCheck())
                {
                    LevelProgress.UnlockAllForTesting = unlockAll;
                    if (EditorApplication.isPlaying)
                        foreach (var selection in Object.FindObjectsOfType<LevelSelectionUI>(true))
                            selection.Refresh();
                    lastAction = unlockAll ? "Đã mở toàn bộ màn. Vào CHOOSE LEVEL để chọn màn bất kỳ." :
                        "Đã tắt mở toàn bộ màn. Danh sách dùng tiến trình mở khoá thật.";
                }
            }
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("New game reset",EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Reset coins, boosters, ALL purchases, room layouts, characters, fashion, claimed rewards, achievements, level progress and tutorials. Audio settings are kept. This affects local game data only.",MessageType.Warning);
            bool cannotReset=EditorApplication.isPlayingOrWillChangePlaymode || OnlineLeaderboard.Instance.IsUploading;
            if(cannotReset)EditorGUILayout.HelpBox("Stop Play Mode and wait for score synchronization to finish before resetting.",MessageType.Info);
            using(new EditorGUI.DisabledScope(cannotReset))
            {
                if(GUILayout.Button("Reset ALL local game data",GUILayout.Height(32)) &&
                    EditorUtility.DisplayDialog("Reset to a new game?","This removes all local purchases, progress and claimed rewards. The game will start again at Level 1 with its default inventory. This cannot be undone.","Reset all game data","Cancel"))
                {
                    EconomyStore.AdminResetAllProgress();
                    lastAction="Reset complete. All purchases and progress cleared. Level 1 and default inventory restored. Press Play to start fresh.";
                    Repaint();
                }
            }
        }
        EditorGUILayout.Space(10);
        if(!string.IsNullOrEmpty(lastAction)) EditorGUILayout.HelpBox(lastAction,MessageType.None);
    }

    private void DrawResource(string label,int current,ref int amount,int resource)
    {
        using(new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            EditorGUILayout.LabelField(label+"  ·  Owned: "+current,EditorStyles.boldLabel);
            using(new EditorGUILayout.HorizontalScope())
            {
                amount=Mathf.Max(0,EditorGUILayout.IntField("Amount",amount));
                using(new EditorGUI.DisabledScope(amount==0))
                {
                    if(GUILayout.Button("Add",GUILayout.Width(65))) Adjust(label,current,amount,resource);
                    if(GUILayout.Button("Remove",GUILayout.Width(65))) Adjust(label,current,-amount,resource);
                }
            }
        }
    }

    private void Adjust(string label,int before,int delta,int resource)
    {
        var inventory=EconomyStore.AdminAdjustInventory(resource==0 ? delta : 0,
            resource==1 ? delta : 0,resource==2 ? delta : 0);
        int after=resource==0 ? inventory.coins : resource==1 ? inventory.hints : inventory.shuffles;
        lastAction=label+": "+before+" → "+after+". Saved.";
        Repaint();
    }
}
