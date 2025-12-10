using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class RootUI : MonoBehaviour
{
    public static RootUI Instance;
    public VisualElement RootElement;
    public VisualElement NewSeedPopupContainer;
    private Label TimerLabel;
    public VisualElement GrabbedItem;
    public bool HasGrabbedItem;
    public SeedType GrabbedSeed;
    public bool InventoryOpen = false;
    public Texture2D CursorPoint;
    public Texture2D CursorClicked;
    public Texture2D CursorHold;
    private UIDocument Document;
    private InputAction RightClickAction;
    private VisualElement HealthContainer;
    private VisualElement BossHealthContainer;
    private VisualElement ToastContainer;
    private List<Toast> Toasts = new();
    public class Toast
    {
        public Language.Phrase Phrase;
        public VisualElement Container;
        public VisualElement ProgressBar;
        public float Timer;
    }
    private const float TOAST_TIME = 10;
    private bool MainGameplayRendered = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        RightClickAction = InputSystem.actions.FindAction("RightClick");
        Document = GetComponent<UIDocument>();

    }

    void Start()
    {
        if (Game.Instance.IsLighthouse)
            IngameMenuUI.SelectedTab = IngameMenuUI.Tab.UpgradeSeed;
        else
            IngameMenuUI.SelectedTab = IngameMenuUI.Tab.ExaminedSeed;
        InventoryUI.SeedExamining = null;
        InventoryUI.ScrollPosition = 0;
        CursorPoint = Loader.Instance.UISprites.Pointer.texture;
        CursorClicked = Loader.Instance.UISprites.PointerClicked.texture;
        CursorHold = Loader.Instance.UISprites.PointerHold.texture;
        UnityEngine.Cursor.SetCursor(CursorPoint, Vector2.zero, CursorMode.Auto);
        ToastContainer = new();
        ToastContainer.AddToClassList("toast_container");

        InventoryUI.SeedEffectDiagramContainer = GenerateContainer("seed_effect_diagram");
    }

    void Update()
    {
        UpdateGrabbedItem();
        UpdateToasts();
    }

    public void ToggleUI()
    {
        if (RootElement.style.display == DisplayStyle.Flex)
            RootElement.style.display = DisplayStyle.None;
        else
            RootElement.style.display = DisplayStyle.Flex;
    }

    public void ClearGrabbedItem()
    {
        GrabbedItem.style.display = DisplayStyle.None;
        GrabbedItem.Clear();
        GrabbedSeed = null;
        HasGrabbedItem = false;
        Cursor.Instance.Held = false;
    }

    private void UpdateToasts()
    {
        int count = 0;
        for (int i = 0; i < Toasts.Count; i++)
        {
            Toast toast = Toasts[i];
            toast.Timer -= Time.deltaTime;
            if (toast.Timer <= 0)
            {
                Toasts.RemoveAt(i);
                GenerateToasts();
            }
            if (Time.timeScale == 0)
                toast.ProgressBar.style.display = DisplayStyle.None;
            else
                toast.ProgressBar.style.display = DisplayStyle.Flex;
            toast.ProgressBar.style.width = Length.Percent(toast.Timer / TOAST_TIME * 100);
            count++;
            if (count >= 3)
                break;
        }
    }

    private void UpdateGrabbedItem()
    {
        if (HasGrabbedItem)
        {
            if (RightClickAction.triggered)
            {
                ClearGrabbedItem();
                return;
            }

            Vector2 mousePosition = Pointer.current.position.ReadValue();
            mousePosition = RuntimePanelUtils.ScreenToPanel(
                RootElement.panel,
                new Vector2(mousePosition.x, Screen.height - mousePosition.y)
            );
            GrabbedItem.style.top = mousePosition.y - 38;
            GrabbedItem.style.left = mousePosition.x - 38;
        }
    }

    public void RenderGrabbedItem(SeedType seedType)
    {
        HasGrabbedItem = true;
        GrabbedSeed = seedType;
        Cursor.Instance.Held = true;
        GrabbedItem.Clear();
        GrabbedItem.Add(ItemUI.Generate(seedType));
        GrabbedItem.BringToFront();
        SetPickingMode(GrabbedItem, PickingMode.Ignore);
        UpdateGrabbedItem();
        GrabbedItem.style.display = DisplayStyle.Flex;
    }

    public static void SetPickingMode(VisualElement container, PickingMode pickingMode)
    {
        container.pickingMode = pickingMode;

        if (container.childCount > 0)
            foreach (VisualElement child in container.Children())
            {
                SetPickingMode(child, pickingMode);
            }
    }

    public void UpdateHealth()
    {
        HealthContainer.Clear();
        for (int i = 0; i < Game.Instance.Player.MaxHealth; i++)
        {
            if (i < Game.Instance.Player.CurrentHealth)
                HealthContainer.Add(new Image() { sprite = Loader.Instance.UISprites.HealthFullIcon });
            else
                HealthContainer.Add(new Image() { sprite = Loader.Instance.UISprites.HealthEmptyIcon });
        }
    }

    public void UpdateBossHealth()
    {
        BossHealthContainer.Clear();
        if (ZombieController.Instance.Boss == null)
            return;

        for (int i = 0; i < ZombieController.Instance.Boss.MaxHealth; i++)
        {
            if (i < ZombieController.Instance.Boss.CurrentHealth)
                BossHealthContainer.Add(new Image() { sprite = Loader.Instance.UISprites.BossHealthFullIcon });
            else
                BossHealthContainer.Add(new Image() { sprite = Loader.Instance.UISprites.BossHealthEmptyIcon });
        }
    }

    public void NewDiscoveryToast(Language.Phrase phrase)
    {
        Button btn = new();
        btn.clickable.activators.Add(new ManipulatorActivationFilter { button = MouseButton.RightMouse });
        btn.clickable.clickedWithEventInfo += e =>
        {
            PointerUpEvent pointerEventData = e as PointerUpEvent;

            if (!MainGameplayRendered)
                return;

            if (pointerEventData.button == 0)
            {
                HelpUI.SelectedChapter = HelpUI.ReverseMap[phrase];
                GenerateHelp();
            }
            else
            {
                for (int i = 0; i < Toasts.Count; i++)
                {
                    if (Toasts[i].Phrase == phrase)
                    {
                        Toasts.RemoveAt(i);
                        GenerateToasts();
                    }
                }
            }
        };

        btn.AddToClassList("btn_secondary");
        btn.Add(HelpUI.CreateTitle(HelpUI.ReverseMap[phrase]));
        btn.Add(HelpUI.GenerateFullRow(phrase));
        VisualElement progressBar = GenerateContainer("toast_progress_bar");
        btn.Add(progressBar);
        Toasts.Add(new() { Phrase = phrase, Container = btn, ProgressBar = progressBar, Timer = TOAST_TIME });
        GenerateToasts();
    }

    private VisualElement GenerateToasts()
    {
        ToastContainer.Clear();

        if (Toasts.Count > 0)
        {
            ToastContainer.AddToClassList("toast_container");
            VisualElement helpIconContainer = new();
            helpIconContainer.AddToClassList("panel_title");
            helpIconContainer.Add(new Image() { sprite = Loader.Instance.UISprites.HelpIcon });
            helpIconContainer.Add(new Image() { sprite = Loader.Instance.UISprites.HelpIcon });
            helpIconContainer.Add(new Image() { sprite = Loader.Instance.UISprites.HelpIcon });
            ToastContainer.Add(helpIconContainer);
            // VisualElement totalsContainer = GenerateContainer("toast_total_container");
            // totalsContainer.Add(new Label(Game.Instance.CurrentRunState.DiscoveriesMade.Count + "/" + HelpUI.ReverseMap.Count));
            // ToastContainer.Add(totalsContainer);
        }
        else
        {
            ToastContainer.RemoveFromClassList("toast_container");
        }

        int count = 0;
        foreach (Toast toast in Toasts)
        {
            ToastContainer.Add(toast.Container);
            count++;
            if (count >= 3)
                break;
        }

        if (Toasts.Count > 3)
        {
            VisualElement moreItemsContainer = GenerateContainer("toast_more_items");
            moreItemsContainer.Add(new Label("+" + (Toasts.Count - 3)));
            ToastContainer.Add(moreItemsContainer);
        }

        return ToastContainer;
    }

    public void RenderMainGameplay(bool silent = false)
    {
        InventoryOpen = false;
        Setup(silent);
        MainGameplayRendered = true;

        VisualElement row = GenerateContainer("gameplay_top_row");
        RootElement.Add(row);

        VisualElement helpContainer = GenerateContainer("help_container");
        row.Add(helpContainer);

        VisualElement centerContainer = GenerateContainer("gamplay_top_row_center");
        row.Add(centerContainer);
        if (!Game.Instance.TimerFinished && Game.Instance.TimerStarted)
            centerContainer.Add(RenderTimer());
        BossHealthContainer = GenerateContainer("boss_health_container");
        UpdateBossHealth();
        centerContainer.Add(BossHealthContainer);

        VisualElement infectionLevelContainer = GenerateContainer("settings_container");
        Button helpBtn = new(Background.FromSprite(Loader.Instance.UISprites.HelpIcon), GenerateHelp);
        infectionLevelContainer.Add(helpBtn);
        Button settingsBtn = new(Background.FromSprite(Loader.Instance.UISprites.SettingsTabIcon), GenerateSettings);
        infectionLevelContainer.Add(settingsBtn);
        row.Add(infectionLevelContainer);

        VisualElement content = GenerateContainer("content");
        RootElement.Add(content);

        HealthContainer = GenerateContainer("health_container");
        UpdateHealth();
        RootElement.Add(HealthContainer);

        VisualElement hotbar = GenerateContainer("hotbar_container");
        hotbar.Add(HotbarUI.Generate());
        RootElement.Add(hotbar);

        RootElement.Add(GenerateToasts());

        Game.Instance.GameplayControl();
    }

    public void DialogBoxPopup(Language.Phrase phrase)
    {
        Setup();
        DimBackground();
        PlayerControl.Instance.TakeControl(cancel: CancelAction);

        VisualElement container = GenerateContainer("popup_container_centered");
        container.AddToClassList("dialog_box");
        VisualElement panel = new();
        panel.AddToClassList("popup_panel");

        Button close = new(Background.FromSprite(Loader.Instance.UISprites.CloseBtnIcon), CancelAction);
        close.AddToClassList("panel_close_btn");
        panel.Add(close);

        VisualElement dialogBoxPanel = new();
        dialogBoxPanel.AddToClassList("dialog_box_panel");
        panel.Add(dialogBoxPanel);

        dialogBoxPanel.Add(new Image() { sprite = Loader.Instance.UISprites.OldManHead });

        Label dialogText = new(Language.Localise(phrase));
        dialogBoxPanel.Add(dialogText);

        container.Add(panel);
        RootElement.Add(container);
    }

    public IEnumerator FadeStart()
    {
        yield return new WaitForSeconds(0.1f);
        RootElement.RemoveFromClassList("fade_in");
    }

    public IEnumerator FadeEnd(Action action = null)
    {
        yield return new WaitForSeconds(0.1f);
        RootElement.AddToClassList("fade_in");
        if (action != null)
        {
            yield return new WaitForSeconds(1);
            action?.Invoke();
        }
    }

    private void DimBackground()
    {
        Time.timeScale = 0;
        RootElement.AddToClassList("fade_dim");
    }

    private void FadeBlackBackground()
    {
        Time.timeScale = 0;
        RootElement.AddToClassList("fade_black");
    }

    public void GenerateSettings()
    {
        Setup();
        DimBackground();

        VisualElement container = GenerateContainer("popup_container_centered");
        VisualElement panel = new();
        panel.AddToClassList("popup_panel");

        Button close = new(Background.FromSprite(Loader.Instance.UISprites.CloseBtnIcon), CancelAction);
        close.AddToClassList("panel_close_btn");
        panel.Add(close);

        Button quit = new() { text = Language.Localise(Language.Phrase.Exit) };
        quit.AddToClassList("btn");
        quit.AddToClassList("menu_btn");
        quit.clicked += () =>
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("MainMenu");
        };
        quit.style.marginBottom = 48;
        panel.Add(quit);

        panel.Add(SettingsUI.Generate(GenerateSettings));

        container.Add(panel);
        container.Add(GenerateCTAButton());
        RootElement.Add(container);

        PlayerControl.Instance.TakeControl(
            cancel: CancelAction
        );
    }
    public void GenerateHelp()
    {
        Setup();
        DimBackground();

        VisualElement container = GenerateContainer("popup_container_centered");
        VisualElement panel = new();
        panel.AddToClassList("popup_panel");

        Button close = new(Background.FromSprite(Loader.Instance.UISprites.CloseBtnIcon), CancelAction);
        close.AddToClassList("panel_close_btn");
        panel.Add(close);

        panel.Add(HelpUI.Generate());

        container.Add(panel);
        container.Add(GenerateCTAButton());
        RootElement.Add(container);

        PlayerControl.Instance.TakeControl(
            cancel: CancelAction
        );
    }

    public void EndScene(Action action)
    {
        Setup(silent: true);
        StartCoroutine(FadeEnd(action));
    }

    public void RenderIslandTitle()
    {
        Setup(silent: true);
        RootElement.AddToClassList("fade_in");
        StartCoroutine(FadeStart());

        if (!Game.Instance.IsLighthouse)
        {
            VisualElement row = GenerateContainer("");
            Label title = new(Language.Localise(Language.Phrase.Island) + " " + (Game.Instance.CurrentRunState.IslandsCompleted + 1));
            title.AddToClassList("island_title");
            row.Add(title);
            RootElement.Add(row);
        }
    }

    private VisualElement GenerateCTAButton()
    {
#pragma warning disable CS0162 // Unreachable code detected
        if (!Loader.IS_DEMO)
            return new();

        VisualElement container = new();
        Button button = new() { text = Language.Localise(Language.Phrase.WishlistButton) };
        container.Add(button);
        button.AddToClassList("btn_secondary");
        button.AddToClassList("wishlist_btn");
        button.clicked += Helper.SteamStorePageCTA;

        return container;
#pragma warning restore CS0162 // Unreachable code detected
    }

    public void RenderIngameMenu(IngameMenuUI.Tab? tab = null)
    {
        InventoryOpen = true;
        Setup();
        DimBackground();

        RootElement.Add(GenerateCTAButton());
        VisualElement ingameMenu = GenerateContainer("content");
        ingameMenu.Add(IngameMenuUI.Generate(tab));
        RootElement.Add(ingameMenu);

        VisualElement hotbar = GenerateContainer("hotbar_container");
        hotbar.Add(HotbarUI.Generate());
        RootElement.Add(hotbar);

        VisualElement islandCounter = new();

        if (!Game.Instance.IsLighthouse)
        {
            islandCounter.Add(new Label(Language.Localise(Language.Phrase.Island) + ": " +
                (Game.Instance.CurrentRunState.IslandsCompleted + 1) + "/" + Loader.Instance.TotalIslandCount));
        }

        int infectionLevel = Game.Instance.CurrentRunState.InfectionLevel.GetTotal();
        if (infectionLevel > 0)
            islandCounter.Add(new Label(Language.Localise(Language.Phrase.InfectionLevelTitle) + ": " + infectionLevel));
        islandCounter.AddToClassList("island_counter_panel");
        RootElement.Add(islandCounter);

        VisualElement settingsContainer = GenerateContainer("ingame_menu_settings_container");
        Button helpBtn = new(Background.FromSprite(Loader.Instance.UISprites.HelpIcon), GenerateHelp);
        settingsContainer.Add(helpBtn);
        Button settingsBtn = new(Background.FromSprite(Loader.Instance.UISprites.SettingsTabIcon), GenerateSettings);
        settingsContainer.Add(settingsBtn);
        RootElement.Add(settingsContainer);

        PlayerControl.Instance.TakeControl(
            cancel: CancelAction
        );
    }

    public void UpdateTimer()
    {
        if (TimerLabel != null)
        {
            int time = Math.Max(Mathf.RoundToInt(Game.Instance.GameTimer), 0);
            string mins = (time / 60).ToString();
            string secs = (time % 60).ToString();
            if (secs.Length < 2)
                secs = "0" + secs;

            TimerLabel.text = mins + ":" + secs;
        }
    }

    private VisualElement RenderTimer()
    {
        VisualElement container = new();
        container.AddToClassList("timer_container");

        TimerLabel = new();
        TimerLabel.AddToClassList("timer_text_panel");
        UpdateTimer();
        container.Add(TimerLabel);

        return container;
    }

    private void CancelAction()
    {
        if (HasGrabbedItem)
            ClearGrabbedItem();
        else
            RenderMainGameplay();
    }

    public void OpenNextIslandPopup()
    {
        Setup();
        DimBackground();
        PlayerControl.Instance.TakeControl(cancel: CancelAction);

        VisualElement container = GenerateContainer("popup_container_centered");
        VisualElement panel = new();
        panel.AddToClassList("popup_panel");

        Button close = new(Background.FromSprite(Loader.Instance.UISprites.CloseBtnIcon), CancelAction);
        close.AddToClassList("panel_close_btn");
        panel.Add(close);

        Button btn = new(() =>
        {
            Game.Instance.CurrentRunState.LighthouseVisited = true;
            Game.Instance.SaveGame();
            Loader.Instance.LoadGame();
        })
        {
            text = Language.Localise(Language.Phrase.Island) + " " + (Game.Instance.CurrentRunState.IslandsCompleted + 1)
        };
        btn.AddToClassList("btn");
        VisualElement btnContainer = new();
        btnContainer.AddToClassList("next_island_btn");
        btnContainer.Add(btn);
        panel.Add(btnContainer);
        container.Add(panel);
        RootElement.Add(container);
    }

    public void OpenNewSeedPopup(SeedType seedType, List<SeedType> parents = null)
    {
        Setup();
        DimBackground();
        PlayerControl.Instance.TakeControl(cancel: CancelAction);

        NewSeedPopupContainer = GenerateContainer("popup_container_centered");
        NewSeedPopupContainer.Add(NewSeedUI.Generate(seedType, parents));

        RootElement.Add(NewSeedPopupContainer);

        AudioManager.Instance.PlayNewSeed = true;
    }

    public void OpenTutorial(TutorialUI.Type type, Action end = null)
    {
        Setup();
        DimBackground();
        PlayerControl.Instance.TakeControl(cancel: CancelAction + end);
        VisualElement container = GenerateContainer("popup_container_centered");

        container.Add(TutorialUI.Instance.Generate(type, CancelAction + end));
        RootElement.Add(container);
    }

    private void Setup(bool silent = false)
    {
        if (Document.rootVisualElement.Contains(RootElement))
        {
            Document.rootVisualElement.Remove(RootElement);
        }
        RootElement = new() { pickingMode = PickingMode.Ignore };
        RootElement.AddToClassList("root");
        RootElement.EnableInClassList("ingame_menu_open", InventoryOpen);
        Document.rootVisualElement.Add(RootElement);

        GrabbedItem = new() { pickingMode = PickingMode.Ignore };
        GrabbedItem.AddToClassList("grabbed_item");
        RootElement.Add(GrabbedItem);

        MainGameplayRendered = false;

        if (!silent)
            AudioManager.Instance.PlayMenuTransition = true;
    }

    public static VisualElement GenerateContainer(string styleClass = null)
    {
        VisualElement container = new() { pickingMode = PickingMode.Ignore };
        if (styleClass != null)
            container.AddToClassList(styleClass);

        return container;
    }

    private VisualElement GenerateGameStats()
    {
        VisualElement container = GenerateContainer("game_stat_container");
        VisualElement row = GenerateContainer("game_stat_row");
        container.Add(row);
        row.Add(new Label(Language.Localise(Language.Phrase.IslandsCleared)));
        row.Add(new Label(Game.Instance.CurrentRunState.IslandsCompleted.ToString() + " / " + Loader.Instance.TotalIslandCount));

        row = GenerateContainer("game_stat_row");
        container.Add(row);
        row.Add(new Label(Language.Localise(Language.Phrase.FlowersDiscovered)));
        row.Add(new Label(Game.Instance.SeedsDiscovered.Count + " / " + Math.Pow(Loader.Instance.MaxTraitValue + 1, Loader.Instance.TraitCount)));

        row = GenerateContainer("game_stat_row");
        container.Add(row);
        row.Add(new Label(Language.Localise(Language.Phrase.FlowersPicked)));
        row.Add(new Label(Game.Instance.CurrentRunState.TotalFlowersPicked.ToString()));

        row = GenerateContainer("game_stat_row");
        container.Add(row);
        row.Add(new Label(Language.Localise(Language.Phrase.ZombiesKilled)));
        row.Add(new Label(Game.Instance.CurrentRunState.TotalZombiesKilled.ToString()));

        return container;
    }

    public void GameOver(bool newInfectionLevel = false)
    {
        Setup();
        FadeBlackBackground();
        PlayerControl.Instance.TakeControl();

        VisualElement container = GenerateContainer("popup_container_centered");
        VisualElement panel = new();
        panel.AddToClassList("popup_panel");
        container.Add(panel);

        container.Add(GenerateCTAButton());

        Label title = new(Language.Localise(Language.Phrase.GameOver));
        title.AddToClassList("panel_title");
        panel.Add(title);

        if (newInfectionLevel)
        {
            panel.Add(new Label
            (
                Language.Localise(Language.Phrase.InfectionLevelTitle) +
                " " + Loader.Instance.GameState.MaxInfectionLevel + " " +
                Language.Localise(Language.Phrase.Unlocked)
            ));
        }

        panel.Add(GenerateGameStats());

        Button quit = new(Background.FromSprite(Loader.Instance.UISprites.ConfirmIcon), () =>
        {
            SceneManager.LoadScene("MainMenu");
        });
        quit.AddToClassList("btn");
        quit.AddToClassList("btn_icon");
        panel.Add(quit);

        RootElement.Add(container);
    }

    public void GameWon(bool newInfectionLevel = false)
    {
        Setup();
        FadeBlackBackground();
        PlayerControl.Instance.TakeControl();

        VisualElement container = GenerateContainer("popup_container_centered");
        VisualElement panel = new();
        panel.AddToClassList("popup_panel");
        container.Add(panel);

        container.Add(GenerateCTAButton());
        Label title;
        if (Loader.IS_DEMO && Game.Instance.CurrentRunState.IslandsCompleted >= 3)
            title = new(Language.Localise(Language.Phrase.DemoFinishedTitle));
        else
            title = new(Language.Localise(Language.Phrase.GameWon));
        title.AddToClassList("panel_title");
        panel.Add(title);

        if (newInfectionLevel)
        {
            Button newInfectionLevelBtn = new
            (
                () =>
                {
                    Menu.RenderInfectionLevelOnLoad = true;
                    SceneManager.LoadScene("MainMenu");
                }
            )
            {
                text = Language.Localise(Language.Phrase.InfectionLevelTitle) +
                " " + Loader.Instance.GameState.MaxInfectionLevel + " " +
                Language.Localise(Language.Phrase.Unlocked)
            };
            newInfectionLevelBtn.AddToClassList("game_won_new_infection_level_text");
            panel.Add(newInfectionLevelBtn);
        }

        panel.Add(GenerateGameStats());

        Button quit = new(Background.FromSprite(Loader.Instance.UISprites.ConfirmIcon), () =>
        {
            SceneManager.LoadScene("MainMenu");
        });
        quit.AddToClassList("btn");
        quit.AddToClassList("btn_icon");
        panel.Add(quit);

        if (Loader.IS_DEMO)
#pragma warning disable CS0162 // Unreachable code detected
            panel.Add(new Label(Language.Localise(Language.Phrase.DemoFinishedContent)));
#pragma warning restore CS0162 // Unreachable code detected

        RootElement.Add(container);
    }
}