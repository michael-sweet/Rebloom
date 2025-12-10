using System;
using System.Collections.Generic;
using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    public static ParticleManager Instance;
    public int ParticleLimit = 1000;
    public ParticleSystem HarvestSystem;
    public ParticleSystem NewSeedSystem;
    public ParticleSystem DamageSystem;
    private Dictionary<Effect, ParticleSystem> ParticleEmitSystems = new();
    public Stack<Particle> ParticleStack = new();
    public enum Effect
    {
        Harvest,
        NewSeed,
        Damage
    }
    public class Particle
    {
        public Vector2 Position;
        public Effect Effect;
        public Color Color;
        public int Amount = 3;
    }
    public static Color Red = new(0.3803922f, 0.09019608f, 0.04313726f, 1f);
    public static Color Green = new(0.2352941f, 0.454902f, 0.1019608f, 1f);
    public static Color Blue = new(0.3647059f, 0.2901961f, 0.8313726f, 1f);
    public static Color Orange = new(0.9725491f, 0.2941177f, 0, 1f);

    void Awake()
    {
        Instance = this;

        ParticleEmitSystems.Add(Effect.Harvest, HarvestSystem);
        ParticleEmitSystems.Add(Effect.NewSeed, NewSeedSystem);
        ParticleEmitSystems.Add(Effect.Damage, DamageSystem);
    }

    void OnDestroy()
    {
        Instance = null;
    }

    void Update()
    {
        for (int i = 0; i < ParticleLimit; i++)
        {
            if (ParticleStack.TryPop(out Particle particle))
            {
                if (ParticleEmitSystems.TryGetValue(particle.Effect, out ParticleSystem system))
                {
                    Vector3 position = particle.Position;
                    ParticleSystem.EmitParams emitParams = new()
                    {
                        position = position,
                        applyShapeToPosition = true
                    };
                    if (particle.Color != null && particle.Color != Color.clear)
                        emitParams.startColor = particle.Color;

                    system.Emit(emitParams, particle.Amount);
                }
            }
            else break;
        }
    }

    public Color GetTraitColor(SeedType.TraitType traitType)
    {
        switch (traitType)
        {
            case SeedType.TraitType.Red:
                return Red;
            case SeedType.TraitType.Green:
                return Green;
            case SeedType.TraitType.Blue:
            default:
                return Blue;
        }
    }
}