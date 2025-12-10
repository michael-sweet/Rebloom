using System;
using System.Collections.Generic;

[Serializable]
public class CurrentRunState
{
    public List<SeedCount> SeedCollection = new();
    public List<SeedUpgrade> SeedUpgrades = new();
    public List<TraitState> SeedsDiscovered = new();
    public List<HotbarSlot> SeedHotbar = new();
    public InfectionLevelState InfectionLevel = new();
    public int IslandsCompleted = 0;
    public int DnaCount = 0;
    public int TotalFlowersPicked = 0;
    public int TotalZombiesKilled = 0;
    public bool LighthouseVisited = false;
    public List<int> DiscoveriesMade = new();

    [Serializable]
    public struct SeedCount
    {
        public int[] SeedTraits;
        public int Count;
    }

    [Serializable]
    public struct SeedUpgrade
    {
        public int[] SeedTraits;
        public int UpgradeTrait;
        public int UpgradeType;
        public int UpgradeValue;
    }

    [Serializable]
    public struct TraitState
    {
        public int[] SeedTraits;
    }

    [Serializable]
    public struct HotbarSlot
    {
        public int Position;
        public int[] SeedTraits;
    }
}

