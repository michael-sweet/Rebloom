using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Language
{
    public static Language Current;
    public string Name;
    public string[] Phrases = { };
    public enum Phrase
    {
        ContinueGame,
        NewGame,
        Exit,
        WishlistButton,
        Credits,
        CreditsDevelopmentDesign,
        CreditsGraphics,
        CreditsMusic,
        CreditsSoundEffects,
        Settings,
        InfectionLevelTitle,
        Unlocked,
        GameOver,
        GameWon,
        FlowersDiscovered,
        FlowersPicked,
        ZombiesKilled,
        IslandsCleared,
        Island,
        DemoFinishedTitle,
        DemoFinishedContent,
        help_controls_title,
        help_controls_movement_title,
        help_controls_pick_title,
        help_controls_pick_content,
        help_controls_plant_title,
        help_controls_plant_content,
        help_trait_effects_event_flower_title,
        help_trait_effects_event_flower_red,
        help_trait_effects_event_flower_green,
        help_trait_effects_event_flower_blue,
        help_trait_effects_event_zombie_title,
        help_trait_effects_event_zombie_red,
        help_trait_effects_event_zombie_green,
        help_trait_effects_event_zombie_blue,
        help_trait_effects_event_boss_title,
        help_trait_effects_event_boss_red,
        help_trait_effects_event_boss_green,
        help_trait_effects_event_boss_blue,
        help_trait_level_title,
        help_trait_upgrades_red,
        help_trait_upgrades_green,
        help_trait_upgrades_blue,
        help_trait_upgrades_title,
        help_trait_upgrades_area,
        help_trait_upgrades_amount,
        help_trait_upgrades_duration,
        help_infection_level_title,
        help_infection_level_red,
        help_infection_level_green,
        help_infection_level_blue,
        old_man_dialog_first_flower,
        old_man_dialog_zombies_spawn,
        old_man_dialog_boss_spawn,
        old_man_dialog_boss_killed,
        old_man_dialog_lighthouse,
    }
    public static readonly string DIR = "Languages/";
    public static readonly Dictionary<string, string> Map = new()
    {
        { "english", "English" },
        { "french", "Français" },
        { "german", "Deutsch" },
        { "italian", "Italiano" },
        { "koreana", "한국어" },
        { "spanish", "Español - España" },
        { "schinese", "简体中文" },
        { "tchinese", "繁體中文" },
        { "russian", "Русский" },
        { "thai", "ไทย" },
        { "japanese", "日本語" },
        { "portuguese", "Português" },
        { "polish", "Polski" },
        { "danish", "Dansk" },
        { "dutch", "Nederlands" },
        { "finnish", "Suomi" },
        { "norwegian", "Norsk" },
        { "swedish", "Svenska" },
        { "hungarian", "Magyar" },
        { "czech", "Čeština" },
        { "romanian", "Română" },
        { "turkish", "Türkçe" },
        { "brazilian", "Português - Brasil" },
        { "bulgarian", "Български" },
        { "greek", "Ελληνικά" },
        { "ukrainian", "Українська" },
        { "vietnamese", "Tiếng Việt" },
        { "latam", "Español - Latinoamérica" },
        { "indonesian", "Bahasa Indonesia" },
    };

    public static void Load(string language = null)
    {
        if (language == null)
            language = PlayerPrefs.GetString("language", "english");
        else
            PlayerPrefs.SetString("language", language);

        if (!Map.ContainsKey(language))
            language = new List<string>(Map.Keys)[0];

        Current = LoadFromFile(language);
    }

    public static Language LoadFromFile(string name)
    {
        string filepath = Path.Combine(DIR, name);
        TextAsset asset = Resources.Load<TextAsset>(filepath);
        if (asset != null)
        {
            return JsonUtility.FromJson<Language>(asset.text);
        }
        else
            return null;
    }

    public static string Localise(Phrase phrase)
    {
        if (Current == null || Current.Phrases.Length <= (int)phrase)
            return "TRANSLATION ERROR";

        return Current.Phrases[(int)phrase];
    }
}