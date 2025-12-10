using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Menu : MonoBehaviour
{
    private static WaitForSeconds _waitForSeconds_25 = new(.25f);
    public GameObject LoaderPrefab;
    public Sprite PlayBtn;
    public Sprite BackBtn;
    public Sprite SettingsIcon;
    public Sprite LoadingIcon;
    private UIDocument _Document;
    private VisualElement RootElement;
    private VisualElement Content;
    private VisualElement ContentContainer;
    private Label ContentTitle;
    private VisualElement BackBtnContainer;
    public static Action CurrentAction;
    public InfectionLevelState InfectionLevelSelected;
    private readonly Stack<Action> LastTransitionActions = new();
    public static bool RenderInfectionLevelOnLoad = false;

    void Awake()
    {
        if (Loader.Instance == null)
            Instantiate(LoaderPrefab);

        _Document = GetComponent<UIDocument>();
    }

    void Start()
    {
        InfectionLevelSelected = Loader.Instance.GameState.LastInfectionLevelSelected;
        if (Loader.Instance.DemoFinished)
            CurrentAction = RenderDemoFinished;
        else if (RenderInfectionLevelOnLoad)
        {
            LastTransitionActions.Push(RenderMainMenu);
            CurrentAction = RenderInfectionLevelSelect;
            RenderInfectionLevelOnLoad = false;
        }
        else
            CurrentAction = RenderMainMenu;

        Refresh();
    }

    void OnEnable()
    {
        Time.timeScale = 1;
        Setup();
    }

    private void Setup()
    {
        _Document.rootVisualElement.Clear();

        RootElement = new();
        RootElement.pickingMode = PickingMode.Ignore;
        RootElement.AddToClassList("root");
        RootElement.AddToClassList("main_menu");
        _Document.rootVisualElement.Add(RootElement);

        VisualElement top = new();
        VisualElement middle = new();
        VisualElement bottom = new();
        VisualElement floatingBottomRight = new();
        VisualElement floatingBottomLeft = new();
        VisualElement floatingTopRight = new();
        top.AddToClassList("main_menu_top");
        middle.AddToClassList("main_menu_middle");
        bottom.AddToClassList("main_menu_bottom");
        floatingBottomRight.AddToClassList("main_menu_floating_bottom_right");
        floatingBottomLeft.AddToClassList("main_menu_floating_bottom_left");
        floatingTopRight.AddToClassList("main_menu_floating_top_right");
        RootElement.Add(top);
        RootElement.Add(middle);
        RootElement.Add(bottom);
        RootElement.Add(floatingBottomRight);
        RootElement.Add(floatingBottomLeft);
        RootElement.Add(floatingTopRight);

        ContentContainer = new();
        ContentContainer.AddToClassList("main_menu_container");
        middle.Add(ContentContainer);
        VisualElement mainMenu = new();
        mainMenu.AddToClassList("main_menu");
        ContentContainer.Add(mainMenu);
        Content = new();
        Content.AddToClassList("main_menu_content");
        mainMenu.Add(Content);

        BackBtnContainer = new();
        BackBtnContainer.AddToClassList("panel_left_btn_container");
        ContentContainer.Add(BackBtnContainer);

        ContentTitle = new();
        ContentTitle.AddToClassList("panel_title");
        ContentContainer.Add(ContentTitle);
        SetTitle("");

        Button button;

        if (Loader.IS_DEMO)
        {
#pragma warning disable CS0162 // Unreachable code detected
            button = new() { text = Language.Localise(Language.Phrase.WishlistButton) };
            button.AddToClassList("btn_secondary");
            button.AddToClassList("wishlist_btn");
            button.clicked += Helper.SteamStorePageCTA;
            bottom.Add(button);
#pragma warning restore CS0162 // Unreachable code detected
        }

        button = new() { text = Language.Localise(Language.Phrase.Credits) };
        button.clicked += () => StartCoroutine(Transition(RenderCredits));
        button.AddToClassList("credits_btn");
        floatingBottomRight.Add(button);

        floatingBottomLeft.Add(SettingsUI.GenerateLanguageSelector(Refresh));

        button = new(Background.FromSprite(SettingsIcon));
        button.clicked += () => StartCoroutine(Transition(RenderSettings));
        button.AddToClassList("settings_btn");
        floatingTopRight.Add(button);
    }

    private void SetTitle(string title)
    {
        if (title == "")
        {
            ContentTitle.style.display = DisplayStyle.None;
        }
        else
        {
            ContentTitle.text = title;
            ContentTitle.style.display = DisplayStyle.Flex;
        }
    }

    private void SetBackBtn()
    {
        BackBtnContainer.Clear();

        if (LastTransitionActions.Count == 0 || CurrentAction == RenderMainMenu || CurrentAction == RenderLoading)
            return;

        Button btn = new(Background.FromSprite(BackBtn), Back);
        btn.AddToClassList("btn_secondary");
        btn.AddToClassList("btn_icon");
        BackBtnContainer.Add(btn);
    }

    private void Back()
    {
        StartCoroutine(Transition(LastTransitionActions.Pop()));
    }

    public void Refresh()
    {
        Setup();
        SetBackBtn();
        CurrentAction();
    }

    private void RenderDemoFinished()
    {
        LastTransitionActions.Clear();
        LastTransitionActions.Push(RenderMainMenu);
        SetBackBtn();

        SetTitle(Language.Localise(Language.Phrase.DemoFinishedTitle));
        Content.Add(new Label(Language.Localise(Language.Phrase.DemoFinishedContent)));
    }

    private IEnumerator Transition(Action screenRender)
    {
        if (screenRender == CurrentAction)
            yield break;

        if ((!LastTransitionActions.TryPeek(out Action last) || last != CurrentAction) && CurrentAction != RenderSettings && CurrentAction != RenderCredits)
            LastTransitionActions.Push(CurrentAction);

        CurrentAction = screenRender;
        BackBtnContainer.Clear();

        AudioManager.Instance.PlayMenuTransition = true;

        Content.style.opacity = 0.001f;
        yield return _waitForSeconds_25;

        ResetContent();
        SetBackBtn();
        screenRender();
        Content.style.opacity = 1;
    }

    private void ResetContent()
    {
        Content.Clear();
        SetTitle("");
    }

    private void RenderMainMenu()
    {
        Button button;

        if (Loader.Instance.CurrentRunState.IslandsCompleted > 0)
        {
            button = new() { text = Language.Localise(Language.Phrase.ContinueGame) };
            button.AddToClassList("btn");
            button.AddToClassList("menu_btn");
            button.clicked += () =>
            {
                Loader.Instance.LoadGame();
                StartCoroutine(Transition(RenderLoading));
            };
            Content.Add(button);
        }

        button = new() { text = Language.Localise(Language.Phrase.NewGame) };
        button.AddToClassList("btn");
        button.AddToClassList("menu_btn");
        button.clicked += () =>
        {
            if (Loader.Instance.GameState.MaxInfectionLevel > 0)
            {
                StartCoroutine(Transition(RenderInfectionLevelSelect));
            }
            else
            {
                NewGame();
            }
        };
        Content.Add(button);

        button = new() { text = Language.Localise(Language.Phrase.Exit) };
        button.AddToClassList("btn");
        button.AddToClassList("menu_btn");
        button.clicked += Application.Quit;
        Content.Add(button);
    }

    private void RenderLoading()
    {
        SetBackBtn();
        Image icon = new() { sprite = LoadingIcon };
        icon.AddToClassList("loading_icon");
        icon.RegisterCallback<TransitionEndEvent>(e =>
            icon.style.rotate = new Rotate(icon.style.rotate.value.angle.value == 0 ? -180 : 0)
        );
        icon.RegisterCallbackOnce<GeometryChangedEvent>(e =>
            icon.style.rotate = new Rotate(icon.style.rotate.value.angle.value == 0 ? -180 : 0)
        );
        Content.Add(icon);
    }

    private void RenderInfectionLevelSelect()
    {
        void Increase(SeedType.TraitType traitType)
        {
            if (InfectionLevelSelected.GetTotal() < Loader.Instance.GameState.MaxInfectionLevel && InfectionLevelSelected.Traits[(int)traitType] < Loader.Instance.MaxTraitValue)
            {
                InfectionLevelSelected.Traits[(int)traitType]++;
                ResetContent();
                AudioManager.Instance.PlayMenuTransition = true;
                RenderInfectionLevelSelect();
            }
        }
        void Decrease(SeedType.TraitType traitType)
        {
            if (InfectionLevelSelected.Traits[(int)traitType] > 0)
            {
                InfectionLevelSelected.Traits[(int)traitType]--;
                ResetContent();
                AudioManager.Instance.PlayMenuTransition = true;
                RenderInfectionLevelSelect();
            }
        }

        SetTitle(Language.Localise(Language.Phrase.InfectionLevelTitle));

        int maxInfectionLevel = Loader.Instance.MaxTraitValue * Loader.Instance.TraitCount;
        VisualElement completionChecks = new();
        completionChecks.AddToClassList("infection_level_completion_checks");
        if (Loader.Instance.GameState.MaxInfectionLevel > maxInfectionLevel)
            completionChecks.AddToClassList("full_complete");
        for (int i = 0; i < maxInfectionLevel; i++)
        {
            Image icon = new() { sprite = Loader.Instance.UISprites.ConfirmIcon };
            completionChecks.Add(icon);
            icon.AddToClassList("infection_level_completion");
            if (Loader.Instance.GameState.MaxInfectionLevel > i)
                icon.AddToClassList("infection_level_complete");
            if (InfectionLevelSelected.GetTotal() == i)
                icon.AddToClassList("infection_level_selection");
        }
        Content.Add(completionChecks);

        VisualElement traitContainer = new();
        Content.Add(traitContainer);
        traitContainer.AddToClassList("infection_level_trait_container");
        foreach (SeedType.TraitType traitType in Enum.GetValues(typeof(SeedType.TraitType)))
        {
            Button traitBtn = new();
            traitBtn.clickable.activators.Add(new ManipulatorActivationFilter { button = UnityEngine.UIElements.MouseButton.RightMouse });
            traitBtn.clickable.clickedWithEventInfo += e =>
            {
                PointerUpEvent pointerEventData = e as PointerUpEvent;
                if (pointerEventData.button == 0)
                    Increase(traitType);
                else
                    Decrease(traitType);
            };
            traitBtn.AddToClassList("infection_level_trait_row");
            traitBtn.AddToClassList("btn_secondary");
            for (int k = 1; k <= Loader.Instance.MaxTraitValue; k++)
            {
                if (InfectionLevelSelected.Traits[(int)traitType] >= k)
                    traitBtn.Add(new Image() { sprite = ItemUI.GetEnabledTraitSprite(traitType) });
                else
                    traitBtn.Add(new Image() { sprite = ItemUI.GetDisabledTraitSprite(traitType) });
            }

            traitContainer.Add(traitBtn);
        }

        Content.Add(HelpUI.GenerateInfectionLevelPanel());

        VisualElement play_container = new();
        play_container.AddToClassList("infection_level_play_container");
        Content.Add(play_container);

        play_container.Add(new Label(Language.Localise(Language.Phrase.InfectionLevelTitle) + ": " + InfectionLevelSelected.GetTotal()));

        Button playBtn = new(Background.FromSprite(PlayBtn), () =>
        {
            Loader.Instance.GameState.LastInfectionLevelSelected = InfectionLevelSelected;
            NewGame();
        });
        playBtn.AddToClassList("btn");
        playBtn.AddToClassList("btn_icon");

        play_container.Add(playBtn);
    }

    private void NewGame()
    {
        Loader.Instance.NewGame();
        StartCoroutine(Transition(RenderLoading));
    }

    private void RenderCredits()
    {
        List<Tuple<Language.Phrase, string[]>> credits = new()
        {
            new(Language.Phrase.CreditsDevelopmentDesign, new string[] { "Innocentzebra" }),
            new(Language.Phrase.CreditsGraphics, new string[] { "LimeZu" }),
            new(Language.Phrase.CreditsMusic, new string[] { "Pizza Doggy" }),
            new(Language.Phrase.CreditsSoundEffects, new string[] { "NOX_SOUND", "Catastic" }),
        };
        SetTitle(Language.Localise(Language.Phrase.Credits));

        ScrollView scrollView = new(ScrollViewMode.Vertical);
        VisualElement list = new();
        list.AddToClassList("credit_container");
        foreach ((Language.Phrase title, string[] names) in credits)
        {
            VisualElement credit = new();
            credit.AddToClassList("credit");
            Label header = new(Language.Localise(title));
            header.AddToClassList("credit_header");
            credit.Add(header);

            foreach (string name in names)
            {
                Label body = new(name);
                body.AddToClassList("credit_body");
                credit.Add(body);
            }

            list.Add(credit);
        }
        scrollView.Add(list);
        Content.Add(scrollView);
    }

    private void RenderSettings()
    {
        SetTitle(Language.Localise(Language.Phrase.Settings));
        Content.Add(SettingsUI.Generate(Refresh));
    }
}
