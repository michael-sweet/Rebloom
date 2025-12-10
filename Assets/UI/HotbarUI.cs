using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public static class HotbarUI
{
    public static VisualElement Container;
    public static VisualElement ItemsContainer;

    public static VisualElement Generate()
    {
        if (ItemsContainer == null)
        {
            Container = new();
            Container.AddToClassList("hotbar_container_inner");
            ItemsContainer = new();
            ItemsContainer.AddToClassList("hotbar_items");
        }

        Container.Clear();
        ItemsContainer.Clear();

        VisualElement spacer = new();
        spacer.AddToClassList("hotbar_end");
        Container.Add(spacer);

        Container.Add(ItemsContainer);
        for (int i = 0; i < Game.Instance.MaxHotbar; i++)
        {
            int index = i;
            if (Game.Instance.SeedHotbar.TryGetValue(i, out SeedType seed))
            {
                ItemsContainer.Add(ItemUI.Generate(
                    seed: seed,
                    canHover: true,
                    leftClick: () =>
                    {
                        if (!RootUI.Instance.InventoryOpen)
                        {
                            Game.Instance.SeedHotbarSelection = index;
                            UpdateHotbarSelected();
                        }
                        else if (RootUI.Instance.HasGrabbedItem)
                        {
                            if (!Game.Instance.SeedCollection.TryGetValue(RootUI.Instance.GrabbedSeed, out int count) || count <= 0)
                                return;

                            for (int i = 0; i < Game.Instance.MaxHotbar; i++)
                            {
                                if (Game.Instance.SeedHotbar.TryGetValue(i, out SeedType seedType) && seedType == RootUI.Instance.GrabbedSeed)
                                {
                                    Game.Instance.SeedHotbar.Remove(i);
                                }
                            }
                            Game.Instance.SeedHotbar[index] = RootUI.Instance.GrabbedSeed;
                            RootUI.Instance.ClearGrabbedItem();
                            Generate();
                        }
                        else
                        {
                            Game.Instance.SeedHotbar.Remove(i);
                            RootUI.Instance.RenderGrabbedItem(seed);
                            Generate();
                        }
                    },
                    rightClick: () =>
                    {
                        Game.Instance.SeedHotbar.Remove(index);
                        Generate();
                    }
                ));
            }
            else
            {
                ItemsContainer.Add(ItemUI.Generate(
                    leftClick: () =>
                    {
                        if (RootUI.Instance.HasGrabbedItem)
                        {
                            if (!Game.Instance.SeedCollection.TryGetValue(RootUI.Instance.GrabbedSeed, out int count) || count <= 0)
                                return;

                            for (int i = 0; i < Game.Instance.MaxHotbar; i++)
                            {
                                if (Game.Instance.SeedHotbar.TryGetValue(i, out SeedType seedType) && seedType == RootUI.Instance.GrabbedSeed)
                                {
                                    Game.Instance.SeedHotbar.Remove(i);
                                }
                            }
                            Game.Instance.SeedHotbar[index] = RootUI.Instance.GrabbedSeed;
                            Generate();
                            RootUI.Instance.ClearGrabbedItem();
                        }
                        else if (!RootUI.Instance.InventoryOpen)
                        {
                            Game.Instance.SeedHotbarSelection = index;
                            UpdateHotbarSelected();
                        }
                    }
                ));
            }
        }

        Button inventoryBtn;
        VisualElement inventoryBtnContainer = new();

        inventoryBtn = new(Background.FromSprite(RootUI.Instance.InventoryOpen ? Loader.Instance.UISprites.InventoryOpenIcon : Loader.Instance.UISprites.InventoryIcon), () =>
        {
            if (RootUI.Instance.InventoryOpen)
            {
                RootUI.Instance.RenderMainGameplay();
            }
            else
            {
                RootUI.Instance.RenderIngameMenu();
            }
        });
        inventoryBtn.AddToClassList("btn_secondary");
        inventoryBtn.AddToClassList("btn_icon");
        inventoryBtnContainer.Add(inventoryBtn);

        inventoryBtnContainer.AddToClassList("inventory_btn_container");
        inventoryBtnContainer.AddToClassList("hotbar_end");
        Container.Add(inventoryBtnContainer);

        UpdateHotbarSelected();

        return Container;
    }

    public static void UpdateHotbarSelected()
    {
        for (int i = 0; i < ItemsContainer.childCount; i++)
        {
            VisualElement item = ItemsContainer[i];
            if (Game.Instance.SeedHotbarSelection == i && !RootUI.Instance.InventoryOpen && !Game.Instance.IsLighthouse)
            {
                item.EnableInClassList("hotbar_item_selected", true);
            }
            else
            {
                item.EnableInClassList("hotbar_item_selected", false);
            }
        }
    }
}