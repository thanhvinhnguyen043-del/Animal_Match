using System.Collections;
using TMPro;
using UnityEngine;

[DefaultExecutionOrder(11000)]
public sealed class LegacyUIReadability : MonoBehaviour
{
    GameManager game;Coroutine pending;
    static readonly string[] UpdatedRoots={"ActivityHub","OnlineLeaderboard","WaterTutorial","MedalGoalsPopup","StartupLoading","PlayLoading"};
    public static bool IsLegacy(Transform t)
    {if(SceneUILayout.OwnsMainMenu(t)||ReviewedCafeWidgets.Owns(t))return false;for(var p=t;p;p=p.parent){foreach(var n in UpdatedRoots)if(p.name==n)return false;if(p.name=="PngCharacters"||p.name=="WordPng"||p.name=="DynamicText")return false;}return true;}
    public static float Size(float original)=>original<20?original+2:original<27?original+1.25f:original;
    public static void Apply(Transform root)
    {
        foreach(var t in root.GetComponentsInChildren<TextMeshProUGUI>(true)){
            if(!t.enabled||!t.gameObject.activeSelf||!IsLegacy(t.transform)||t.fontSharedMaterial&&t.fontSharedMaterial.name.StartsWith("Legacy"))continue;
            float original=t.fontSizeMax>0?t.fontSizeMax:t.fontSize;float minimum=t.enableAutoSizing?t.fontSizeMin:t.fontSize;
            bool light=t.color.r>.8f&&t.color.g>.7f;
            var mat=Resources.Load<Material>("ApprovedUI/Legacy"+(light?"CreamLettering":"CoffeeLettering"));if(mat)t.fontSharedMaterial=mat;
            float goal=Size(original/1.2f)*1.2f;t.fontSize=t.fontSizeMax=goal;t.fontSizeMin=minimum;t.enableAutoSizing=true;t.UpdateMeshPadding();
        }
    }
    void Start(){var progress=GetComponent<ProgressUI>();if(progress)game=progress.grid.Session;if(game)game.StateChanged+=Changed;Changed(game?game.State:GameState.Menu);}
    void Changed(GameState state){if(pending!=null)StopCoroutine(pending);pending=null;if(isActiveAndEnabled)pending=StartCoroutine(NextLayout());}
    IEnumerator NextLayout(){yield return null;yield return null;Apply(transform);pending=null;}
    void OnDestroy(){if(game)game.StateChanged-=Changed;}
}

