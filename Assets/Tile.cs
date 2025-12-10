using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile
{
    public Vector2Int Position;
    public bool IsWaterSource = false;
    public bool IsWalkable = false;
    public bool IsDestructable = false;
    public bool IsPlantable = false;
    public bool IsWall = false;
    public int WaterLevel;
    public Seed Seed;
    public Dictionary<SeedType.TraitType, (int, int)> TraitEffects = new();

    public Tile(Vector2Int Position)
    {
        this.Position = Position;
    }

    public void AddTraitEffect(SeedType.TraitType traitType, int traitValue, int duration)
    {
        if (!TraitEffects.TryGetValue(traitType, out (int, int) effect) || effect.Item1 < traitValue || effect.Item2 <= 0)
        {
            TraitEffects[traitType] = (traitValue, duration);
        }
    }

    public void TickTraitEffects()
    {
        foreach (SeedType.TraitType traitType in Enum.GetValues(typeof(SeedType.TraitType)))
        {
            if (TraitEffects.TryGetValue(traitType, out (int, int) effect) && effect.Item2 > 0)
            {
                PlayTraitLingerParticles(traitType);

                if (traitType == SeedType.TraitType.Green)
                {
                    if (!IsDestructable && !Game.Instance.GrassSources.Contains(Position) && IsPlantable)
                    {
                        Game.Instance.GrassTilemap.SetTile((Vector3Int)Position, Game.Instance.GrassTile);
                        Game.Instance.GrassSources.Add(Position);
                    }
                    else if (IsDestructable && UnityEngine.Random.value < 1f / (Loader.Instance.MaxTraitValue + 1 - effect.Item1))
                    {
                        Game.Instance.ClearDestructables(new() { Position });
                    }

                }
                else if (traitType == SeedType.TraitType.Red && TryGetSeed(out Seed seed))
                {
                    if
                    (
                        seed.SeedType.Traits[(int)traitType] < effect.Item1 &&
                        Game.Instance.CurrentRunState.InfectionLevel.Traits[(int)traitType] > Loader.Instance.MaxTraitValue - effect.Item1
                    )
                    {
                        seed.CurrentState = Seed.State.Dead;
                        Graphics.Instance.UpdateTile(seed.Tile);
                    }
                }

                TraitEffects[traitType] = (effect.Item1, effect.Item2 - 1);
            }
        }
    }

    private void PlayTraitLingerParticles(SeedType.TraitType traitType)
    {
        switch (traitType)
        {
            case SeedType.TraitType.Red:
                ParticleManager.Instance.ParticleStack.Push(new()
                {
                    Position = Position + (Vector2.one / 2),
                    Effect = ParticleManager.Effect.Damage,
                    Color = ParticleManager.Red
                });
                break;
            case SeedType.TraitType.Green:
                ParticleManager.Instance.ParticleStack.Push(new()
                {
                    Position = Position + (Vector2.one / 2),
                    Effect = ParticleManager.Effect.Damage,
                    Color = ParticleManager.Green
                });
                break;
            case SeedType.TraitType.Blue:
                ParticleManager.Instance.ParticleStack.Push(new()
                {
                    Position = Position + (Vector2.one / 2),
                    Effect = ParticleManager.Effect.Damage,
                    Color = ParticleManager.Blue
                });
                break;
            default:
                break;
        }
    }

    public void CalculateWaterLevel()
    {
        float multiplier = Game.Instance.WorldSize / 2f / (Loader.Instance.MaxTraitValue + 1f);
        WaterLevel = (int)Math.Clamp(GetShortestDistance(Position) / multiplier, 0, Loader.Instance.MaxTraitValue);
    }

    private int GetShortestDistance(Vector2Int position)
    {
        float shortestSqrDistance = float.MaxValue;

        foreach (Vector2 point in Game.Instance.WaterSources)
        {
            float sqrDistance = (position - point).sqrMagnitude;
            if (sqrDistance < shortestSqrDistance)
            {
                shortestSqrDistance = sqrDistance;
            }
        }

        return Mathf.RoundToInt(Mathf.Sqrt(shortestSqrDistance));
    }

    public bool CanPlantSeed()
    {
        return
            Seed == null &&
            IsPlantable == true &&
            IsWaterSource == false &&
            IsDestructable == false;
    }

    public bool TryPlantSeed(Seed seed)
    {
        if (CanPlantSeed())
        {
            Seed = seed;
            Graphics.Instance.UpdateTile(this);
            return true;
        }

        return false;
    }

    public void RemoveSeed()
    {
        Seed = null;
        Graphics.Instance.UpdateTile(this);
    }

    public bool TryGetSeed(out Seed seed)
    {
        seed = Seed;
        return seed != null;
    }

    public void TickGrowth()
    {
        if (Seed != null && Seed.CurrentState == Seed.State.Sappling)
        {
            Seed.Growth++;
        }
    }

    public void RemoveGrass()
    {
        if (!IsWaterSource)
        {
            Game.Instance.GrassTilemap.SetTile((Vector3Int)Position, null);
            Game.Instance.GrassSources.Remove(Position);
        }
    }
}