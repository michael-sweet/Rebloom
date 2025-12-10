using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieController : MonoBehaviour
{
    private static WaitForSeconds _waitForSeconds1 = new(1);
    public static ZombieController Instance;
    private List<Character> Zombies = new();
    public Character Boss;
    public bool ShouldSpawnZombies = false;
    private float SpawnCooldown = 0;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        foreach (Character zombie in new List<Character>(Zombies))
        {
            if (zombie.CurrentHealth <= 0)
            {
                RemoveZombie(zombie);
                Game.Instance.CurrentRunState.TotalZombiesKilled++;
                continue;
            }

            if (Vector2.Distance(zombie.Position, Game.Instance.Player.Position) < 0.5f)
            {
                if (zombie.Attack())
                    Game.Instance.Player.TakeDamage(1);
            }
            else if (zombie.Position != zombie.CurrentTarget)
            {
                zombie.Movement((zombie.CurrentTarget - zombie.Position).normalized);
            }
            else
            {
                zombie.Movement(Vector2.zero);
            }

            zombie.TryConsume();
        }
    }

    public void Tick()
    {
        SpawnCooldown--;

        if (ShouldSpawnZombies && SpawnCooldown <= 0 && Zombies.Count < Loader.Instance.Balance.ZombieLimit)
        {
            SpawnZombie();
            float warmUp = Mathf.Lerp(0.3f, 1f, 1f - Mathf.Clamp01(Game.Instance.GameTimer / Game.INITIAL_GAME_TIMER));

            SpawnCooldown = (Loader.Instance.Balance.ZombieSpawnRateCoefficient * Game.Instance.CurrentRunState.IslandsCompleted) + (Loader.Instance.Balance.ZombieSpawnRateConstant / warmUp);
        }

        foreach (Character zombie in Zombies)
        {
            Vector2 offset = Vector2.zero;
            if (zombie != Boss)
                offset = new Vector2((Random.value - .5f) * 8, (Random.value - .5f) * 8);

            zombie.CurrentTarget = Game.Instance.Player.Position + offset + ((Game.Instance.Player.Position - zombie.Position).normalized * 3);

            zombie.ApplyTileEffects();
        }
    }

    public void RemoveZombie(Character zombie)
    {
        ParticleManager.Instance.ParticleStack.Push(new()
        {
            Effect = ParticleManager.Effect.Harvest,
            Amount = 24,
            Color = ParticleManager.Red,
            Position = zombie.PositionCenter
        });

        Zombies.Remove(zombie);

        if (Boss != null && zombie == Boss)
        {
            Game.Instance.BossKilled();
        }
        else
        {
            StartCoroutine(_RemoveZombie(zombie));
        }
    }

    public void RemoveAllZombies()
    {
        foreach (Character zombie in new List<Character>(Zombies))
        {
            RemoveZombie(zombie);
        }
    }

    private IEnumerator _RemoveZombie(Character zombie)
    {
        zombie.SetAnimationAction(Character.AnimationActions.Hurt);

        yield return _waitForSeconds1;
        Graphics.Instance.RemoveCharacter(zombie);
    }

    private void SpawnZombie()
    {
        Character zombie = Graphics.Instance.RenderZombie();
        if (Game.Instance.DestructableSources.Count == 0)
            zombie.Position = Vector2.zero;
        else
            zombie.Position = new List<Vector2Int>(Game.Instance.DestructableSources)[Mathf.RoundToInt(Random.value * (Game.Instance.DestructableSources.Count - 1))];
        zombie.SetRandomCharacterSpritesheet(Game.Instance.ZombieSpritesheet);
        zombie.BaseSpeed = (Loader.Instance.Balance.ZombieSpeedCoefficient * Game.Instance.CurrentRunState.IslandsCompleted) + Loader.Instance.Balance.ZombieSpeedConstant;
        zombie.Speed = zombie.BaseSpeed;
        zombie.MaxHealth = (Loader.Instance.Balance.ZombieHealthCoefficient * Game.Instance.CurrentRunState.IslandsCompleted) + Loader.Instance.Balance.ZombieHealthConstant;
        zombie.CurrentHealth = zombie.MaxHealth;
        zombie.DefaultWalkAction = Character.AnimationActions.ZombieWalk;

        Zombies.Add(zombie);
    }

    public void SpawnBoss()
    {
        if (Boss != null)
            return;

        Game.Instance.GameTimer = 0;
        Game.Instance.TimerFinished = true;

        Vector2Int spawn;
        if (Game.Instance.DestructableSources.Count > 0)
            spawn = new List<Vector2Int>(Game.Instance.DestructableSources)[Mathf.RoundToInt(Random.value * (Game.Instance.DestructableSources.Count - 1))];
        else
            spawn = Vector2Int.zero;

        int health = Mathf.RoundToInt((Loader.Instance.Balance.ZombieBossHealthCoefficient * Game.Instance.DestructableSources.Count) + Loader.Instance.Balance.ZombieBossHealthConstant);

        Character zombie = Graphics.Instance.RenderZombieBoss();
        zombie.Position = spawn;
        zombie.MaxHealth = health;
        zombie.CurrentHealth = health;
        zombie.CurrentTarget = Game.Instance.Player.Position;
        zombie.BaseSpeed = Loader.Instance.Balance.ZombieBossSpeedMultiplyer * (Loader.Instance.Balance.ZombieSpeedCoefficient * Game.Instance.CurrentRunState.IslandsCompleted) + Loader.Instance.Balance.ZombieSpeedConstant;
        zombie.Speed = zombie.BaseSpeed;
        zombie.SetRandomCharacterSpritesheet(Game.Instance.ZombieKingSpritesheet);
        zombie.DefaultWalkAction = Character.AnimationActions.ZombieWalk;
        Zombies.Add(zombie);
        Boss = zombie;

        RootUI.Instance.UpdateBossHealth();

        for (int i = 0; i < (Loader.Instance.Balance.ZombieBossMinionCountCoefficient * Loader.Instance.CurrentRunState.IslandsCompleted) + Loader.Instance.Balance.ZombieBossMinionCountConstant; i++)
            SpawnZombie();
    }

    public List<Character> GetZombiesInArea(List<Vector2Int> area)
    {
        List<Character> inArea = new();
        foreach (Character zombie in Zombies)
        {
            if (area.Contains(Vector2Int.RoundToInt(zombie.PositionCenter)))
            {
                inArea.Add(zombie);
            }
        }

        return inArea;
    }
}