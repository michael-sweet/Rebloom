using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class LanguageFiles
{
    [MenuItem("Assets/Custom/CreateLanguageTemplate")]
    public static void CreateTemplate()
    {
        Array values = Enum.GetValues(typeof(Language.Phrase));
        List<string> newPhrases = new();
        foreach (Language.Phrase phrase in values)
            newPhrases.Add(phrase.ToString());

        Language template = Language.LoadFromFile("template");
        if (template != null)
        {
            List<string> templatePhrases = new(template.Phrases);
            for (int i = templatePhrases.Count; i < newPhrases.Count; i++)
                templatePhrases.Add(newPhrases[i]);
            template.Phrases = templatePhrases.ToArray();
        }
        else
        {
            template = new()
            {
                Name = "English",
                Phrases = newPhrases.ToArray()
            };
        }

        File.WriteAllTextAsync(Path.Combine("Assets/Resources/" + Language.DIR, "template.json"), JsonUtility.ToJson(template, true));
    }

    [MenuItem("Assets/Custom/UpdateLanguageFilesFromTemplate")]
    public static void UpdateFilesFromTemplate()
    {
        Language template = Language.LoadFromFile("template");
        foreach ((string name, string display) in Language.Map)
        {
            Language current = Language.LoadFromFile(name);
            current ??= new();

            List<string> phrases = new(current.Phrases);
            for (int i = current.Phrases.Length; i < template.Phrases.Length; i++)
                phrases.Add(template.Phrases[i]);

            current.Name = display;
            current.Phrases = phrases.ToArray();

            string path = Path.Combine("Assets/Resources/" + Language.DIR, name + ".json");
            File.WriteAllTextAsync(path, JsonUtility.ToJson(current, true));
        }
    }
}