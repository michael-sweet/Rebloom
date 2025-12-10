using System;
using System.Collections.Generic;
using ScriptableObjects;
using UnityEngine;
using UnityEngine.UIElements;

public class TutorialUI : MonoBehaviour
{
    public static TutorialUI Instance;
    public enum Type
    {
        NewGame,
        GrowthTrait,
        ToxicityTrait,
        WaterLevelTrait,
        GrassTutorial,
        TrashClearanceTutorial,
    }

    public List<TutorialPages> PagesList = new();
    private Dictionary<Type, List<Sprite>> PageMap = new();
    private VisualElement Container;
    private Type CurrentType;
    private Action CurrentEndAction;
    private int CurrentPage = 0;

    void Awake()
    {
        Instance = this;

        PageMap = new();
        foreach (TutorialPages pages in PagesList)
            PageMap.Add(pages.TutorialType, pages.Sprites);

        Setup();
    }

    public void NavigateToPage(int pageNumber)
    {
        CurrentPage = pageNumber % PageMap[CurrentType].Count;
        GeneratePanel(CurrentType);
    }

    public void NextPage()
    {
        NavigateToPage(++CurrentPage);
    }

    public void PreviousPage()
    {
        NavigateToPage(--CurrentPage);
    }

    public VisualElement Generate(Type type, Action end = null)
    {
        CurrentPage = 0;
        return GeneratePanel(type, end);
    }

    private void Setup()
    {
        Container = new();
        Container.AddToClassList("tutorial_container");
    }

    public VisualElement GeneratePanel(Type type, Action end = null)
    {
        CurrentType = type;
        if (end != null)
            CurrentEndAction = end;
        Container.Clear();

        if (CurrentPage > 0)
        {
            Button prevPage = new(Background.FromSprite(Loader.Instance.UISprites.ArrowLeft), PreviousPage);
            prevPage.AddToClassList("btn_icon");
            prevPage.AddToClassList("btn_secondary");
            prevPage.AddToClassList("panel_left_btn_container");
            Container.Add(prevPage);
        }

        if (PageMap.TryGetValue(type, out List<Sprite> sprites))
        {
            float maxWidth = 0;
            float maxHeight = 0;
            foreach (Sprite sprite in sprites)
            {
                if (sprite.rect.width > maxWidth)
                    maxWidth = sprite.rect.width;
                if (sprite.rect.height > maxHeight)
                    maxHeight = sprite.rect.height;
            }
            Container.style.width = maxWidth + 150;
            Container.style.height = maxHeight + 150;

            if (CurrentPage < sprites.Count)
                Container.Add(new Image() { sprite = sprites[CurrentPage] });
        }

        if (CurrentPage < sprites.Count - 1)
        {
            Button nextPage = new(Background.FromSprite(Loader.Instance.UISprites.ArrowRight), NextPage);
            nextPage.AddToClassList("btn_icon");
            nextPage.AddToClassList("btn_secondary");
            nextPage.AddToClassList("panel_right_btn_container");
            Container.Add(nextPage);
        }
        else if (CurrentPage == sprites.Count - 1)
        {
            Button confirm = new(Background.FromSprite(Loader.Instance.UISprites.ConfirmIcon), CurrentEndAction);
            confirm.AddToClassList("btn_icon");
            confirm.AddToClassList("btn_secondary");
            confirm.AddToClassList("panel_right_btn_container");
            Container.Add(confirm);
        }

        AudioManager.Instance.PlayMenuTransition = true;

        return Container;
    }
}