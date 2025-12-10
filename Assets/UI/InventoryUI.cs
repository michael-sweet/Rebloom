using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public static class InventoryUI
{
    public static VisualElement Container;
    private static List<int?> TraitFilters = new();
    public static SeedType SeedExamining = null;
    public static SeedType.TraitType? TraitUpgrading;
    public static float ScrollPosition = 0;
    public static VisualElement SeedEffectDiagramContainer;

    public static void Init()
    {
        if (Container == null)
        {
            Container = new();
            Container.AddToClassList("inventory_container");
            TraitFilters = new();
            for (int i = 0; i < Loader.Instance.TraitCount; i++)
                TraitFilters.Add(null);
        }

        Container.Clear();
    }

    public static VisualElement GenerateInventory()
    {
        Init();

        Container.Add(GenerateInventoryContents());

        return Container;
    }

    private static VisualElement GenerateInventoryContents()
    {
        VisualElement container = new();
        container.AddToClassList("inventory_contents_container");

        VisualElement filterContainer = new();
        filterContainer.AddToClassList("filter_container");
        container.Add(filterContainer);
        filterContainer.Add(GenerateTraitFilters());

        ScrollView scrollView = new(ScrollViewMode.Vertical);
        scrollView.AddToClassList("inventory_list");
        scrollView.contentViewport.AddToClassList("inventory_viewport");
        container.Add(scrollView);
        scrollView.verticalScroller.value = ScrollPosition;
        scrollView.verticalScroller.valueChanged += scroll => ScrollPosition = scroll;
        List<SeedType> currentSeeds = FilterSeedTraits(new(Game.Instance.SeedCollection.Keys));
        SortSeeds(currentSeeds);
        scrollView.Add(GenerateInventorySlots(FilterHybridTypes(currentSeeds)));

        VisualElement pureContainer = GenerateInventorySlots(FilterPureTypes(new(Game.Instance.SeedCollection.Keys)));
        pureContainer.AddToClassList("pure_seeds_viewport");
        pureContainer.AddToClassList("inventory_viewport");
        container.Add(pureContainer);

        return container;
    }

    private static List<SeedType> FilterHybridTypes(List<SeedType> seeds)
    {
        List<SeedType> hybrids = new();
        SeedType firstSeedType = Game.Instance.Traits2SeedType(new[] {0, 0, 0});
        foreach (SeedType seedType in seeds)
            if (!SeedType.IsSingleTraitSeed(seedType.Traits) && seedType != firstSeedType)
                hybrids.Add(seedType);
        
        return hybrids;
    }

    private static List<SeedType> FilterPureTypes(List<SeedType> seeds)
    {
        List<SeedType> hybrids = new();
        SeedType firstSeedType = Game.Instance.Traits2SeedType(new[] {0, 0, 0});
        foreach (SeedType seedType in seeds)
            if (SeedType.IsSingleTraitSeed(seedType.Traits) || seedType == firstSeedType)
                hybrids.Add(seedType);
        
        return hybrids;
    }

    public static VisualElement GenerateExamineSeed()
    {
        Init();

        VisualElement column = new();
        column.AddToClassList("ingame_menu_column_right");
        Container.Add(column);

        VisualElement contentContainer = new();
        contentContainer.AddToClassList("action_item_slot_container");
        column.Add(contentContainer);
        ScrollView scrollViewMutations = new(ScrollViewMode.Vertical);
        scrollViewMutations.AddToClassList("inventory_list");
        VisualElement scrollViewContainer = new();
        scrollViewContainer.Add(scrollViewMutations);
        contentContainer.Add(scrollViewContainer);
        ScrollView scrollViewCrossMutations = new(ScrollViewMode.Vertical);
        scrollViewCrossMutations.AddToClassList("inventory_list");
        scrollViewContainer = new();
        scrollViewContainer.Add(scrollViewCrossMutations);
        contentContainer.Add(scrollViewContainer);

        List<SeedType> mutations = new();
        List<SeedType> crossMutations = new();
        if (SeedExamining != null)
        {
            mutations = SeedExamining.GetPotentialChildren();
            crossMutations = new(SeedExamining.GetSeedCrossMutationChildren().Keys);
        }
        Image mutateIcon = new() { sprite = Loader.Instance.UISprites.SeedMutatedIcon };
        scrollViewMutations.Add(GenerateMutationPanel(mutations, mutateIcon));

        Image crossIcon = new() { sprite = Loader.Instance.UISprites.SeedCrossedIcon };
        scrollViewCrossMutations.Add(GenerateMutationPanel(crossMutations, crossIcon));

        VisualElement container = new();
        container.AddToClassList("seed_examine_bottom");
        column.Add(container);
        if (Game.Instance.CurrentRunState.IslandsCompleted > 0)
            container.Add(GenerateSeedDetails(SeedExamining));
        else
            container.Add(GenerateSeedDetails(null));
        VisualElement examineItemSlotContainer = new();
        examineItemSlotContainer.AddToClassList("examine_item_slot_container");
        examineItemSlotContainer.Add(GenerateExamineItemSlot());
        container.Add(examineItemSlotContainer);
        container.Add(GenerateUpgradeDetails(SeedExamining));

        column = new();
        column.AddToClassList("ingame_menu_column_left");
        Container.Add(column);
        column.Add(GenerateInventoryContents());

        return Container;
    }

    private static VisualElement GenerateSeedDetails(SeedType seedType)
    {
        VisualElement container = new();
        container.AddToClassList("seed_details");
        if (seedType == null || seedType == Game.Instance.Traits2SeedType(new int[] { 0, 0, 0 }))
            return container;

        VisualElement row = new();
        row.AddToClassList("upgrade_details_row");
        container.Add(row);
        foreach (SeedType.UpgradeType upgradeType in Enum.GetValues(typeof(SeedType.UpgradeType)))
            row.Add(new Image() { sprite = SeedType.GetUpgradeSprite(upgradeType) });
        row.Add(new Image());
        foreach (int traitType in Enum.GetValues(typeof(SeedType.TraitType)))
        {
            if (seedType.Traits[traitType] > 0)
            {
                row = new();
                container.Add(row);
                row.AddToClassList("upgrade_details_row");
                foreach (SeedType.UpgradeType upgradeType in Enum.GetValues(typeof(SeedType.UpgradeType)))
                    row.Add(new Label(seedType.GetUpgradedTraitValue(upgradeType, (SeedType.TraitType)traitType).ToString()));
                Image traitImg = new() { sprite = ItemUI.GetEnabledTraitSprite((SeedType.TraitType)traitType) };
                traitImg.AddToClassList("upgrade_details_trait");
                row.Add(traitImg);
            }
        }

        return container;
    }

    private static VisualElement GenerateUpgradeDetails(SeedType seedType)
    {
        VisualElement container = new();
        container.AddToClassList("upgrade_details");
        if (seedType == null)
            return container;

        Dictionary<SeedType.UpgradeType, int>[] seedUpgrades = Game.Instance.SeedUpgrades.GetValueOrDefault(seedType, new Dictionary<SeedType.UpgradeType, int>[3]);
        foreach (int traitType in Enum.GetValues(typeof(SeedType.TraitType)))
        {
            if (seedUpgrades[traitType] != null)
            {
                VisualElement row = new();
                row.AddToClassList("upgrade_details_row");
                container.Add(row);
                Image traitImg = new() { sprite = ItemUI.GetEnabledTraitSprite((SeedType.TraitType)traitType) };
                traitImg.AddToClassList("upgrade_details_trait");
                row.Add(traitImg);
                foreach ((SeedType.UpgradeType upgradeType, int value) in seedUpgrades[traitType])
                    for (int v = 0; v < value; v++)
                        row.Add(new Image() { sprite = SeedType.GetUpgradeSprite(upgradeType) });
            }
        }

        return container;
    }

    private static Button CreateUpgradeBtn(SeedType.TraitType traitType, SeedType.UpgradeType upgradeType)
    {
        Button btn = new(() =>
        {
            if (TryUseDna(50))
            {
                Game.Instance.AddTraitUpgrade(SeedExamining, traitType, upgradeType);
                AudioManager.Instance.PlayNewSeed = true;
                GenerateUpgradeSeed();
                HotbarUI.Generate();
            }
        });
        btn.AddToClassList("btn_secondary");
        btn.AddToClassList("upgrade_btn");
        btn.Add(new Image() { sprite = SeedType.GetUpgradeSprite(upgradeType) });
        Language.Phrase? phrase = null;
        switch (upgradeType)
        {
            case SeedType.UpgradeType.Amount:
                phrase = Language.Phrase.help_trait_upgrades_amount;
                break;
            case SeedType.UpgradeType.Size:
                phrase = Language.Phrase.help_trait_upgrades_area;
                break;
            case SeedType.UpgradeType.Duration:
                phrase = Language.Phrase.help_trait_upgrades_duration;
                break;
        }
        if (phrase is not null)
        {
            Label phraseLabel = new(Language.Localise((Language.Phrase)phrase));
            phraseLabel.AddToClassList("upgrade_phrase_label");
            btn.Add(phraseLabel);
            
        }
        btn.Add(new Label(SeedExamining.GetUpgradedTraitValue(upgradeType, traitType).ToString()));
        Image dnaArrow = new() { sprite = Loader.Instance.UISprites.SeedMutatedIcon };
        dnaArrow.AddToClassList("dna_arrow");
        btn.Add(dnaArrow);
        btn.Add(new Label(SeedExamining.GetUpgradedTraitValue(upgradeType, traitType, true).ToString()));

        return btn;
    }

    private static bool TryUseDna(int amount)
    {
        if (Game.Instance.CurrentRunState.DnaCount >= amount)
        {
            Game.Instance.CurrentRunState.DnaCount -= amount;
            return true;
        }

        return false;
    }

    private static VisualElement GenerateSeedEffectDiagram()
    {
        SeedEffectDiagramContainer.Clear();
        if (TraitUpgrading == null)
            return SeedEffectDiagramContainer;
        SeedType.TraitType traitType = (SeedType.TraitType)TraitUpgrading;
        SeedType seedType = SeedExamining;
        int strength = (int)seedType.GetTraitAmountValue(traitType);
        int radius = (int)seedType.GetTraitRadiusValue(traitType);
        List<Vector2Int> area = Helper.GetCircularArea(Vector2Int.zero, radius, strength);
        List<Vector2Int> totalArea = Helper.GetCircularArea(Vector2Int.zero, radius);

        for (int x = -radius; x <= radius; x++)
        {
            VisualElement column = new();
            SeedEffectDiagramContainer.Add(column);
            for (int y = -radius; y <= radius; y++)
            {
                VisualElement pixel = new();
                column.Add(pixel);
                if (totalArea.Contains(new(x, y)))
                    pixel.AddToClassList("effect_diagram_pixel");
                if (area.Contains(new(x, y)))
                {
                    switch (traitType)
                    {
                        case SeedType.TraitType.Red:
                            pixel.style.backgroundColor = ParticleManager.Red;
                            break;
                        case SeedType.TraitType.Green:
                            pixel.style.backgroundColor = ParticleManager.Green;
                            break;
                        case SeedType.TraitType.Blue:
                            pixel.style.backgroundColor = ParticleManager.Blue;
                            break;
                    }
                }
            }
        }
        Button flower = new(Background.FromSprite(SeedExamining.Flower.sprite), () => GenerateSeedEffectDiagram());
        flower.AddToClassList("diagram_flower");
        flower.style.width = Length.Pixels(SeedExamining.Flower.sprite.rect.width);
        flower.style.height = Length.Pixels(SeedExamining.Flower.sprite.rect.height);
        flower.style.translate = new StyleTranslate(new Translate(-SeedExamining.Flower.sprite.pivot.x + 8, SeedExamining.Flower.sprite.pivot.y + 8));
        SeedEffectDiagramContainer.Add(flower);

        return SeedEffectDiagramContainer;
    }

    public static VisualElement GenerateUpgradeSeed()
    {
        Init();

        VisualElement column = new();
        column.AddToClassList("ingame_menu_column_right");
        Container.Add(column);

        VisualElement contentContainer = RootUI.GenerateContainer("action_item_slot_container");
        contentContainer.AddToClassList("action_item_slot_container--rows");
        contentContainer.AddToClassList("seed_upgrade_and_diagram_container");
        column.Add(contentContainer);

        if (SeedExamining != null)
        {
            contentContainer.Add(GenerateSeedEffectDiagram());

            VisualElement upgradeBtnContainer = new();
            upgradeBtnContainer.AddToClassList("upgrade_seed_btn_container");
            contentContainer.Add(upgradeBtnContainer);

            Dictionary<SeedType.UpgradeType, int>[] seedUpgrades = Game.Instance.SeedUpgrades.GetValueOrDefault(SeedExamining, new Dictionary<SeedType.UpgradeType, int>[3]);

            foreach (int traitType in Enum.GetValues(typeof(SeedType.TraitType)))
            {
                if (SeedExamining.Traits[traitType] > 0)
                {
                    if (TraitUpgrading == (SeedType.TraitType)traitType)
                    {
                        bool hasUpgrades = SeedExamining.Traits[traitType] > 0 && Game.Instance.GetTotalTraitUpgrades(SeedExamining, (SeedType.TraitType)traitType) < SeedExamining.Traits[traitType];
                        VisualElement traitColumn = RootUI.GenerateContainer("upgrade_panel");
                        VisualElement traitUpgrades = RootUI.GenerateContainer("upgrade_btns");
                        VisualElement traitContainer = RootUI.GenerateContainer("upgrade_traits");
                        VisualElement existingUpgrades = RootUI.GenerateContainer("existing_upgrades");
                        if (hasUpgrades)
                            traitColumn.Add(GenerateDNACount(50));
                        traitColumn.Add(traitUpgrades);
                        traitColumn.Add(existingUpgrades);
                        traitColumn.Add(traitContainer);
                        upgradeBtnContainer.Add(traitColumn);

                        for (int i = 0; i < SeedExamining.Traits[traitType]; i++)
                            traitContainer.Add(new Image() { sprite = ItemUI.GetTraitSprite(SeedExamining, (SeedType.TraitType)traitType, i) });
                        if (seedUpgrades[traitType] != null)
                            foreach ((SeedType.UpgradeType upgradeType, int value) in seedUpgrades[traitType])
                                for (int v = 0; v < value; v++)
                                    existingUpgrades.Add(new Image() { sprite = SeedType.GetUpgradeSprite(upgradeType) });

                        if (hasUpgrades)
                            foreach (SeedType.UpgradeType upgradeType in Enum.GetValues(typeof(SeedType.UpgradeType)))
                                traitUpgrades.Add(CreateUpgradeBtn((SeedType.TraitType)traitType, upgradeType));
                    }
                    else
                    {
                        Button selectTraitBtn = new(() =>
                        {
                            TraitUpgrading = (SeedType.TraitType)traitType;
                            GenerateUpgradeSeed();
                        });
                        selectTraitBtn.AddToClassList("btn_secondary");
                        selectTraitBtn.AddToClassList("upgrade_panel_collapsed");
                        for (int i = 0; i < SeedExamining.Traits[traitType]; i++)
                        {
                            Image traitImg = new() { sprite = ItemUI.GetTraitSprite(SeedExamining, (SeedType.TraitType)traitType, i) };
                            traitImg.AddToClassList("upgrade_panel_collapsed_trait_icon");
                            selectTraitBtn.Add(traitImg);
                        }
                        upgradeBtnContainer.Add(selectTraitBtn);
                    }
                }
            }
        }

        column.Add(GenerateDNACount());

        VisualElement container = new();
        container.AddToClassList("seed_examine_bottom");
        column.Add(container);
        container.Add(GenerateSeedDetails(SeedExamining));
        VisualElement examineItemSlotContainer = new();
        examineItemSlotContainer.AddToClassList("examine_item_slot_container");
        examineItemSlotContainer.Add(GenerateUpgradeItemSlot());
        container.Add(examineItemSlotContainer);
        container.Add(GenerateUpgradeDetails(null));
        column = new();
        column.AddToClassList("ingame_menu_column_left");
        Container.Add(column);
        column.Add(GenerateInventoryContents());

        return Container;
    }

    public static VisualElement GenerateRecycleSeed()
    {
        Init();

        VisualElement column = new();
        column.AddToClassList("ingame_menu_column_right");
        Container.Add(column);

        Button CreateBtn(int amount)
        {
            float dnaMultiplier = Loader.Instance.Balance.SeedRecycleBulkMultiplier * (SeedExamining.Traits[0] + SeedExamining.Traits[1] + SeedExamining.Traits[2]);
            int dnaTotal = Mathf.FloorToInt(amount * dnaMultiplier);
            Button btn = new(() =>
            {
                if (Game.Instance.SeedCollection[SeedExamining] - amount >= 0)
                {
                    Game.Instance.SeedCollection[SeedExamining] -= amount;
                    Game.Instance.CurrentRunState.DnaCount += dnaTotal;
                    AudioManager.Instance.PlayNewSeed = true;
                }
                if (Game.Instance.SeedCollection[SeedExamining] <= 0)
                {
                    for (int i = 0; i < Game.Instance.MaxHotbar; i++)
                        if (Game.Instance.SeedHotbar.TryGetValue(i, out SeedType seedType) && seedType == SeedExamining)
                            Game.Instance.SeedHotbar.Remove(i);
                    HotbarUI.Generate();
                    SeedExamining = null;
                }
                GenerateRecycleSeed();
            });
            VisualElement countContainer = new();
            countContainer.AddToClassList("recycle_btn--count");
            btn.Add(countContainer);
            countContainer.Add(new Label(amount.ToString()));
            Image dnaArrow = new() { sprite = Loader.Instance.UISprites.SeedMutatedIcon };
            dnaArrow.AddToClassList("dna_arrow");
            VisualElement dnaArrowContainer = new();
            dnaArrowContainer.AddToClassList("recycle_btn--arrow");
            dnaArrowContainer.Add(dnaArrow);
            btn.Add(dnaArrowContainer);
            VisualElement dnaCount = new();
            dnaCount.AddToClassList("dna_count");
            dnaCount.AddToClassList("recycle_btn--dna_count");
            btn.Add(dnaCount);
            dnaCount.Add(new Label(dnaTotal.ToString()));
            dnaCount.Add(new Image() { sprite = Loader.Instance.UISprites.RecycleSeedIcon });
            btn.AddToClassList("recycle_btn");
            btn.AddToClassList("btn_secondary");
            return btn;
        }

        VisualElement contentContainer = new();
        column.Add(contentContainer);

        if (SeedExamining != null)
        {
            contentContainer.AddToClassList("recycle_slot_container");

            int count = Game.Instance.SeedCollection[SeedExamining];
            if (count > 1)
                contentContainer.Add(CreateBtn(1));
            if (count > 5)
                contentContainer.Add(CreateBtn(5));
            if (count > 10)
                contentContainer.Add(CreateBtn(10));
            if (count > 0)
                contentContainer.Add(CreateBtn(count));
        }


        VisualElement filterContainer = new();
        column.Add(filterContainer);
        VisualElement examineItemSlotContainer = new();
        examineItemSlotContainer.AddToClassList("examine_item_slot_container");
        examineItemSlotContainer.Add(GenerateRecycleItemSlot());
        filterContainer.Add(examineItemSlotContainer);

        column.Add(GenerateDNACount());

        column = new();
        column.AddToClassList("ingame_menu_column_left");
        Container.Add(column);
        column.Add(GenerateInventoryContents());

        return Container;
    }

    private static VisualElement GenerateDNACount()
    {
        return GenerateDNACount(Game.Instance.CurrentRunState.DnaCount);
    }

    private static VisualElement GenerateDNACount(int count)
    {
        VisualElement dnaCount = new();
        dnaCount.AddToClassList("dna_count");
        dnaCount.Add(new Label(count.ToString()));
        dnaCount.Add(new Image() { sprite = Loader.Instance.UISprites.RecycleSeedIcon });
        return dnaCount;
    }

    private static VisualElement GenerateMutationPanel(List<SeedType> seeds, Image icon)
    {
        VisualElement seedsFromContainer = new();
        seedsFromContainer.AddToClassList("inventory_viewport");

        if (seeds.Count > 0)
        {
            SortSeeds(seeds);
            seedsFromContainer.Add(GenerateInventorySlots(seeds));
        }

        VisualElement iconContainer = new();
        iconContainer.AddToClassList("mutation_panel_icon_container");
        iconContainer.Add(icon);
        seedsFromContainer.Add(iconContainer);


        return seedsFromContainer;
    }

    public static VisualElement GenerateInventorySlots(List<SeedType> seeds)
    {
        VisualElement contentContainer = new();
        contentContainer.AddToClassList("inventory_list_content");

        foreach (SeedType seed in seeds)
        {
            bool canGrab = Game.Instance.SeedCollection.ContainsKey(seed) && Game.Instance.SeedCollection[seed] > 0;
            contentContainer.Add(ItemUI.Generate(
                seed: seed,
                leftClick: () => { if (canGrab) RootUI.Instance.RenderGrabbedItem(seed); },
                canHover: canGrab
            ));
        }

        return contentContainer;
    }

    private static VisualElement GenerateExamineItemSlot()
    {
        VisualElement slot = ItemUI.Generate(
            seed: SeedExamining,
            canHover: SeedExamining != null,
            leftClick: () =>
            {
                if (RootUI.Instance.HasGrabbedItem)
                {
                    SeedExamining = RootUI.Instance.GrabbedSeed;
                    TraitUpgrading = null;
                    RootUI.Instance.ClearGrabbedItem();
                    RootUI.Instance.RenderIngameMenu(IngameMenuUI.Tab.ExaminedSeed);
                }
                else if (SeedExamining != null)
                {
                    SeedType grabbed = SeedExamining;
                    RootUI.Instance.RenderGrabbedItem(grabbed);
                }
            },
            rightClick: () =>
            {
                if (SeedExamining != null)
                {
                    SeedExamining = null;
                    RootUI.Instance.RenderIngameMenu();
                }
            }
        );
        slot.AddToClassList("hotbar_item_selected");

        return slot;
    }

    private static VisualElement GenerateUpgradeItemSlot()
    {
        VisualElement slot = ItemUI.Generate(
            seed: SeedExamining,
            canHover: SeedExamining != null,
            leftClick: () =>
            {
                if (RootUI.Instance.HasGrabbedItem)
                {
                    SeedExamining = RootUI.Instance.GrabbedSeed;
                    TraitUpgrading = null;
                    RootUI.Instance.ClearGrabbedItem();
                    RootUI.Instance.RenderIngameMenu(IngameMenuUI.Tab.UpgradeSeed);
                }
                else if (SeedExamining != null)
                {
                    SeedType grabbed = SeedExamining;
                    RootUI.Instance.RenderGrabbedItem(grabbed);
                }
            },
            rightClick: () =>
            {
                if (SeedExamining != null)
                {
                    SeedExamining = null;
                    RootUI.Instance.RenderIngameMenu();
                }
            }
        );
        slot.AddToClassList("hotbar_item_selected");

        return slot;
    }

    private static VisualElement GenerateRecycleItemSlot()
    {
        VisualElement slot = ItemUI.Generate(
            seed: SeedExamining,
            canHover: SeedExamining != null,
            leftClick: () =>
            {
                if (RootUI.Instance.HasGrabbedItem)
                {
                    SeedExamining = RootUI.Instance.GrabbedSeed;
                    TraitUpgrading = null;
                    RootUI.Instance.ClearGrabbedItem();
                    RootUI.Instance.RenderIngameMenu(IngameMenuUI.Tab.RecycleSeed);
                }
                else if (SeedExamining != null)
                {
                    SeedType grabbed = SeedExamining;
                    RootUI.Instance.RenderGrabbedItem(grabbed);
                }
            },
            rightClick: () =>
            {
                if (SeedExamining != null)
                {
                    SeedExamining = null;
                    RootUI.Instance.RenderIngameMenu();
                }
            }
        );
        slot.AddToClassList("hotbar_item_selected");

        return slot;
    }

    private static VisualElement GenerateTraitFilters()
    {
        VisualElement TraitFiltersContainer = new();
        TraitFiltersContainer.AddToClassList("trait_filters_container");
        foreach (SeedType.TraitType traitType in Enum.GetValues(typeof(SeedType.TraitType)))
        {
            VisualElement TraitFilterContainer = new();
            TraitFilterContainer.AddToClassList("trait_filter_container");
            if (TraitFilters[(int)traitType] != null)
                TraitFilterContainer.AddToClassList("trait_filter_container--active");
            TraitFiltersContainer.Add(TraitFilterContainer);
            for (int i = 0; i <= Loader.Instance.MaxTraitValue; i++)
            {
                Sprite iconImage;
                if (i == 0)
                {
                    if (TraitFilters[(int)traitType] == null)
                        iconImage = Loader.Instance.UISprites.FilterIcon;
                    else
                        iconImage = Loader.Instance.UISprites.CloseBtnIcon;
                }
                else
                {
                    if (i <= TraitFilters[(int)traitType])
                        iconImage = ItemUI.GetEnabledTraitSprite(traitType);
                    else
                        iconImage = ItemUI.GetDisabledTraitSprite(traitType);
                }

                Button TraitFilterBtn = new(Background.FromSprite(iconImage));
                TraitFilterBtn.AddToClassList("trait_filter_btn");
                TraitFilterContainer.Add(TraitFilterBtn);

                if (TraitFilters[(int)traitType] == i || (i == 0 && TraitFilters[(int)traitType] != null))
                {
                    TraitFilterBtn.clicked += () =>
                    {
                        TraitFilters[(int)traitType] = null;
                        RootUI.Instance.RenderIngameMenu();
                    };
                }
                else
                {
                    int index = i;
                    TraitFilterBtn.clicked += () =>
                    {
                        TraitFilters[(int)traitType] = index;
                        RootUI.Instance.RenderIngameMenu();
                    };
                }
            }
        }

        return TraitFiltersContainer;
    }

    private static void SortSeeds(List<SeedType> seeds)
    {
        seeds.Sort((a, b) =>
        {
            int aSum = 0;
            int bSum = 0;
            for (int i = 0; i < a.Traits.Length; i++)
                aSum += a.Traits[i];
            for (int i = 0; i < b.Traits.Length; i++)
                bSum += b.Traits[i];

            if (aSum != bSum)
            {
                return aSum > bSum ? 1 : -1;
            }

            for (int i = 0; i < Loader.Instance.TraitCount; i++)
            {
                if (a.Traits[i] != b.Traits[i])
                {
                    return a.Traits[i] > b.Traits[i] ? 1 : -1;
                }
            }

            return 0;
        });
    }

    private static List<SeedType> FilterSeedTraits(List<SeedType> seeds)
    {
        HashSet<SeedType> currentSeeds = new(seeds);
        foreach (SeedType seed in seeds)
        {
            foreach (SeedType.TraitType traitType in Enum.GetValues(typeof(SeedType.TraitType)))
            {
                if (TraitFilters[(int)traitType] != null && TraitFilters[(int)traitType] != seed.Traits[(int)traitType])
                {
                    currentSeeds.Remove(seed);
                    break;
                }
            }
        }

        return new(currentSeeds);
    }
}
