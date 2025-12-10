using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public static class ItemUI
{
    public static VisualElement Generate
    (
        SeedType seed = null,
        Sprite Icon = null,
        Action leftClick = null,
        Action rightClick = null,
        bool includeCount = true,
        bool canHover = false
    )
    {
        Button item = new();
        item.AddToClassList("inventory_item");
        VisualElement selected = new();
        selected.AddToClassList("hotbar_selected");
        item.Add(selected);

        if (seed != null)
        {
            if (Game.Instance.SeedsDiscovered.Contains(seed))
            {
                Sprite flowerSprite = seed.Flower.sprite;
                VisualElement imgContainer = new();
                imgContainer.AddToClassList("item_sprite_container");
                Image img = new() { sprite = flowerSprite };
                img.style.width = flowerSprite.rect.size.x;
                img.style.height = flowerSprite.rect.size.y;
                imgContainer.Add(img);
                item.Add(imgContainer);
            }
            else
            {
                item.Add(new Image() { sprite = Loader.Instance.UISprites.SeedUndiscoveredIcon });
            }

            foreach (SeedType.TraitType traitType in Enum.GetValues(typeof(SeedType.TraitType)))
            {
                VisualElement traitContainer = new();
                for (int k = 0; k < seed.Traits[(int)traitType]; k++)
                {
                    Image traitIcon = new() { sprite = GetTraitSprite(seed, traitType, k) };
                    traitIcon.AddToClassList("trait_icon");
                    traitContainer.Add(traitIcon);
                }
                traitContainer.AddToClassList("trait_container");
                traitContainer.AddToClassList("trait_container_" + ((int)traitType + 1));
                item.Add(traitContainer);
            }

            if (includeCount && Game.Instance.SeedCollection.ContainsKey(seed))
            {
                Label itemCount = new() { text = Game.Instance.SeedCollection[seed].ToString() };
                itemCount.AddToClassList("hotbar_item_count");
                item.Add(itemCount);
            }
        }
        else if (Icon != null)
        {
            item.Add(new Image() { sprite = Icon });
        }

        if (canHover)
        {
            item.AddToClassList("inventory_item_has_hover");
        }

        item.clickable.activators.Add(new ManipulatorActivationFilter { button = MouseButton.RightMouse });
        item.clickable.clickedWithEventInfo += e =>
        {
            PointerUpEvent pointerEventData = e as PointerUpEvent;
            if (pointerEventData.button == 0)
                leftClick?.Invoke();
            else
                rightClick?.Invoke();
        };

        return item;
    }

    public static Sprite GetTraitSprite(SeedType seed, SeedType.TraitType traitType, int position)
    {
        if (Game.Instance.GetTotalTraitUpgrades(seed, traitType) > position)
            return GetUpgradedTraitSprite(traitType);
        else
            return GetEnabledTraitSprite(traitType);
    }

    public static Sprite GetEnabledTraitSprite(SeedType.TraitType traitType)
    {
        return traitType switch
        {
            SeedType.TraitType.Blue => Loader.Instance.UISprites.TraitIconWater,
            SeedType.TraitType.Green => Loader.Instance.UISprites.TraitIconGrowth,
            SeedType.TraitType.Red => Loader.Instance.UISprites.TraitIconToxicity,
            _ => null,
        };
    }

    public static Sprite GetDisabledTraitSprite(SeedType.TraitType traitType)
    {
        return traitType switch
        {
            SeedType.TraitType.Blue => Loader.Instance.UISprites.TraitIconWaterDisabled,
            SeedType.TraitType.Green => Loader.Instance.UISprites.TraitIconGrowthDisabled,
            SeedType.TraitType.Red => Loader.Instance.UISprites.TraitIconToxicityDisabled,
            _ => null,
        };
    }

    public static Sprite GetUpgradedTraitSprite(SeedType.TraitType traitType)
    {
        return traitType switch
        {
            SeedType.TraitType.Blue => Loader.Instance.UISprites.TraitIconWaterUpgraded,
            SeedType.TraitType.Green => Loader.Instance.UISprites.TraitIconGrowthUpgraded,
            SeedType.TraitType.Red => Loader.Instance.UISprites.TraitIconToxicityUpgraded,
            _ => null,
        };
    }
}