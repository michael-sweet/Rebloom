using System;
using System.Collections.Generic;
using ScriptableObjects;
using UnityEngine;

public class Character : MonoBehaviour
{
    private Vector2 _Position;
    public Vector2 Position { get { return _Position; } set { _Position = value; gameObject.transform.position = value; } }
    public Vector2 PositionCenter { get { return Position + new Vector2(0.5f, 0); } }
    public float BaseSpeed = 1;
    public float Speed = 1;
    public float MaxHealth = 1;
    public float CurrentHealth = 1;
    public CharacterSpritesheet CharacterSpritesheet;
    public Spritesheet Accessory;
    public Spritesheet Body;
    public Spritesheet Eyes;
    public Spritesheet Hairstyle;
    public Spritesheet Outfit;
    public ParticleSystem PowerUpSystem;
    public ParticleSystem SlowedSystem;
    public enum AnimationActions
    {
        Idle,
        Walking,
        Sitting,
        ZombieWalk,
        PickUp,
        Hurt,
        Attack,
        Throw
    }
    public enum AnimationDirections
    {
        Up,
        Right,
        Down,
        Left
    }
    public AnimationActions CurrentAnimationAction = AnimationActions.Idle;
    public AnimationDirections CurrentAnimationDirection = AnimationDirections.Down;
    public AnimationActions DefaultWalkAction = AnimationActions.Walking;
    private Vector2Int LastSingleDirection = Vector2Int.zero;
    private float SlownessCooldown = 0;
    public CharacterAudio Audio;
    private float AnimationHoldTimer = 0;
    public Vector2 CurrentTarget;
    public float PowerCooldown = 0;
    private float AttackCooldown = 0;
    private float DamageCooldown = 0;

    void Awake()
    {
        Audio = GetComponent<CharacterAudio>();
    }

    void Update()
    {
        if (AttackCooldown > 0)
            AttackCooldown -= Time.deltaTime;
        if (DamageCooldown > 0)
            DamageCooldown -= Time.deltaTime;
        if (PowerCooldown > 0)
            PowerCooldown -= Time.deltaTime;
        if (SlownessCooldown > 0)
            SlownessCooldown -= Time.deltaTime;
        if (SlownessCooldown <= 0)
            Speed = BaseSpeed;

        if (SlownessCooldown > 0 && !SlowedSystem.isPlaying)
            SlowedSystem.Play();
        else if (SlownessCooldown <= 0 && SlowedSystem.isPlaying)
            SlowedSystem.Stop();
    }

    public void TakeDamage(float amount)
    {
        if (DamageCooldown <= 0)
        {
            CurrentHealth -= amount;
            SetAnimationAction(AnimationActions.Hurt, true);
            HoldAnimation(0.5f);
            DamageCooldown = Loader.Instance.Balance.DamageCooldown;
            Audio.PlayOnce(CharacterAudio.Sound.Hurt);
            ParticleManager.Instance.ParticleStack.Push(new() { Effect = ParticleManager.Effect.Harvest, Color = ParticleManager.Red, Amount = 24, Position = PositionCenter });
            if (this == Game.Instance.Player)
                RootUI.Instance.UpdateHealth();
            if (this == ZombieController.Instance.Boss)
                RootUI.Instance.UpdateBossHealth();
        }
    }

    public bool Attack()
    {
        if (AttackCooldown <= 0)
        {
            SetAnimationAction(AnimationActions.Attack);
            SetFacing(Game.Instance.Player.Position);
            HoldAnimation(0.5f);
            Audio.PlayOnce(CharacterAudio.Sound.Attack);
            AttackCooldown = 3;

            return true;
        }

        return false;
    }

    public void HoldAnimation(float seconds)
    {
        if (AnimationHoldTimer <= 0)
            AnimationHoldTimer = seconds;
    }

    public void SetAnimationAction(AnimationActions action, bool force = false)
    {
        if (AnimationHoldTimer <= 0 || force)
            CurrentAnimationAction = action;
    }

    public void SetAnimationDirection(AnimationDirections direction)
    {
        if (AnimationHoldTimer <= 0)
            CurrentAnimationDirection = direction;
    }

    public void SetRandomCharacterSpritesheet(CharacterSpritesheet characterSpritesheet)
    {
        if (characterSpritesheet.Accessories.Count > 0)
            Accessory = characterSpritesheet.Accessories[Mathf.RoundToInt((characterSpritesheet.Accessories.Count - 1) * UnityEngine.Random.value)];
        else
            Accessory = null;
        if (characterSpritesheet.Bodies.Count > 0)
            Body = characterSpritesheet.Bodies[Mathf.RoundToInt((characterSpritesheet.Bodies.Count - 1) * UnityEngine.Random.value)];
        else
            Body = null;
        if (characterSpritesheet.Eyes.Count > 0)
            Eyes = characterSpritesheet.Eyes[Mathf.RoundToInt((characterSpritesheet.Eyes.Count - 1) * UnityEngine.Random.value)];
        else
            Eyes = null;
        if (characterSpritesheet.Hairstyles.Count > 0)
            Hairstyle = characterSpritesheet.Hairstyles[Mathf.RoundToInt((characterSpritesheet.Hairstyles.Count - 1) * UnityEngine.Random.value)];
        else
            Hairstyle = null;
        if (characterSpritesheet.Outfits.Count > 0)
            Outfit = characterSpritesheet.Outfits[Mathf.RoundToInt((characterSpritesheet.Outfits.Count - 1) * UnityEngine.Random.value)];
        else
            Outfit = null;

        CharacterSpritesheet = characterSpritesheet;
    }

    public void Movement(Vector2 direction)
    {

        void noMovement()
        {
            SetAnimationAction(AnimationActions.Idle);
            Audio.PlayWalking = false;
        }

        if (AnimationHoldTimer > 0)
        {
            AnimationHoldTimer -= Time.deltaTime;
            return;
        }

        if (direction == Vector2.zero)
        {
            noMovement();
            return;
        }

        Vector2 desiredMove = Vector2.MoveTowards(Vector2.zero, direction, Time.deltaTime / Game.Instance.Speed * Speed);

        Vector2 newPosition = Position;
        float offset = 0.25f;

        // Try horizontal move
        if (desiredMove.x != 0)
        {
            float horizontalMove = newPosition.x + desiredMove.x - (offset * (desiredMove.x / Math.Abs(desiredMove.x)));
            if (desiredMove.x > 0)
                horizontalMove += 1;

            if (
                Game.Instance.TileIsWalkable(new(Mathf.FloorToInt(horizontalMove), Mathf.CeilToInt(newPosition.y - offset))) &&
                Game.Instance.TileIsWalkable(new(Mathf.FloorToInt(horizontalMove), Mathf.FloorToInt(newPosition.y + offset)))
            )
            {
                newPosition.x += desiredMove.x;
            }
        }

        // Try vertical move
        if (desiredMove.y != 0)
        {
            float verticalMove = newPosition.y + desiredMove.y - (offset * (desiredMove.y / Math.Abs(desiredMove.y)));
            if (desiredMove.y > 0)
                verticalMove += 1;

            if (
                Game.Instance.TileIsWalkable(new(Mathf.CeilToInt(newPosition.x - offset), Mathf.FloorToInt(verticalMove))) &&
                Game.Instance.TileIsWalkable(new(Mathf.FloorToInt(newPosition.x + offset), Mathf.FloorToInt(verticalMove)))
            )
            {
                newPosition.y += desiredMove.y;
            }
        }

        if (newPosition != Position)
        {
            SetFacing(PositionCenter + GetMoveFacingDirection(direction));
            Position = newPosition;
            SetAnimationAction(DefaultWalkAction);
            Audio.PlayWalking = true;
        }
        else
        {
            noMovement();
        }
    }

    public void TrySlowSpeed(float targetSpeed, float targetDuration)
    {
        if (Speed > targetSpeed)
        {
            Speed = targetSpeed;
            SlownessCooldown = targetDuration;
        }
    }

    public void ApplySlowEffect(int traitValue)
    {
        TrySlowSpeed(BaseSpeed / (traitValue + 1), traitValue + Loader.Instance.Balance.TraitSlowEffectDuration);
    }

    public void ApplyCreepSlowEffects()
    {
        if (Game.Instance.Tiles.TryGetValue(Vector2Int.FloorToInt(PositionCenter), out Tile tile))
        {
            if (tile.IsDestructable)
            {
                TrySlowSpeed(BaseSpeed / 2, 0.3f);
            }
        }
    }

    public void SetFacing(Vector2 pos)
    {
        float xDist = PositionCenter.x - pos.x;
        float yDist = PositionCenter.y - pos.y;

        if (Math.Abs(xDist) <= Math.Abs(yDist))
            if (yDist <= 0)
                SetAnimationDirection(AnimationDirections.Up);
            else
                SetAnimationDirection(AnimationDirections.Down);
        else
            if (xDist <= 0)
                SetAnimationDirection(AnimationDirections.Right);
            else
                SetAnimationDirection(AnimationDirections.Left);
    }

    public Vector2 GetMoveFacingDirection(Vector2 moveDirection)
    {
        moveDirection = Vector2Int.RoundToInt(moveDirection.normalized);

        bool multiDirection = moveDirection.x != 0 && moveDirection.y != 0;
        bool updateLastDirection = LastSingleDirection.x != moveDirection.x && LastSingleDirection.y != moveDirection.y;

        if (multiDirection)
        {
            Vector2 choice1 = new(moveDirection.x, 0);
            Vector2 choice2 = new(0, moveDirection.y);
            if (choice1 == LastSingleDirection)
            {
                moveDirection = choice2;
            }
            else if (choice2 == LastSingleDirection)
            {
                moveDirection = choice1;
            }
            else
            {
                moveDirection = UnityEngine.Random.value >= 0.5f ? choice1 : choice2;
            }
        }

        if (updateLastDirection)
        {
            LastSingleDirection = Vector2Int.RoundToInt(moveDirection);
        }

        return moveDirection;
    }

    public void TryConsume()
    {
        if (PowerCooldown <= 0)
        {
            Accessory = CharacterSpritesheet.Accessories[1];
            Vector2Int position = Vector2Int.RoundToInt(PositionCenter);
            if
            (
                Game.Instance.Tiles.TryGetValue(position, out Tile tile) &&
                tile.TryGetSeed(out Seed seed) &&
                seed.CurrentState == Seed.State.Grown
            )
            {
                Accessory = CharacterSpritesheet.Accessories[0];
                PowerCooldown = Loader.Instance.Balance.ZombieEatFlowerCooldown;
                seed.Consume();
                UsePowers(seed.SeedType);
                SetAnimationAction(AnimationActions.PickUp, true);
                SetFacing(position);
                HoldAnimation(1);
                Audio.PlayOnce(CharacterAudio.Sound.Eat);
            }
        }
    }

    public void ApplyTileEffects()
    {
        if (Game.Instance.Tiles.TryGetValue(Vector2Int.FloorToInt(PositionCenter), out Tile tile))
        {
            if (tile.TraitEffects.TryGetValue(SeedType.TraitType.Red, out (int, int) redEffect) && redEffect.Item2 > 0 && this != Game.Instance.Player)
            {
                TakeDamage(redEffect.Item1);
            }
            if (tile.TraitEffects.TryGetValue(SeedType.TraitType.Blue, out (int, int) blueEffect) && blueEffect.Item2 > 0)
            {
                if (this != Game.Instance.Player || Loader.Instance.MaxTraitValue - Game.Instance.CurrentRunState.InfectionLevel.Traits[(int)SeedType.TraitType.Blue] + 1 <= blueEffect.Item1)
                {
                    ApplySlowEffect(this != Game.Instance.Player ? blueEffect.Item1 : 1);
                }
            }
        }
    }

    private void UsePowers(SeedType seedType)
    {
        UseRedPower(seedType);
        UseGreenPower(seedType);
        UseBluePower(seedType);

        if (this == ZombieController.Instance.Boss)
        {
            if (seedType.Traits[(int)SeedType.TraitType.Red] > 0)
                Game.Instance.NewDiscovery(Language.Phrase.help_trait_effects_event_boss_red);
            if (seedType.Traits[(int)SeedType.TraitType.Green] > 0)
                Game.Instance.NewDiscovery(Language.Phrase.help_trait_effects_event_boss_green);
            if (seedType.Traits[(int)SeedType.TraitType.Blue] > 0)
                Game.Instance.NewDiscovery(Language.Phrase.help_trait_effects_event_boss_blue);
        }
        else
        {
            if (seedType.Traits[(int)SeedType.TraitType.Red] > 0)
                Game.Instance.NewDiscovery(Language.Phrase.help_trait_effects_event_zombie_red);
            if (seedType.Traits[(int)SeedType.TraitType.Green] > 0)
                Game.Instance.NewDiscovery(Language.Phrase.help_trait_effects_event_zombie_green);
            if (seedType.Traits[(int)SeedType.TraitType.Blue] > 0)
                Game.Instance.NewDiscovery(Language.Phrase.help_trait_effects_event_zombie_blue);
        }
    }

    private void UseRedPower(SeedType seedType)
    {
        float redValue = seedType.GetTraitValue(SeedType.TraitType.Red);
        if (redValue > 0)
        {
            if (this == ZombieController.Instance.Boss)
            {
                TakeDamage(redValue);

                List<Vector2Int> area = Helper.GetCircularArea
                (
                    center: Vector2Int.RoundToInt(PositionCenter),
                    radius: (int)redValue * 4,
                    strength: (int)redValue * 10
                );
                foreach (Vector2Int position in area)
                {
                    if (Game.Instance.Tiles.TryGetValue(position, out Tile tile) && tile.IsWalkable)
                    {
                        ParticleManager.Instance.ParticleStack.Push(new()
                        {
                            Position = position + (Vector2.one / 2),
                            Effect = ParticleManager.Effect.Damage,
                            Color = ParticleManager.Orange
                        });
                        if (tile.TryGetSeed(out Seed seed))
                        {
                            seed.CurrentState = Seed.State.Dead;
                            Graphics.Instance.UpdateTile(tile);
                        }
                        if (position == Vector2Int.RoundToInt(Game.Instance.Player.PositionCenter))
                        {
                            Game.Instance.Player.TakeDamage(redValue);
                        }
                    }
                }
            }
            else
            {
                MaxHealth += redValue;
                CurrentHealth = Math.Clamp(CurrentHealth + redValue, 0, MaxHealth);
                PowerUpSystem.Play();
            }
        }
    }
    private void UseGreenPower(SeedType seedType)
    {
        float greenValue = seedType.GetTraitValue(SeedType.TraitType.Green);
        if (greenValue > 0)
        {
            if (this == ZombieController.Instance.Boss)
            {
                List<Vector2Int> area = Helper.GetCircularArea
                (
                    center: Vector2Int.RoundToInt(PositionCenter),
                    radius: (int)greenValue * 4,
                    strength: (int)greenValue * 10
                );
                PowerUpSystem.Play();
                foreach (Vector2Int position in area)
                {
                    if (Game.Instance.Tiles.TryGetValue(position, out Tile tile) && tile.IsPlantable)
                    {
                        if (Game.Instance.GrassSources.Contains(tile.Position))
                        {
                            tile.RemoveGrass();
                        }
                        else
                        {
                            tile.RemoveSeed();
                            tile.IsDestructable = true;
                            tile.IsPlantable = false;
                            Game.Instance.DestructableSources.Add(tile.Position);
                            Game.Instance.DestructablesTilemap[0].SetTile((Vector3Int)tile.Position, Game.Instance.DestructableTile);
                        }
                        Vector2 particlePosition = tile.Position + (Vector2.one / 2);
                        ParticleManager.Instance.ParticleStack.Push(new()
                        {
                            Position = particlePosition,
                            Effect = ParticleManager.Effect.Damage,
                            Color = ParticleManager.Orange
                        });
                    }
                }
            }
            else
            {
                TakeDamage(greenValue);
            }
        }
    }

    private void UseBluePower(SeedType seedType)
    {
        float blueValue = seedType.GetTraitValue(SeedType.TraitType.Blue);
        if (blueValue > 0)
        {
            if (this == ZombieController.Instance.Boss)
            {
                List<Vector2Int> area = Helper.GetCircularArea
                (
                    center: Vector2Int.RoundToInt(PositionCenter),
                    radius: (int)blueValue * 4,
                    strength: (int)blueValue * 10
                );
                foreach (Vector2Int position in area)
                {
                    if (position == Vector2Int.RoundToInt(Game.Instance.Player.PositionCenter))
                    {
                        Game.Instance.Player.TrySlowSpeed(Game.Instance.Player.BaseSpeed / (blueValue + 1), Loader.Instance.Balance.TraitSlowEffectDuration);
                        return;
                    }
                }
            }
            else
            {
                TrySlowSpeed(BaseSpeed / (blueValue + 1), Loader.Instance.Balance.TraitSlowEffectDuration);
            }
        }
    }
}