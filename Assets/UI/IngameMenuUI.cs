using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class IngameMenuUI
{
    public static VisualElement Container;
    public static Tab SelectedTab = Tab.ExaminedSeed;
    public enum Tab
    {
        Inventory,
        ExaminedSeed,
        UpgradeSeed,
        RecycleSeed,
        Settings,
        Help,
    }

    public static VisualElement Generate(Tab? selectedTab = null)
    {
        if (Container == null)
        {
            Container = new();
            Container.AddToClassList("popup_panel");
            Container.AddToClassList("ingame_menu");
        }

        Container.Clear();

        if (selectedTab != null)
            SelectedTab = (Tab)selectedTab;

        switch (SelectedTab)
        {
            case Tab.Help:
                Container.Add(HelpUI.Generate());
                break;
            case Tab.Settings:
                Container.Add(GenerateSettings());
                break;
            case Tab.UpgradeSeed:
                Container.Add(InventoryUI.GenerateUpgradeSeed());
                break;
            case Tab.RecycleSeed:
                Container.Add(InventoryUI.GenerateRecycleSeed());
                break;
            case Tab.ExaminedSeed:
            default:
                Container.Add(InventoryUI.GenerateExamineSeed());
                break;
        }
        // GenerateTabs();


        AudioManager.Instance.PlayMenuTransition = true;

        return Container;
    }

    private static void GenerateTabs()
    {
        VisualElement tabContainer = new();
        tabContainer.AddToClassList("ingame_menu_tabs");
        Container.Add(tabContainer);

        List<Tab> tabs = new()
        {
            Tab.ExaminedSeed
        };

        if (Game.Instance.IsLighthouse)
        {
            tabs.Add(Tab.UpgradeSeed);
            tabs.Add(Tab.RecycleSeed);
        }

        foreach (Tab tab in tabs)
        {
            tabContainer.Add(GenerateTab(tab, tab == SelectedTab));
        }
    }

    private static VisualElement GenerateTab(Tab tab, bool selected = false)
    {
        Sprite sprite = tab switch
        {
            Tab.UpgradeSeed => Loader.Instance.UISprites.UpgradeSeedIcon,
            Tab.RecycleSeed => Loader.Instance.UISprites.RecycleSeedIcon,
            Tab.Settings => Loader.Instance.UISprites.SettingsTabIcon,
            Tab.Help => Loader.Instance.UISprites.HelpIcon,
            _ => Loader.Instance.UISprites.ExamineSeedIcon,
        };

        Button btn = new(Background.FromSprite(sprite));
        btn.clicked += () => Generate(tab);
        btn.AddToClassList("ingame_menu_tab");
        VisualElement tabContainer = new();
        if (selected)
            tabContainer.AddToClassList("ingame_menu_tab_container_selected");
        tabContainer.AddToClassList("ingame_menu_tab_container");
        tabContainer.AddToClassList("ingame_menu_tab_container--" + tab.ToString());
        tabContainer.Add(btn);

        return tabContainer;
    }

    private static VisualElement GenerateSettings()
    {
        VisualElement panel = new();

        Button quit = new() { text = Language.Localise(Language.Phrase.Exit) };
        quit.AddToClassList("btn");
        quit.AddToClassList("menu_btn");
        quit.clicked += () =>
        {
            SceneManager.LoadScene("MainMenu");
        };
        quit.style.marginBottom = 48;
        panel.Add(quit);

        panel.Add(SettingsUI.Generate(() => Generate(Tab.Settings)));

        return panel;
    }
}