using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public static class NewSeedUI
{
    public static VisualElement Generate(SeedType seedType, List<SeedType> parents = null)
    {
        VisualElement panel = new();
        panel.AddToClassList("popup_panel");

        VisualElement newSeedContainer = new();
        newSeedContainer.AddToClassList("new_seed_bg");
        VisualElement newSeed = ItemUI.Generate(
            seed: seedType,
            leftClick: () =>
            {
                RootUI.Instance.RenderMainGameplay();
            },
            includeCount: false,
            canHover: true
        );
        newSeedContainer.RegisterCallback<TransitionEndEvent>(e =>
            newSeedContainer.ToggleInClassList("new_seed_bg_alt")
        );
        newSeedContainer.RegisterCallbackOnce<GeometryChangedEvent>(e =>
            newSeedContainer.ToggleInClassList("new_seed_bg_alt")
        );

        newSeedContainer.Add(newSeed);
        panel.Add(newSeedContainer);

        if (parents != null)
        {
            Image arrow = new() { sprite = parents.Count == 1 ? Loader.Instance.UISprites.SeedMutatedIcon : Loader.Instance.UISprites.SeedCrossedIcon };
            arrow.AddToClassList("new_seed_arrow");
            panel.Add(arrow);

            if (parents.Count == 1)
            {
                panel.Add(ItemUI.Generate(seed: parents[0], includeCount: false));
            }
            else
            {
                VisualElement parentElement = new();
                parentElement.AddToClassList("popup_seed_cross");
                parentElement.Add(ItemUI.Generate(seed: parents[0], includeCount: false));
                parentElement.Add(ItemUI.Generate(seed: parents[1], includeCount: false));
                panel.Add(parentElement);
            }
        }

        return panel;
    }
}