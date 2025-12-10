using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public static class HelpUI
{
    public static VisualElement Container;
    public static Language.Phrase SelectedChapter = Language.Phrase.help_controls_title;
    public static readonly Dictionary<Language.Phrase, Func<VisualElement>> Chapters = new()
    {
        { Language.Phrase.help_controls_title, GenerateControls },
        { Language.Phrase.help_trait_level_title, GenerateTraitLevels },
        { Language.Phrase.help_trait_effects_event_flower_title, GenerateTraitEffectsFlower },
        { Language.Phrase.help_trait_effects_event_zombie_title, GenerateTraitEffectsZombie },
        { Language.Phrase.help_trait_effects_event_boss_title, GenerateTraitEffectsBoss },
        { Language.Phrase.help_infection_level_title, GenerateInfectionLevelPanel }
    };
    public static readonly Dictionary<Language.Phrase, List<Language.Phrase>> Map = new()
    {
        { Language.Phrase.help_controls_title, new() { Language.Phrase.help_controls_movement_title, Language.Phrase.help_controls_pick_title, Language.Phrase.help_controls_plant_title } },
        { Language.Phrase.help_trait_level_title, new() { Language.Phrase.help_trait_upgrades_red, Language.Phrase.help_trait_upgrades_green, Language.Phrase.help_trait_upgrades_blue } },
        { Language.Phrase.help_trait_effects_event_flower_title, new() { Language.Phrase.help_trait_effects_event_flower_red, Language.Phrase.help_trait_effects_event_flower_green, Language.Phrase.help_trait_effects_event_flower_blue } },
        { Language.Phrase.help_trait_effects_event_zombie_title, new() { Language.Phrase.help_trait_effects_event_zombie_red, Language.Phrase.help_trait_effects_event_zombie_green, Language.Phrase.help_trait_effects_event_zombie_blue } },
        { Language.Phrase.help_trait_effects_event_boss_title, new() { Language.Phrase.help_trait_effects_event_boss_red, Language.Phrase.help_trait_effects_event_boss_green, Language.Phrase.help_trait_effects_event_boss_blue } },
        { Language.Phrase.help_infection_level_title, new() { Language.Phrase.help_infection_level_red, Language.Phrase.help_infection_level_green, Language.Phrase.help_infection_level_blue } }
    };
    public static Dictionary<Language.Phrase, Language.Phrase> ReverseMap = new();

    public static void Init()
    {
        if (Container == null)
        {
            Container = new();
            Container.AddToClassList("help_container");

            foreach ((Language.Phrase chapter, List<Language.Phrase> phrases) in Map)
                foreach (Language.Phrase phrase in phrases)
                    ReverseMap.Add(phrase, chapter);
        }

        Container.Clear();
    }

    private static bool ShowCategory(Language.Phrase phrase)
    {
        if (phrase == Language.Phrase.help_controls_title)
        {
            return true;
        }
        else if (phrase == Language.Phrase.help_infection_level_title)
        {
            return Game.Instance.CurrentRunState.InfectionLevel.GetTotal() > 0;
        }
        else
        {
            foreach (Language.Phrase item in Map[phrase])
                if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)item))
                    return true;
        }

        return false;
    }

    public static VisualElement Generate()
    {
        Init();

        VisualElement menu = new();
        menu.AddToClassList("help_categories");
        Container.Add(menu);
        foreach (Language.Phrase phrase in Chapters.Keys)
            if (ShowCategory(phrase))
                menu.Add(CreateMenuBtn(phrase));
            else
                menu.Add(CreateBlankMenuBtn());

        Container.Add(Chapters[SelectedChapter]());

        return Container;
    }

    private static VisualElement GenerateControls()
    {
        VisualElement panel = CreatePanel();
        panel.Add(CreateTitle(Language.Phrase.help_controls_title));
        VisualElement row = CreateRow();
        row.Add(CreateCell(Language.Phrase.help_controls_movement_title));
        row.Add(CreateCell("WASD"));
        panel.Add(row);
        row = CreateRow();
        row.Add(CreateCell(Language.Phrase.help_controls_pick_title));
        row.Add(CreateCell(Language.Phrase.help_controls_pick_content));
        panel.Add(row);
        row = CreateRow();
        row.Add(CreateCell(Language.Phrase.help_controls_plant_title));
        row.Add(CreateCell(Language.Phrase.help_controls_plant_content));
        panel.Add(row);

        return panel;
    }

    private static VisualElement GenerateTraitLevels()
    {
        VisualElement panel = CreatePanel();
        panel.Add(CreateTitle(Language.Phrase.help_trait_level_title));

        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_upgrades_red))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_upgrades_red));
        else
            panel.Add(CreateCell("???"));
        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_upgrades_green))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_upgrades_green));
        else
            panel.Add(CreateCell("???"));
        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_upgrades_blue))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_upgrades_blue));
        else
            panel.Add(CreateCell("???"));

        return panel;
    }

    private static VisualElement GenerateTraitUpgrades()
    {
        VisualElement panel = CreatePanel();
        panel.Add(CreateTitle(Language.Phrase.help_trait_upgrades_title));

        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_upgrades_area))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_upgrades_area));
        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_upgrades_amount))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_upgrades_amount));
        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_upgrades_duration))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_upgrades_duration));

        return panel;
    }

    private static VisualElement GenerateTraitEffectsFlower()
    {
        VisualElement panel = CreatePanel();
        panel.Add(CreateTitle(Language.Phrase.help_trait_effects_event_flower_title));

        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_effects_event_flower_red))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_effects_event_flower_red));
        else
            panel.Add(CreateCell("???"));
        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_effects_event_flower_green))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_effects_event_flower_green));
        else
            panel.Add(CreateCell("???"));
        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_effects_event_flower_blue))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_effects_event_flower_blue));
        else
            panel.Add(CreateCell("???"));

        return panel;
    }

    private static VisualElement GenerateTraitEffectsZombie()
    {
        VisualElement panel = CreatePanel();
        panel.Add(CreateTitle(Language.Phrase.help_trait_effects_event_zombie_title));

        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_effects_event_zombie_red))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_effects_event_zombie_red));
        else
            panel.Add(CreateCell("???"));
        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_effects_event_zombie_green))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_effects_event_zombie_green));
        else
            panel.Add(CreateCell("???"));
        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_effects_event_zombie_blue))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_effects_event_zombie_blue));
        else
            panel.Add(CreateCell("???"));

        return panel;
    }

    private static VisualElement GenerateTraitEffectsBoss()
    {
        VisualElement panel = CreatePanel();
        panel.Add(CreateTitle(Language.Phrase.help_trait_effects_event_boss_title));

        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_effects_event_boss_red))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_effects_event_boss_red));
        else
            panel.Add(CreateCell("???"));
        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_effects_event_boss_green))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_effects_event_boss_green));
        else
            panel.Add(CreateCell("???"));
        if (Game.Instance.CurrentRunState.DiscoveriesMade.Contains((int)Language.Phrase.help_trait_effects_event_boss_blue))
            panel.Add(GenerateFullRow(Language.Phrase.help_trait_effects_event_boss_blue));
        else
            panel.Add(CreateCell("???"));

        return panel;
    }

    public static VisualElement GenerateInfectionLevelPanel()
    {
        VisualElement panel = CreatePanel();
        panel.Add(CreateTitle(Language.Phrase.help_infection_level_title));

        panel.Add(GenerateFullRow(Language.Phrase.help_infection_level_red));
        panel.Add(GenerateFullRow(Language.Phrase.help_infection_level_green));
        panel.Add(GenerateFullRow(Language.Phrase.help_infection_level_blue));

        return panel;
    }

    public static VisualElement GenerateFullRow(Language.Phrase phrase)
    {
        VisualElement row = CreateRow();

        switch (phrase)
        {
            case Language.Phrase.help_trait_upgrades_red:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconToxicity));
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconToxicity));
                row.Add(CreateCell(phrase));
                break;
            case Language.Phrase.help_trait_upgrades_green:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconGrowth));
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconGrowth));
                row.Add(CreateCell(phrase));
                break;
            case Language.Phrase.help_trait_upgrades_blue:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconWater));
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconWater));
                row.Add(CreateCell(phrase));
                break;
            case Language.Phrase.help_trait_upgrades_area:
                row.Add(CreateUpgradeCell(Loader.Instance.UISprites.TraitUpgradeSize));
                row.Add(CreateCell(Language.Phrase.help_trait_upgrades_area));
                break;
            case Language.Phrase.help_trait_upgrades_amount:
                row.Add(CreateUpgradeCell(Loader.Instance.UISprites.TraitUpgradeAmount));
                row.Add(CreateCell(Language.Phrase.help_trait_upgrades_amount));
                break;
            case Language.Phrase.help_trait_upgrades_duration:
                row.Add(CreateUpgradeCell(Loader.Instance.UISprites.TraitUpgradeDuration));
                row.Add(CreateCell(Language.Phrase.help_trait_upgrades_duration));
                break;
            case Language.Phrase.help_trait_effects_event_flower_red:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconToxicity));
                row.Add(CreateCell(Language.Phrase.help_trait_effects_event_flower_red));
                break;
            case Language.Phrase.help_trait_effects_event_flower_green:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconGrowth));
                row.Add(CreateCell(Language.Phrase.help_trait_effects_event_flower_green));
                break;
            case Language.Phrase.help_trait_effects_event_flower_blue:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconWater));
                row.Add(CreateCell(Language.Phrase.help_trait_effects_event_flower_blue));
                break;
            case Language.Phrase.help_trait_effects_event_zombie_red:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconToxicity));
                row.Add(CreateCell(Language.Phrase.help_trait_effects_event_zombie_red));
                break;
            case Language.Phrase.help_trait_effects_event_zombie_green:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconGrowth));
                row.Add(CreateCell(Language.Phrase.help_trait_effects_event_zombie_green));
                break;
            case Language.Phrase.help_trait_effects_event_zombie_blue:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconWater));
                row.Add(CreateCell(Language.Phrase.help_trait_effects_event_zombie_blue));
                break;
            case Language.Phrase.help_trait_effects_event_boss_red:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconToxicity));
                row.Add(CreateCell(Language.Phrase.help_trait_effects_event_boss_red));
                break;
            case Language.Phrase.help_trait_effects_event_boss_green:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconGrowth));
                row.Add(CreateCell(Language.Phrase.help_trait_effects_event_boss_green));
                break;
            case Language.Phrase.help_trait_effects_event_boss_blue:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconWater));
                row.Add(CreateCell(Language.Phrase.help_trait_effects_event_boss_blue));
                break;
            case Language.Phrase.help_infection_level_red:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconToxicity));
                row.Add(CreateCell(Language.Phrase.help_infection_level_red));
                break;
            case Language.Phrase.help_infection_level_green:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconGrowth));
                row.Add(CreateCell(Language.Phrase.help_infection_level_green));
                break;
            case Language.Phrase.help_infection_level_blue:
                row.Add(CreateTraitCell(Loader.Instance.UISprites.TraitIconWater));
                row.Add(CreateCell(Language.Phrase.help_infection_level_blue));
                break;
        }

        return row;
    }

    public static Label CreateTitle(Language.Phrase phrase)
    {
        Label title = new(Language.Localise(phrase));
        title.AddToClassList("help_title");

        return title;
    }

    private static VisualElement CreateRow()
    {
        VisualElement row = new();
        row.AddToClassList("help_row");

        return row;
    }

    private static VisualElement CreatePanel()
    {
        VisualElement panel = new();
        panel.AddToClassList("help_panel");

        return panel;
    }

    private static Button CreateMenuBtn(Language.Phrase phrase)
    {
        Button btn = new(() =>
        {
            SelectedChapter = phrase;
            Generate();
        });
        btn.AddToClassList("btn_secondary");
        if (phrase == SelectedChapter)
            btn.AddToClassList("btn--active");
        btn.Add(CreateCell(phrase));

        return btn;
    }

    private static VisualElement CreateBlankMenuBtn()
    {
        VisualElement btn = new();
        btn.AddToClassList("btn_secondary");
        btn.Add(CreateCell("???"));

        return btn;
    }

    private static VisualElement CreateCell(Language.Phrase phrase)
    {
        return CreateCell(Language.Localise(phrase));
    }

    private static VisualElement CreateTraitCell(Sprite sprite)
    {
        VisualElement col = CreateCell(sprite);
        col.AddToClassList("help_trait_icon");

        return col;
    }
    private static VisualElement CreateUpgradeCell(Sprite sprite)
    {
        VisualElement col = CreateCell(sprite);
        col.AddToClassList("help_upgrade_icon");

        return col;
    }

    private static VisualElement CreateCell(string phrase)
    {
        Label col = new(phrase);
        col.AddToClassList("help_cell");

        return col;
    }

    private static VisualElement CreateCell(Sprite sprite)
    {
        VisualElement col = new();
        col.AddToClassList("help_cell");
        col.Add(new Image() { sprite = sprite });

        return col;
    }
}