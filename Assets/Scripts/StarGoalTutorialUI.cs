using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(250)]
public sealed class StarGoalTutorialUI : MonoBehaviour
{
    private ProgressUI progress;
    private WaterTutorialUI mechanic;
    private GameManager game;
    private GameObject panel;
    private TextMeshProUGUI description;
    private Coroutine pending;
    private float previousScale=1;
    public bool IsOpen=>panel && panel.activeSelf;
    private void Start()
    {
        progress=GetComponent<ProgressUI>();mechanic=GetComponent<WaterTutorialUI>();game=progress.grid.Session;
        Build();game.LevelStarted+=Queue;game.StateChanged+=StateChanged;
        if(game.State==GameState.Playing || mechanic && mechanic.IsOpen) Queue();
    }
    private void Build()
    {
        panel=ReviewedMechanicUI.Goals(progress);
        panel.transform.Find("ReviewedPage/Continue").GetComponent<Button>().onClick.AddListener(Dismiss);
        PrepareSceneView().onClick.AddListener(Open);
    }
    public Button PrepareSceneView()
    {
        progress=GetComponent<ProgressUI>();mechanic=GetComponent<WaterTutorialUI>();
        var existing=progress.ui.gameplayPanel.Find("StarGoalHelp");
        if(existing) return existing.GetComponent<Button>();
        var help=new GameObject("StarGoalHelp",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image),typeof(Button));help.transform.SetParent(progress.ui.gameplayPanel,false);
        GameplayHudStyle.Place(help.GetComponent<RectTransform>(),1740,300,90,90);
        help.GetComponent<Image>().sprite=mechanic.panel.transform.Find("Popup/GotItButton").GetComponent<Image>().sprite;
        Label(help.transform,"Label","?",0,5,90,75,52,true);
        return help.GetComponent<Button>();
    }

    private TextMeshProUGUI Label(Transform parent,string name,string value,float x,float y,float w,float h,float size,bool heading)
    {
        var text=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();text.transform.SetParent(parent,false);
        GameplayHudStyle.Place(text.rectTransform,x,y,w,h);text.font=GameTypography.Current.font;
        text.fontSharedMaterial=heading ? mechanic.panel.transform.Find("Popup/Title").GetComponent<TextMeshProUGUI>().fontSharedMaterial : progress.timeGoal.fontSharedMaterial;
        text.color=heading ? new Color(1,.99f,.92f) : new Color(.32f,.16f,.08f);text.text=value;text.fontSize=text.fontSizeMax=size;text.fontSizeMin=size-3;
        text.enableAutoSizing=true;text.enableWordWrapping=true;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;return text;
    }
    private void Queue()
    {
        if(pending!=null) StopCoroutine(pending);if(IsOpen) Hide();pending=StartCoroutine(AfterMechanic());
    }
    private IEnumerator AfterMechanic()
    {
        yield return null;
        var loading=GetComponent<LoadingUI>();
        var spotlight=GetComponent<MechanicSpotlightUI>();
        while((mechanic && mechanic.IsOpen) || (loading && loading.IsBusy) ||
              (spotlight && spotlight.IsRunning)) yield return null;
        pending=null;if(game.State==GameState.Playing && progress.grid.levelIndex!=3) Open();
    }
    public void Open()
    {
        if(IsOpen || game.State!=GameState.Playing || mechanic && mechanic.IsOpen || game.IsResolvingMatch) return;
        var challenge=game.Challenge;string goal;
        switch(game.ActiveGoal)
        {
            case StarGoal.Water:goal="Break all water covers";break;
            case StarGoal.Stone:goal="Break all stone covers";break;
            case StarGoal.WaterAndStone:goal="Break all water and stone covers";break;
            default:goal="Reach combo x"+challenge.comboTarget;break;
        }
        ReviewedMechanicUI.UpdateGoals(panel,game,progress.grid.levelIndex+1);
        previousScale=Time.timeScale;game.Pause();Time.timeScale=0;panel.SetActive(true);panel.transform.SetAsLastSibling();
    }
    public void Dismiss() {if(!IsOpen) return;Hide();if(game.State==GameState.Paused) game.Resume();}
    private void Hide() {panel.SetActive(false);Time.timeScale=previousScale;}
    private void StateChanged(GameState state) {if(IsOpen && state!=GameState.Paused) Hide();if(state==GameState.Menu || state==GameState.LevelSelect) {if(pending!=null) StopCoroutine(pending);pending=null;}}
    private void OnDestroy() {if(game) {game.LevelStarted-=Queue;game.StateChanged-=StateChanged;}if(IsOpen) Time.timeScale=previousScale;}
}
