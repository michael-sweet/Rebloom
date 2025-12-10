using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public static class SettingsUI
{
    public static VisualElement Generate(Action languageRefresh)
    {
        VisualElement panel = new();

        VisualElement musicVolume = new();
        musicVolume.AddToClassList("settings_row");
        Image musicIcon = new() { sprite = Loader.Instance.UISprites.MusicIcon };
        Slider musicVolumeSlider = new()
        {
            value = AudioManager.Instance.MusicVolume,
            lowValue = 0,
            highValue = 1
        };
        musicVolumeSlider.AddToClassList("settings_control");
        musicVolumeSlider.RegisterValueChangedCallback(e =>
        {
            AudioManager.Instance.SetMusicVolume(e.newValue);
            PlayerPrefs.SetFloat("music_volume", e.newValue);
        });
        musicVolume.Add(musicIcon);
        musicVolume.Add(musicVolumeSlider);
        panel.Add(musicVolume);

        VisualElement soundsVolume = new();
        soundsVolume.AddToClassList("settings_row");
        Image soundsIcon = new() { sprite = Loader.Instance.UISprites.SoundsIcon };
        Slider soundsVolumeSlider = new()
        {
            value = AudioManager.Instance.SoundsVolume,
            lowValue = 0,
            highValue = 1
        };
        soundsVolumeSlider.AddToClassList("settings_control");
        soundsVolumeSlider.RegisterValueChangedCallback(e =>
        {
            AudioManager.Instance.SetSoundsVolume(e.newValue);
            PlayerPrefs.SetFloat("sound_volume", e.newValue);
        });
        soundsVolume.Add(soundsIcon);
        soundsVolume.Add(soundsVolumeSlider);
        panel.Add(soundsVolume);

        panel.Add(GenerateLanguageSelector(languageRefresh));

        return panel;
    }

    public static VisualElement GenerateLanguageSelector(Action refresh)
    {
        List<string> list = Language.Map.Keys.ToList();
        string selected = PlayerPrefs.GetString("language", "english");
        int selectedPos = list.IndexOf(selected);
        static string format(string key) => Language.Map.GetValueOrDefault(key, "");
        DropdownField input = new(
            choices: list,
            defaultValue: selected,
            formatListItemCallback: format,
            formatSelectedValueCallback: format
        );
        input.RegisterValueChangedCallback(e =>
        {
            Language.Load(e.newValue);
            refresh();
        });

        return input;
    }
}