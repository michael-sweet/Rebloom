using UnityEngine;

namespace ScriptableObjects {
    [CreateAssetMenu]
    public class Balance : ScriptableObject
    {
        public float ZombieEatFlowerCooldown = 10;
        public float CreepSpeedCoefficient = 3;
        public float CreepSpeedConstant = 1;
        public float ZombieSpeedCoefficient = 1/6f;
        public float ZombieSpeedConstant = 1 / 3f;
        public float ZombieBossSpeedMultiplyer = 2f;
        public float ZombieBossHealthCoefficient = 0.2f;
        public float ZombieBossHealthConstant = 20;
        public float ZombieBossMinionCountCoefficient = 3f;
        public float ZombieBossMinionCountConstant = 8;
        public float ZombieHealthCoefficient = 1;
        public float ZombieHealthConstant = 1;
        public float ZombieSpawnRateCoefficient = -1;
        public float ZombieSpawnRateConstant = 10;
        public float ZombieLimit = 30;
        public float AnyMutationChance = 0.1f;
        public float PureMutationChance = 0.5f;
        public float PureMutationChanceCoefficient = 2f;
        public float PureMutationChanceConstant = 0f;
        public float SeedGrownTraitStrengthCoefficient = 4;
        public float SeedGrownTraitStrengthConstant = 8;
        public float SeedGrownTraitRadiusCoefficient = 1;
        public float SeedGrownTraitRadiusConstant = 3;
        public float SeedGrownTraitDurationCoefficient = 1;
        public float SeedGrownTraitDurationConstant = 2;
        public float SeedRecycleBulkMultiplier = 1.15f;
        public float GrowthTicksNeededCoefficient = 1f;
        public int GrowthTicksNeededConstant = 8;
        public float TraitSlowEffectDuration = 5;
        public float DamageCooldown = 3;
    }
}