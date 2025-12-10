using System.Collections.Generic;
using UnityEngine;

public class Seed
{
    public SeedType SeedType;
    public Tile Tile;
    public enum State { Sappling, Grown, Dead };
    private State _CurrentState = State.Sappling;
    public State CurrentState
    {
        get { return _CurrentState; }
        set
        {
            _CurrentState = value;
            Graphics.Instance.UpdateTile(Tile);
            if (_CurrentState == State.Grown)
            {
                if (Game.Instance.FlowersGrown == 1 && Game.Instance.CurrentRunState.IslandsCompleted == 0)
                {
                    RootUI.Instance.DialogBoxPopup(Language.Phrase.old_man_dialog_first_flower);
                }
                Graphics.Instance.AddFlowerLight(Tile.Position, new()
                {
                    Color = SeedType.Color
                });
                if (SeedType.Traits[(int)SeedType.TraitType.Red] > 0)
                    Game.Instance.NewDiscovery(Language.Phrase.help_trait_effects_event_flower_red);
                if (SeedType.Traits[(int)SeedType.TraitType.Green] > 0)
                    Game.Instance.NewDiscovery(Language.Phrase.help_trait_effects_event_flower_green);
                if (SeedType.Traits[(int)SeedType.TraitType.Blue] > 0)
                    Game.Instance.NewDiscovery(Language.Phrase.help_trait_effects_event_flower_blue);
                if (SeedType.Traits[(int)SeedType.TraitType.Red] > 1)
                    Game.Instance.NewDiscovery(Language.Phrase.help_trait_upgrades_red);
                if (SeedType.Traits[(int)SeedType.TraitType.Green] > 1)
                    Game.Instance.NewDiscovery(Language.Phrase.help_trait_upgrades_green);
                if (SeedType.Traits[(int)SeedType.TraitType.Blue] > 1)
                    Game.Instance.NewDiscovery(Language.Phrase.help_trait_upgrades_blue);
            }
            else
                Graphics.Instance.RemoveFlowerLight(Tile.Position);
        }
    }
    private int _Growth = 0;
    public int Growth
    {
        get { return _Growth; }
        set
        {
            _Growth = value;
            if (CurrentState == State.Sappling && _Growth >= (Game.Instance.GodMode ? 1 : SeedType.GrowthNeed))
            {
                CreateNextSeeds();
                foreach (SeedType.TraitType traitType in System.Enum.GetValues(typeof(SeedType.TraitType)))
                    TraitEffect(traitType);
                CurrentState = State.Grown;
                Game.Instance.SeedDiscovered(SeedType);
                HotbarUI.Generate();
            }
        }
    }
    public List<SeedType> SeedParents;

    public Seed(SeedType SeedType, Tile Tile)
    {
        this.SeedType = SeedType;
        this.Tile = Tile;
    }

    public void Harvest()
    {
        if (CurrentState != State.Grown)
            return;

        Game.Instance.AddSeed(SeedType, SeedParents);

        if (SeedParents != null)
            SeedType = SeedParents[0];

        CurrentState = State.Sappling;
        Growth = 0;
        Game.Instance.CurrentRunState.TotalFlowersPicked++;
    }

    public void Consume()
    {
        if (CurrentState != State.Grown)
            return;

        if (SeedParents != null)
            SeedType = SeedParents[0];

        if (Random.value <= 0.5f)
            CurrentState = State.Dead;
        else
            CurrentState = State.Sappling;

        Growth = 0;
    }

    private void CreateNextSeeds()
    {
        SeedParents = null;

        if (Game.Instance.CurrentRunState.IslandsCompleted == 0 && Game.Instance.FlowersGrown == 3)
        {
            SeedParents = new() { SeedType };
            SeedType = Game.Instance.Traits2SeedType(new int[] { 0, 1, 0 });
        }
        else if (Game.Instance.CurrentRunState.IslandsCompleted == 0 && Game.Instance.FlowersGrown < 4)
        {
            SeedType = Game.Instance.Traits2SeedType(new int[] { 0, 0, 0 });
        }
        else if (Random.value <= Loader.Instance.Balance.AnyMutationChance)
        {
            if (Random.value <= Loader.Instance.Balance.PureMutationChance || SeedType == Game.Instance.Traits2SeedType(new[] { 0, 0, 0}))
            {
                if (Random.value <= 1f / ((Loader.Instance.Balance.PureMutationChanceCoefficient * SeedType.GetHighestTraitValue(SeedType.Traits)) + Loader.Instance.Balance.PureMutationChanceConstant))
                {
                    List<SeedType> seeds = SeedType.GetPotentialChildren();
                    if (seeds.Count > 0)
                    {
                        SeedParents = new() { SeedType };
                        SeedType = seeds[Mathf.RoundToInt(Random.value * (seeds.Count - 1))];
                    }
                }
            }
            else
            {
                (List<Tile> seedTiles, _) = Game.Instance.GetTileAreaBlocked(Tile.Position, SeedType.PollenRange);
                HashSet<SeedType> potentialParents = new();
                foreach (Tile tile in seedTiles)
                    if (tile.TryGetSeed(out Seed seed) && seed.SeedType != SeedType && seed.CurrentState == State.Grown)
                        potentialParents.Add(seed.SeedType);

                Dictionary<SeedType, List<SeedType>> parents = SeedType.GetSeedCrossMutationChildren(new(potentialParents));
                List<SeedType> seeds = new(parents.Keys);
                if (seeds.Count > 0)
                {
                    SeedType newSeedType = seeds[Mathf.RoundToInt(Random.value * (seeds.Count - 1))];
                    SeedParents = new() { SeedType, parents[newSeedType][0] };
                    SeedType = newSeedType;
                }
            }
        }

        if (!Game.Instance.SeedCollection.ContainsKey(SeedType))
        {
            Vector2 particlePosition = Tile.Position + (Vector2.one / 2);
            ParticleManager.Instance.ParticleStack.Push(new()
            {
                Position = particlePosition,
                Effect = ParticleManager.Effect.NewSeed
            });
        }

        Game.Instance.FlowersGrown++;
    }

    public void TraitEffect(SeedType.TraitType traitType)
    {
        int traitValue = (int)SeedType.GetTraitValue(traitType);
        if (traitValue <= 0)
            return;

        float strength = SeedType.GetTraitAmountValue(traitType);
        float radius = SeedType.GetTraitRadiusValue(traitType);
        float duration = SeedType.GetTraitDurationValue(traitType);
        List<Vector2Int> area = Helper.GetCircularArea(Tile.Position, (int)radius, (int)strength);

        foreach (Vector2Int position in area)
        {
            if (Game.Instance.Tiles.TryGetValue(position, out Tile tile) && tile.IsWalkable)
            {
                tile.AddTraitEffect(traitType, traitValue, (int)duration);
            }
        }
    }
}
