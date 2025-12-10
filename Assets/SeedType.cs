using System;
using System.Collections.Generic;
using UnityEngine;
using UnityTile = UnityEngine.Tilemaps.Tile;

[Serializable]
public class SeedType
{
    public int[] Traits = { 0, 0, 0 };
    private UnityTile _Flower;
    public UnityTile Flower
    {
        get
        {
            if (_Flower == null)
                _Flower = LoadFlower();

            return _Flower;
        }
        set { _Flower = value; }
    }
    public UnityTile Sappling;
    public UnityTile DeadSappling;
    public int PollenRange = 8;
    public Color Color;
    public enum TraitType
    {
        Red,
        Green,
        Blue,
    }
    public enum UpgradeType
    {
        Size,
        Amount,
        Duration
    }
    public int GrowthNeed
    {
        get { return Mathf.RoundToInt(Traits[(int)TraitType.Green] * Game.Instance.CurrentRunState.InfectionLevel.Traits[(int)TraitType.Green] * Loader.Instance.Balance.GrowthTicksNeededCoefficient) + Loader.Instance.Balance.GrowthTicksNeededConstant; }
    }

    public static Sprite GetUpgradeSprite(UpgradeType upgradeType)
    {
        return upgradeType switch
        {
            UpgradeType.Size => Loader.Instance.UISprites.TraitUpgradeSize,
            UpgradeType.Amount => Loader.Instance.UISprites.TraitUpgradeAmount,
            UpgradeType.Duration => Loader.Instance.UISprites.TraitUpgradeDuration,
            _ => null,
        };
    }

    public float GetUpgradedTraitValue(UpgradeType upgradeType, TraitType traitType, bool nextUpgrade = false)
    {
        return upgradeType switch
        {
            UpgradeType.Size => GetTraitRadiusValue(traitType, nextUpgrade),
            UpgradeType.Amount => GetTraitAmountValue(traitType, nextUpgrade),
            UpgradeType.Duration => GetTraitDurationValue(traitType, nextUpgrade),
            _ => 0,
        };
    }

    public float GetTraitAmountValue(TraitType traitType, bool nextUpgrade = false)
    {
        return
        (
            Loader.Instance.Balance.SeedGrownTraitStrengthCoefficient
            *
            (Traits[(int)traitType] + Game.Instance.GetTraitUpgrade(this, traitType, UpgradeType.Amount) + (nextUpgrade ? 1 : 0))
        )
        +
        Loader.Instance.Balance.SeedGrownTraitStrengthConstant;
    }

    public float GetTraitRadiusValue(TraitType traitType, bool nextUpgrade = false)
    {
        return
        (
            Loader.Instance.Balance.SeedGrownTraitRadiusCoefficient
            *
            (Traits[(int)traitType] + Game.Instance.GetTraitUpgrade(this, traitType, UpgradeType.Size) + (nextUpgrade ? 1 : 0))
        )
        +
        Loader.Instance.Balance.SeedGrownTraitRadiusConstant;
    }

    public float GetTraitDurationValue(TraitType traitType, bool nextUpgrade = false)
    {
        return
        (
            Loader.Instance.Balance.SeedGrownTraitDurationCoefficient
            *
            (Traits[(int)traitType] + Game.Instance.GetTraitUpgrade(this, traitType, UpgradeType.Duration) + (nextUpgrade ? 1 : 0))
        )
        +
        Loader.Instance.Balance.SeedGrownTraitDurationConstant;
    }


    public static bool IsHighestTrait(int[] traits, int traitPosition)
    {
        for (int i = 0; i < Enum.GetValues(typeof(TraitType)).Length; i++)
        {
            if (i != traitPosition && traits[i] >= traits[traitPosition])
            {
                return false;
            }
        }

        return true;
    }

    public static bool IsSingleTraitSeed(int[] traits)
    {
        int nonZeroCount = 0;
        for (int i = 0; i < traits.Length; i++)
            if (traits[i] > 0)
                nonZeroCount++;

        return nonZeroCount == 1;
    }

    public static int GetHighestTraitValue(int[] traits)
    {
        int highestValue = 0;
        for (int i = 0; i < Enum.GetValues(typeof(TraitType)).Length; i++)
        {
            if (traits[i] > highestValue)
            {
                highestValue = traits[i];
            }
        }

        return highestValue;
    }

    private UnityTile LoadFlower()
    {
        UnityTile flowerTile = ScriptableObject.CreateInstance<UnityTile>();

        flowerTile.sprite = Resources.Load<Sprite>("Flowers/" + Traits[0] + "_" + Traits[1] + "_" + Traits[2]);

        return flowerTile;
    }

    public float GetTraitValue(TraitType type)
    {
        return Traits[(int)type];
    }

    public List<SeedType> GetPotentialChildren()
    {
        HashSet<SeedType> mutations = new();

        foreach (int traitType in Enum.GetValues(typeof(TraitType)))
        {
            if
            (
                this == Game.Instance.Traits2SeedType(new[] { 0, 0, 0}) ||
                (IsHighestTrait(Traits, traitType) && IsSingleTraitSeed(Traits))
            )
            {
                int[] increasedTrait = (int[])Traits.Clone();
                increasedTrait[traitType]++;
                if (Game.Instance.SeedTypes.TryGetValue((increasedTrait[0], increasedTrait[1], increasedTrait[2]), out SeedType increasedSeed))
                    mutations.Add(increasedSeed);
            }
        }

        return new(mutations);
    }

    public Dictionary<SeedType, List<SeedType>> GetSeedCrossMutationChildren(List<SeedType> potentialParents = null)
    {
        Dictionary<SeedType, List<SeedType>> crossMutations = new();
        if (this == Game.Instance.Traits2SeedType(new[] { 0, 0, 0 }))
            return crossMutations;
        potentialParents ??= new(Game.Instance.SeedTypes.Values);

        foreach (int traitType in Enum.GetValues(typeof(TraitType)))
        {
            if (!IsHighestTrait(Traits, traitType))
            {
                foreach (SeedType parentType in potentialParents)
                {
                    if (parentType.Traits[traitType] > Traits[traitType])
                    {
                        int[] newTraits = (int[])Traits.Clone();
                        newTraits[traitType] = parentType.Traits[traitType];
                        if (Game.Instance.SeedTypes.TryGetValue((newTraits[0], newTraits[1], newTraits[2]), out SeedType crossedSeed))
                        {
                            crossMutations[crossedSeed] = crossMutations.GetValueOrDefault(crossedSeed, new());
                            crossMutations[crossedSeed].Add(parentType);
                        }
                    }

                }
            }
        }

        return crossMutations;
    }
}