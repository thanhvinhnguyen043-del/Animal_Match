using UnityEngine;
using DG.Tweening;
using FMODUnity;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public enum GameScreen { Combined, MainMenu, Gameplay }

public class UIManager : MonoBehaviour
{
    [Header("Scene Navigation")]
    public GameScreen screen = GameScreen.Combined;
    public string mainMenuScene = "MainMenu";
    public string gameplayScene = "Gameplay";
    public LoadingUI loading;
    private bool changingScene;
    private GridManager grid;
    private GridManager Grid => grid ? grid : grid = FindObjectOfType<GridManager>();
    [Header("UI Panels")]
    public RectTransform mainMenuPanel;
    public RectTransform settingsPanel;
    public RectTransform levelSelectPanel;
    public RectTransform gameplayPanel;

    [Header("Settings")]
    public Button settingsRestartButton;
    public TextMeshProUGUI gameplayLevelText;
    private bool gameplayActive;
    private CanvasGroup gameplayVisibility;
    private CanvasGroup mainMenuVisibility;
    public bool GameplayActive => gameplayActive;
    private bool settingsOpen;
    private float SettingsHiddenX => settingsPanel.rect.width + 200f;

    [Header("Audio")]
    public EventReference bgmMenu;
    public EventReference bgmGameplay;
    private FMOD.Studio.EventInstance currentBGM;

    void Start()
    {

        ShowMainMenu(true, Vector2.zero);
        settingsPanel.anchoredPosition = new Vector2(SettingsHiddenX, 0);
        settingsPanel.gameObject.SetActive(false);
        if (levelSelectPanel != null) levelSelectPanel.anchoredPosition = new Vector2(-1920, 0);

        if (gameplayPanel != null)
            gameplayPanel.anchoredPosition = screen == GameScreen.Gameplay ? Vector2.zero : new Vector2(0, 1080);

        gameplayActive = screen == GameScreen.Gameplay;
        SetGameplayVisible(gameplayActive);
        if (!gameplayActive) PlayMusic(bgmMenu);
    }

    private void SetGameplayVisible(bool visible)
    {
        if (!gameplayPanel) return;
        if (!gameplayVisibility)
        {
            gameplayVisibility = gameplayPanel.GetComponent<CanvasGroup>();
            if (!gameplayVisibility) gameplayVisibility = gameplayPanel.gameObject.AddComponent<CanvasGroup>();
        }
        // Parking a page outside the screen is not enough for taller boards.
        // Keep its objects initialized while hiding both visuals and input.
        gameplayVisibility.alpha = visible ? 1f : 0f;
        gameplayVisibility.interactable = visible;
        gameplayVisibility.blocksRaycasts = visible;
    }

    private void ShowMainMenu(bool visible, Vector2 legacyPosition)
    {
        if (!mainMenuPanel) return;
        if (!SceneUILayout.OwnsMainMenu(mainMenuPanel))
        {
            mainMenuPanel.anchoredPosition = legacyPosition;
            return;
        }
        if (!mainMenuVisibility) mainMenuVisibility = mainMenuPanel.GetComponent<CanvasGroup>();
        if (!mainMenuVisibility) return;
        mainMenuVisibility.alpha = visible ? 1 : 0;
        mainMenuVisibility.interactable = visible;
        mainMenuVisibility.blocksRaycasts = visible;
    }

    public void OpenSettings()
    {
        if (!settingsPanel.gameObject.activeSelf)
            settingsPanel.anchoredPosition = new Vector2(SettingsHiddenX, 0);
        settingsPanel.gameObject.SetActive(true);
        settingsOpen = true;
        if (settingsRestartButton != null)
        {
            settingsRestartButton.gameObject.SetActive(gameplayActive);
            settingsRestartButton.interactable = gameplayActive;
        }
        if (gameplayActive)
        {
            if (Grid) Grid.SetPaused(true);
            Time.timeScale = 0;
        }
        settingsPanel.SetAsLastSibling();
        settingsPanel.anchoredPosition = Vector2.zero;
        ApprovedCafeUI.Settings(GetComponent<ProgressUI>(),gameplayActive);
    }

    public void CloseSettings()
    {
        HideSettingsImmediately();
        if (Grid) Grid.SetPaused(false);
    }

    private void HideSettingsImmediately()
    {
        settingsOpen = false;
        Time.timeScale = 1;
        settingsPanel.anchoredPosition = new Vector2(SettingsHiddenX, 0);
        settingsPanel.gameObject.SetActive(false);
    }

    public void RestartFromSettings()
    {
        if (!gameplayActive) return;
        HideSettingsImmediately();
        if (Grid) Grid.RestartGame();
    }

    public void ReturnHomeFromSettings()
    {
        HideSettingsImmediately();
        if (gameplayActive) BackToMenuFromGame();
    }

    public void RefreshLevelLabel(int index)
    {
        if (gameplayLevelText != null) gameplayLevelText.text = "LEVEL " + (index + 1);
    }

    public void OpenLevelSelect()
    {
        var selection = levelSelectPanel.GetComponent<LevelSelectionUI>();
        if (selection != null) selection.Refresh();
        if (Grid) Grid.Session.ShowLevelSelect();
        ShowMainMenu(false, new Vector2(1920, 0));
        levelSelectPanel.anchoredPosition = Vector2.zero;
    }

    public void CloseLevelSelect()
    {
        if (Grid) Grid.Session.ShowMenu();
        levelSelectPanel.anchoredPosition = new Vector2(-1920, 0);
        ShowMainMenu(true, Vector2.zero);
    }

    public void PlayLatestLevel()
    {
        var database = Resources.Load<LevelDatabase>("LevelDatabase");
        if (database != null && database.levels != null)
            StartLevel(LevelProgress.Latest(database.levels.Count));
    }

    public void StartGameplay()
    {
        PlayLatestLevel();
    }

    private void EnterGameplayImmediately()
    {
        if (screen != GameScreen.Combined)
        {
            PlayLatestLevel();
            return;
        }
        HideSettingsImmediately();
        gameplayActive = true;
        SetGameplayVisible(true);

        Grid.RestartGame();

        levelSelectPanel.anchoredPosition = new Vector2(-1920, 0);
        ShowMainMenu(false, new Vector2(-1920, 0));

        gameplayPanel.anchoredPosition = Vector2.zero;

    }

    public void StartLevel(int index)
    {
        if(loading && loading.IsBusy) return;
        var database = Resources.Load<LevelDatabase>("LevelDatabase");
        if (database == null || database.levels == null || index < 0 || index >= database.levels.Count ||
            index > LevelProgress.HighestUnlocked(database.levels.Count) || database.levels[index] == null ||
            !database.levels[index].Validate(database.animalSprites.Length, out string error))
        {
            Debug.LogError("Level chua hop le. Kiem tra Tools > Level Database.");
            return;
        }
        if(loading && loading.isActiveAndEnabled) {loading.LoadLevel(index);return;}
        StartLevelImmediately(index);
    }

    internal void StartLevelImmediately(int index)
    {
        if (screen != GameScreen.Combined)
        {
            GameSession.SelectLevel(index);
            ChangeScene(gameplayScene);
            return;
        }
        if (Grid && Grid.SelectLevel(index)) EnterGameplayImmediately();
    }

    public void BackToMenuFromGame()
    {
        if (screen != GameScreen.Combined)
        {
            ChangeScene(mainMenuScene);
            return;
        }
        HideSettingsImmediately();
        gameplayActive = false;
        if (Grid) Grid.PauseGameplay();
        gameplayPanel.anchoredPosition = new Vector2(0, 1080);
        SetGameplayVisible(false);
        ShowMainMenu(true, Vector2.zero);
        PlayMusic(bgmMenu);
    }

    public void PlayGameplayMusic()
    {
        PlayMusic(bgmGameplay);
    }

    public void StopGameplayMusic() => StopMusic(FMOD.Studio.STOP_MODE.IMMEDIATE);

    private void StopMusic(FMOD.Studio.STOP_MODE mode)
    {
        if (!currentBGM.isValid()) return;
        currentBGM.stop(mode);
        currentBGM.release();
        currentBGM.clearHandle();
    }

    private void OnDestroy()
    {
        if (settingsOpen) Time.timeScale = 1;
        StopGameplayMusic();
    }

    private void ChangeScene(string name)
    {
        if (changingScene) return;
        if (!Application.CanStreamedLevelBeLoaded(name))
        {
            Debug.LogError("Scene " + name + " chua co trong Build Settings.");
            return;
        }
        changingScene = true;
        HideSettingsImmediately();
        PlayerPrefs.Save();
        DOTween.KillAll();
        StopGameplayMusic();
        SceneManager.LoadScene(name);
    }

    private void PlayMusic(EventReference newMusic)
    {

        StopMusic(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);

        if (!newMusic.IsNull)
        {
            currentBGM = RuntimeManager.CreateInstance(newMusic);
            currentBGM.start();
        }
    }
}
