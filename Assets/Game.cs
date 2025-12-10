using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using ScriptableObjects;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;
using UnityTile = UnityEngine.Tilemaps.Tile;

public class Game : MonoBehaviour
{
    private static WaitForSeconds _waitForSeconds1 = new(1);
    public static Game Instance;
    public GameObject LoaderPrefab;
    [HideInInspector]
    public float Speed = 0.3f;
    public bool IsLighthouse = false;
    public CharacterSpritesheet PlayerSpritesheet;
    public CharacterSpritesheet ZombieSpritesheet;
    public CharacterSpritesheet ZombieKingSpritesheet;
    public List<Tilemap> DestructablesTilemap;
    public Tilemap WaterTilemap;
    public Tilemap GrassTilemap;
    public Tilemap NonWalkableTilemap;
    public Tilemap NonPlantableTilemap;
    public TileBase GrassTile;
    public TileBase DestructableTile;
    public int WorldSize = 100;
    public Vector2Int SpawnPoint = Vector2Int.zero;
    public Vector2Int FlowerSpawn = Vector2Int.zero;
    private bool NextStateReady = true;
    public Dictionary<(int, int, int), SeedType> SeedTypes = new();
    [HideInInspector]
    public int MaxHotbar = 9;
    public GameObject Highlight;
    private SpriteRenderer HighlightSR;
    public GameObject GhostSprite;
    private SpriteRenderer GhostSpriteSR;
    private bool LeftClickTookControl = false;
    private bool RightClickTookControl = false;
    [HideInInspector]
    private Seed.State? LastSeedAction;
    [HideInInspector]
    public HashSet<Vector2Int> WaterSources = new();
    [HideInInspector]
    public HashSet<Vector2Int> DestructableSources = new();
    [HideInInspector]
    public HashSet<Vector2Int> GrassSources = new();
    [HideInInspector]
    public HashSet<Vector2Int> NonWalkableSources = new();
    [HideInInspector]
    public int DestructableSourcesTotal = 0;
    [HideInInspector]
    public int GrassCoverageTotal = 0;
    private Vector2Int? LastPointPosition;
    public bool GodMode = false;
    public int SeedHotbarSelection = 0;
    public List<Sprite> FlowerSprites;
    public List<Sprite> SapplingSprites;
    public List<Sprite> DeadSapplingSprites;
    private PixelPerfectCamera PPC;
    public CurrentRunState CurrentRunState;
    public Dictionary<Vector2Int, Tile> Tiles = new();
    public Character Player;
    public Dictionary<SeedType, int> SeedCollection = new();
    public Dictionary<SeedType, Dictionary<SeedType.UpgradeType, int>[]> SeedUpgrades = new();
    public HashSet<SeedType> SeedsDiscovered = new();
    public Dictionary<int, SeedType> SeedHotbar = new();
    public int FlowersGrown = 0;
    public float GameTimer = INITIAL_GAME_TIMER;
    public bool TimerFinished = false;
    public bool TimerStarted = false;
    public bool GameFinished = false;
    public GameObject FlowerLightPrefab;
    public const int PLAYER_REACH = 5;
    public const int INITIAL_GAME_TIMER = 180;

    void Awake()
    {
        Time.timeScale = 1;

        if (Loader.Instance == null)
            Instantiate(LoaderPrefab);

        Instance = this;
        UnityEngine.Random.InitState(42);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.0f, 0.75f, 0.0f);
        Gizmos.DrawLine((Vector3Int)SpawnPoint, (Vector3Int)SpawnPoint + Vector3.one);
        Gizmos.DrawLine((Vector3Int)SpawnPoint + new Vector3(0, 1, 0), (Vector3Int)SpawnPoint + new Vector3(1, 0));
        Gizmos.color = new Color(0.0f, 0.0f, 0.75f);
        Gizmos.DrawLine((Vector3Int)FlowerSpawn, (Vector3Int)FlowerSpawn + Vector3.one);
        Gizmos.DrawLine((Vector3Int)FlowerSpawn + new Vector3(0, 1, 0), (Vector3Int)FlowerSpawn + new Vector3(1, 0));
        Gizmos.color = new Color(0.75f, 0.0f, 0.0f);
        Gizmos.DrawWireCube(Vector3.zero, Vector3.one * WorldSize);
    }

    void OnDestroy()
    {
        Instance = null;
    }

    void Start()
    {
        CurrentRunState = Loader.Instance.CurrentRunState;
        LoadSeedTypes();

        List<Vector2Int> area = new();
        for (int x = -WorldSize / 2; x < WorldSize / 2; x++)
            for (int y = -WorldSize / 2; y < WorldSize / 2; y++)
                area.Add(new(x, y));
        AddTiles(area);

        LoadGameState();
        HelpUI.Init();

        Player = Graphics.Instance.RenderCharacter();
        Player.Position = SpawnPoint;
        Player.MaxHealth = 10;
        Player.CurrentHealth = 10;
        Player.SetRandomCharacterSpritesheet(PlayerSpritesheet);

        foreach (Tile tile in Tiles.Values)
            if (!tile.IsDestructable)
                DestructablesClearTile(tile.Position);

        CalculateWaterLevels();

        CameraController.Instance.SetFollowObject(Player);

        HighlightSR = Highlight.GetComponent<SpriteRenderer>();
        GhostSpriteSR = GhostSprite.GetComponent<SpriteRenderer>();

        PPC = GetComponentInChildren<PixelPerfectCamera>();

        Boat.Instance.Arrive();
    }

    public void BoatUnboarded()
    {
        if (Loader.IS_DEMO && CurrentRunState.IslandsCompleted >= 3)
        {
            Loader.Instance.DemoFinished = true;
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            RootUI.Instance.RenderMainGameplay();
        }
    }

    public void BoatArrived()
    {
        Player.SetAnimationAction(Character.AnimationActions.Idle);
        Player.SetAnimationDirection(Character.AnimationDirections.Down);
        Player.Position = SpawnPoint;
        CameraController.Instance.SetFollowObjectSmooth(Player);

        if (CurrentRunState.IslandsCompleted == 0 && !IsLighthouse)
        {
            if (Tiles.TryGetValue(FlowerSpawn, out Tile flowerTile))
            {
                Seed firstFlower = new(SeedTypes[(0, 0, 0)], flowerTile);
                firstFlower.Growth = firstFlower.SeedType.GrowthNeed - 3;
                flowerTile.TryPlantSeed(firstFlower);
            }
        }
    }

    public System.Threading.Tasks.Task SaveGame()
    {
        UpdateGameState();
        Loader.Instance.CurrentRunState = CurrentRunState;
        return SaveGameState();
    }

    private void DeleteGameState()
    {
        if (File.Exists(Loader.GetCurrentRunStatePath()))
            File.Delete(Loader.GetCurrentRunStatePath());

        Loader.Instance.CurrentRunState = new();
    }

    private System.Threading.Tasks.Task SaveGameState()
    {
        string savesDir = Path.Combine(Application.persistentDataPath, Loader.SAVE_FOLDER_NAME);
        if (!Directory.Exists(savesDir))
            Directory.CreateDirectory(savesDir);
        if ((File.GetAttributes(savesDir) & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
            throw new IOException($"SavesDir folder is not writable: {savesDir}");

        return File.WriteAllTextAsync(Loader.GetCurrentRunStatePath(), JsonUtility.ToJson(CurrentRunState, true));
    }

    public void UpdateGameState()
    {
        // SeedCollection
        CurrentRunState.SeedCollection = new();
        foreach ((SeedType seedType, int count) in SeedCollection)
        {
            CurrentRunState.SeedCollection.Add(new()
            {
                SeedTraits = seedType.Traits,
                Count = count
            });
        }

        // SeedUpgrades
        CurrentRunState.SeedUpgrades = new();
        foreach ((SeedType seedType, Dictionary<SeedType.UpgradeType, int>[] upgrades) in SeedUpgrades)
        {
            for (int i = 0; i < upgrades.Length; i++)
            {
                if (upgrades[i] != null)
                foreach ((SeedType.UpgradeType upgradeType, int upgradeValue) in upgrades[i])
                {
                    CurrentRunState.SeedUpgrades.Add(new()
                    {
                        SeedTraits = seedType.Traits,
                        UpgradeTrait = i,
                        UpgradeType = (int)upgradeType,
                        UpgradeValue = upgradeValue
                    });
                }
            }
        }

        // SeedsDiscovered
        CurrentRunState.SeedsDiscovered = new();
        foreach (SeedType seedType in SeedsDiscovered)
            CurrentRunState.SeedsDiscovered.Add(new() { SeedTraits = seedType.Traits });

        // SeedHotbar
        CurrentRunState.SeedHotbar = new();
        for (int i = 0; i < MaxHotbar; i++)
        {
            if (SeedHotbar.TryGetValue(i, out SeedType seedType))
            {
                CurrentRunState.SeedHotbar.Add(new()
                {
                    Position = i,
                    SeedTraits = seedType.Traits
                });
            }
        }
    }

    public void AddTraitUpgrade(SeedType seedType, SeedType.TraitType traitType, SeedType.UpgradeType upgradeType)
    {
        if (!SeedUpgrades.ContainsKey(seedType))
            SeedUpgrades[seedType] = new Dictionary<SeedType.UpgradeType, int>[3];
        if (SeedUpgrades[seedType][(int)traitType] == null)
            SeedUpgrades[seedType][(int)traitType] = new();
        if (!SeedUpgrades[seedType][(int)traitType].ContainsKey(upgradeType))
            SeedUpgrades[seedType][(int)traitType].Add(upgradeType, 0);

        SeedUpgrades[seedType][(int)traitType][upgradeType]++;
    }
    
    public int GetTotalTraitUpgrades(SeedType seedType, SeedType.TraitType traitType)
    {
        if (!SeedUpgrades.TryGetValue(seedType, out Dictionary<SeedType.UpgradeType, int>[] upgrades) || upgrades[(int)traitType] == null)
        {
            return 0;
        }

        int total = 0;
        foreach ((SeedType.UpgradeType upgradeType, int upgradeValue) in SeedUpgrades[seedType][(int)traitType])
        {
            total += upgradeValue;
        }

        return total;
    }

    public SeedType Traits2SeedType(int[] seedTraits)
    {
        if (seedTraits.Length != Loader.Instance.TraitCount)
            return null;
        SeedTypes.TryGetValue((seedTraits[0], seedTraits[1], seedTraits[2]), out SeedType seedType);
        return seedType;
    }

    public int GetTraitUpgrade(SeedType seedType, SeedType.TraitType traitType, SeedType.UpgradeType upgradeType)
    {
        int value = 0;

        if (SeedUpgrades.TryGetValue(seedType, out Dictionary<SeedType.UpgradeType, int>[] upgrades) && upgrades[(int)traitType] != null && upgrades[(int)traitType].ContainsKey(upgradeType))
        {
            value = upgrades[(int)traitType][upgradeType];
        }

        return value;
    }

    public void LoadGameState()
    {
        SeedCollection = new();
        foreach (CurrentRunState.SeedCount seedCount in CurrentRunState.SeedCollection)
            SeedCollection.Add(Traits2SeedType(seedCount.SeedTraits), seedCount.Count);

        SeedUpgrades = new();
        foreach (CurrentRunState.SeedUpgrade upgrade in CurrentRunState.SeedUpgrades)
        {
            SeedType seedType = Traits2SeedType(upgrade.SeedTraits);
            if (!SeedUpgrades.ContainsKey(seedType))
                SeedUpgrades.Add(seedType, new Dictionary<SeedType.UpgradeType, int>[3]);
            if (SeedUpgrades[seedType][upgrade.UpgradeTrait] == null)
                SeedUpgrades[seedType][upgrade.UpgradeTrait] = new();
            SeedUpgrades[seedType][upgrade.UpgradeTrait][(SeedType.UpgradeType)upgrade.UpgradeType] = upgrade.UpgradeValue;
        }

        SeedsDiscovered = new();
        foreach (CurrentRunState.TraitState seedTraits in CurrentRunState.SeedsDiscovered)
        {
            SeedsDiscovered.Add(Traits2SeedType(seedTraits.SeedTraits));
        }

        SeedHotbar = new();
        if (CurrentRunState.SeedHotbar != null)
            for (int i = 0; i < CurrentRunState.SeedHotbar.Count; i++)
                SeedHotbar.Add(CurrentRunState.SeedHotbar[i].Position, Traits2SeedType(CurrentRunState.SeedHotbar[i].SeedTraits));
    }

    private void LoadSeedTypes()
    {
        SeedTypes = new();

        List<UnityTile> sapplingTiles = new();
        List<UnityTile> deadSapplingTiles = new();
        foreach (Sprite sprite in SapplingSprites)
        {
            UnityTile tile = ScriptableObject.CreateInstance<UnityTile>();
            tile.sprite = sprite;
            sapplingTiles.Add(tile);
        }
        foreach (Sprite sprite in DeadSapplingSprites)
        {
            UnityTile tile = ScriptableObject.CreateInstance<UnityTile>();
            tile.sprite = sprite;
            deadSapplingTiles.Add(tile);
        }

        List<int[]> traitList = new();
        int count = 0;
        for (int i = 0; i <= Loader.Instance.MaxTraitValue; i++)
            for (int j = 0; j <= Loader.Instance.MaxTraitValue; j++)
                for (int k = 0; k <= Loader.Instance.MaxTraitValue; k++)
                    traitList.Add(new[] { i, j, k });

        traitList.Sort((a, b) =>
        {
            int a1 = a[0] + a[1] + a[2];
            int b1 = b[0] + b[1] + b[2];
            return a1 > b1 ? 1 : a1 < b1 ? -1 : 0;
        });

        List<Color> colours = new()
        {
            new(1f, 0.5518868f, 0.9538731f), // pink
            new(0.5f, 0.5f, 0.5f), // black
            new(1f, 0.5529412f, 0.5684111f), // red
            new(0.5529412f, 1f, 0.9860994f), // cyan
            new(0.5529412f, 0.5742897f, 1f), //blue
            new(0.7539147f, 0.5529412f, 1f), // purple
            new(0.5529412f, 0.8055636f, 1f), // light blue
            new(1f, 0.9445753f, 0.5529412f), // yellow
            new(1f, 0.7944446f, 0.5529412f), //orange
        };


        foreach (int[] traits in traitList)
        {
            UnityTile flowerTile = ScriptableObject.CreateInstance<UnityTile>();

            flowerTile.sprite = FlowerSprites[count % FlowerSprites.Count];

            SeedTypes.Add((traits[0], traits[1], traits[2]), new()
            {
                Traits = traits,
                Flower = flowerTile,
                Sappling = sapplingTiles[count % sapplingTiles.Count],
                DeadSappling = deadSapplingTiles[count % deadSapplingTiles.Count],
                Color = colours[count % colours.Count]
            });
            count++;
        }
    }

    private bool DestructablesHaveTile(Vector2Int position)
    {
        foreach (Tilemap tilemap in DestructablesTilemap)
        {
            if (tilemap.HasTile((Vector3Int)position))
                return true;
        }

        return false;
    }

    private void AddTiles(List<Vector2Int> area)
    {
        foreach (Vector2Int position in area)
        {
            bool isWaterSource = WaterTilemap.HasTile((Vector3Int)position);
            bool isDestructable = DestructablesHaveTile(position);
            bool isPlantable = !NonPlantableTilemap.HasTile((Vector3Int)position);
            bool isWalkable = !NonWalkableTilemap.HasTile((Vector3Int)position) && !isWaterSource;

            Tiles.TryAdd(position, new Tile(position)
            {
                IsWaterSource = isWaterSource,
                IsDestructable = isDestructable,
                IsPlantable = isPlantable && isWalkable,
                IsWalkable = isWalkable
            });

            if (isWaterSource)
                WaterSources.Add(position);

            if (isDestructable)
                DestructableSources.Add(position);

            if (!isWalkable)
                NonWalkableSources.Add(position);

        }

        GrassCoverageTotal = area.Count - GrassSources.Count;
        DestructableSourcesTotal = DestructableSources.Count;
    }

    private void CalculateWaterLevels()
    {
        foreach (Tile tile in Tiles.Values)
        {
            tile.CalculateWaterLevel();
        }
    }

    private void DestructablesClearTile(Vector2Int position)
    {
        foreach (Tilemap tilemap in DestructablesTilemap)
        {
            tilemap.SetTile((Vector3Int)position, null);
        }
    }

    public void ClearDestructables(List<Vector2Int> area)
    {
        foreach (Vector2Int position in area)
        {
            if (Tiles.TryGetValue(position, out Tile tile) && tile.IsDestructable)
            {
                tile.IsDestructable = false;
                tile.IsPlantable = true;
                DestructablesClearTile(position);
                DestructableSources.Remove(position);
            }
        }
    }

    public void GameplayControl()
    {
        Time.timeScale = 1;
        PlayerControl.Instance.TakeControl(
            leftClick: LeftClick,
            rightClick: RightClick,
            movement: Player.Movement,
            point: Point,
            scroll: Scroll,
            cancel: RootUI.Instance.GenerateSettings
        );

        RightClickTookControl = false;
        LeftClickTookControl = false;
    }

    public bool IsFinalIsland()
    {
        return CurrentRunState.IslandsCompleted >= Loader.Instance.TotalIslandCount;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F7) && Application.isEditor)
        {
            GodMode = !GodMode;
            CurrentRunState.DnaCount = 10000;
            for (int i = 0; i <= Loader.Instance.MaxTraitValue; i++)
                for (int j = 0; j <= Loader.Instance.MaxTraitValue; j++)
                    for (int k = 0; k <= Loader.Instance.MaxTraitValue; k++)
                    {
                        SeedDiscovered(SeedTypes[(i, j, k)]);
                        AddNewSeed(SeedTypes[(i, j, k)]);
                        SeedCollection[SeedTypes[(i, j, k)]] = 500;
                    }
        }

        if (IsLighthouse)
            return;

        if (!TimerStarted && FlowersGrown >= 10)
        {
            TimerStarted = true;
            if (CurrentRunState.IslandsCompleted == 0)
                RootUI.Instance.DialogBoxPopup(Language.Phrase.old_man_dialog_zombies_spawn);
            else
                RootUI.Instance.RenderMainGameplay(silent: true);
        }

        if (GameTimer > 0 && TimerStarted)
        {
            GameTimer -= Time.deltaTime;
            ZombieController.Instance.ShouldSpawnZombies = true;
        }

        if (DestructableSources.Count < 30 && !TimerFinished)
            GameTimer = 0;

        if (GameTimer <= 0 && !TimerFinished)
        {
            TimerFinished = true;

            ZombieController.Instance.SpawnBoss();
            if (CurrentRunState.IslandsCompleted == 0)
                RootUI.Instance.DialogBoxPopup(Language.Phrase.old_man_dialog_boss_spawn);
            else
                RootUI.Instance.RenderMainGameplay();
        }

        if (Player.CurrentHealth <= 0 && !GameFinished)
        {
            GameFinished = true;
            GameLost();
        }

        if (GameFinished)
            return;

        Player.ApplyCreepSlowEffects();

        if (NextStateReady && !GameFinished)
        {
            RootUI.Instance.UpdateTimer();
            UpdateSeeds();
            ZombieController.Instance.Tick();
            Player.ApplyTileEffects();
            if (FlowersGrown >= 10)
            {
                for (int i = 0; i < (Loader.Instance.Balance.CreepSpeedCoefficient * CurrentRunState.IslandsCompleted) + Loader.Instance.Balance.CreepSpeedConstant; i++)
                    DestructableCreep();
            }

            StartCoroutine(NextStateCooldown());
        }
    }

    public void NewDiscovery(Language.Phrase phrase)
    {
        if (CurrentRunState.DiscoveriesMade.Contains((int)phrase))
            return;

        CurrentRunState.DiscoveriesMade.Add((int)phrase);
        RootUI.Instance.NewDiscoveryToast(phrase);
        AudioManager.Instance.PlayNewSeed = true;
    }

    private void DestructableCreep()
    {
        if (DestructableSources.Count <= 0)
            return;

        Vector2Int pickedLocation = new List<Vector2Int>(DestructableSources)[Mathf.RoundToInt(UnityEngine.Random.value * (DestructableSources.Count - 1))];
        Vector2Int direction = new Vector2Int[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right }[Mathf.RoundToInt(UnityEngine.Random.value * 3)];
        pickedLocation += direction;
        Tile tile;
        while (Tiles.TryGetValue(pickedLocation, out tile) && tile.IsDestructable)
            pickedLocation += direction;

        bool playParticles = false;
        if (tile != null && !tile.IsWaterSource && tile.IsPlantable && tile.IsWalkable)
        {
            if (GrassSources.Contains(tile.Position))
            {
                if (UnityEngine.Random.value > 0.33f)
                {
                    tile.RemoveGrass();
                    playParticles = true;
                }
            }
            else
            {
                tile.RemoveSeed();
                tile.IsDestructable = true;
                tile.IsPlantable = false;
                DestructableSources.Add(tile.Position);
                DestructablesTilemap[0].SetTile((Vector3Int)tile.Position, DestructableTile);
                playParticles = true;
            }

            if (playParticles)
            {
                Vector2 position = tile.Position + (Vector2.one / 2);
                ParticleManager.Instance.ParticleStack.Push(new()
                {
                    Position = position,
                    Effect = ParticleManager.Effect.Harvest,
                    Color = Color.grey
                });
            }
        }
    }

    public void AddSeed(SeedType seedType, List<SeedType> parents = null)
    {
        if (!SeedCollection.ContainsKey(seedType))
        {
            AddNewSeed(seedType);
            RootUI.Instance.OpenNewSeedPopup(seedType, parents);

            return;
        }
        else
        {
            SeedCollection[seedType]++;
            if (!SeedHotbar.ContainsValue(seedType) && TryGetEmptyHotbarPosition(out int position))
            {
                SeedHotbar.Add(position, seedType);
            }
        }
    }

    public void AddNewSeed(SeedType seedType)
    {
        SeedCollection.TryAdd(seedType, 1);

        if (!SeedHotbar.ContainsValue(seedType) && TryGetEmptyHotbarPosition(out int position))
        {
            SeedHotbar.Add(position, seedType);
        }
    }

    private bool TryGetEmptyHotbarPosition(out int position)
    {
        position = 0;

        if (SeedHotbar.Count < MaxHotbar)
        {
            for (int i = 0; i < MaxHotbar; i++)
            {
                if (!SeedHotbar.ContainsKey(i))
                {
                    position = i;
                    return true;
                }
            }
        }

        return false;
    }

    private void UpdateSeeds()
    {
        foreach (Tile tile in Tiles.Values)
            tile.TickTraitEffects();
        foreach (Tile tile in Tiles.Values)
            tile.TickGrowth();
        NextStateReady = false;
    }

    private IEnumerator NextStateCooldown()
    {
        yield return _waitForSeconds1;
        NextStateReady = true;
    }

    private void Point(Vector2Int position)
    {
        if (LastPointPosition != null && position == LastPointPosition)
            return;
        LastPointPosition = position;

        if (Vector2.Distance(Player.PositionCenter, position) < PLAYER_REACH && Tiles.TryGetValue(position, out Tile tile) && tile.IsWalkable && tile.IsPlantable && (tile.CanPlantSeed() || tile.Seed != null))
        {
            int selectionSize = 1;
            int sortOrder = -1;

            Highlight.transform.position = (Vector2)GetOrigin(position, selectionSize);
            HighlightSR.size = new(selectionSize, selectionSize);
            HighlightSR.sortingOrder = sortOrder;
            Highlight.SetActive(true);

            UpdateGhostSappling();
        }
        else
        {
            Highlight.SetActive(false);
            GhostSprite.SetActive(false);
        }
    }

    public void UpdateGhostSappling()
    {
        Vector2Int position = PlayerControl.Instance.GetMousePosition();

        if (SeedHotbar.TryGetValue(SeedHotbarSelection, out SeedType seedtype) && Tiles.TryGetValue(position, out Tile tile) && tile.CanPlantSeed())
        {
            GhostSpriteSR.transform.position = (Vector3)(Vector3Int)position + new Vector3(.5f, .5f, 0);
            GhostSpriteSR.sprite = seedtype.Flower.sprite;
            GhostSprite.SetActive(true);
        }
        else
        {
            GhostSprite.SetActive(false);
        }
    }

    public void Scroll(Vector2 scroll)
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            PPC.assetsPPU = Math.Clamp(PPC.assetsPPU + (scroll.y > 0 ? 8 : -8), 48, 240);
            return;
        }

        Vector2 mouseUIPosition = RuntimePanelUtils.ScreenToPanel(HotbarUI.ItemsContainer.panel, Pointer.current.position.ReadValue());
        mouseUIPosition.y = Screen.height - mouseUIPosition.y;
        bool isOverHotbar = HotbarUI.ItemsContainer.worldBound.Contains(mouseUIPosition);

        if
        (
            EventSystem.current.IsPointerOverGameObject() &&
            !isOverHotbar
        )
        {
            return;
        }

        if (scroll.y > 0 && SeedHotbarSelection > 0)
        {
            SeedHotbarSelection--;
        }
        else if (scroll.y < 0 && SeedHotbarSelection < MaxHotbar - 1)
        {
            SeedHotbarSelection++;
        }
        HotbarUI.UpdateHotbarSelected();
        UpdateGhostSappling();
    }

    private void LeftClick(bool pressed, Vector2Int position, float heldTime)
    {
        if (!pressed)
        {
            if (LeftClickTookControl)
            {
                GameplayControl();
            }

            LastSeedAction = null;
            return;
        }

        float distanceFromPlayer = Vector2.Distance(Player.PositionCenter, position);
        if (distanceFromPlayer < PLAYER_REACH)
        {
            if (Tiles.TryGetValue(position, out Tile clickedTile) && clickedTile.IsWalkable)
            {
                if (clickedTile.TryGetSeed(out Seed seed))
                {
                    if (LastSeedAction == null || seed.CurrentState == LastSeedAction)
                    {
                        PlayerControl.Instance.TakeControl(
                            leftClick: LeftClick,
                            point: Point
                        );
                        LeftClickTookControl = true;
                        Player.SetAnimationAction(Character.AnimationActions.PickUp);
                        Player.SetFacing(position);

                        LastSeedAction = seed.CurrentState;

                        if (heldTime > .2f)
                        {
                            if (seed.CurrentState == Seed.State.Grown)
                            {
                                seed.Harvest();
                            }
                            else if (seed.CurrentState == Seed.State.Sappling)
                            {
                                AddSeed(seed.SeedType);
                                clickedTile.RemoveSeed();
                            }
                            else if (seed.CurrentState == Seed.State.Dead)
                            {
                                clickedTile.RemoveSeed();
                            }

                            HotbarUI.Generate();
                            UpdateGhostSappling();
                            Graphics.Instance.UpdateTile(clickedTile);
                            AudioManager.Instance.PlayHarvesting = true;
                            Vector2 particlePosition = clickedTile.Position + (Vector2.one / 2);
                            ParticleManager.Instance.ParticleStack.Push(new()
                            {
                                Position = particlePosition,
                                Effect = ParticleManager.Effect.Harvest,
                                Amount = 6
                            });
                        }
                    }
                    else
                    {
                        GameplayControl();
                        return;
                    }
                }
                else
                {
                    GameplayControl();
                    return;
                }
            }
            else
            {
                GameplayControl();
            }
        }
    }

    private Vector2Int GetOrigin(Vector2Int position, int size)
    {
        return new Vector2Int(
            Mathf.FloorToInt((float)position.x / size) * size,
            Mathf.FloorToInt((float)position.y / size) * size
        );
    }

    public (List<Tile> tiles, List<Vector2Int>) GetTileAreaBlocked(Vector2Int source, int radius)
    {
        HashSet<Vector2Int> visited = new();
        HashSet<Tile> visitedTiles = new();
        Queue<(Vector2Int pos, int dist)> queue = new();

        visited.Add(source);
        queue.Enqueue((source, 0));

        while (queue.Count > 0)
        {
            var (current, dist) = queue.Dequeue();

            if (dist >= radius) continue;

            foreach (Vector2Int dir in new Vector2Int[]
            {
                new(1, 0),
                new(-1, 0),
                new(0, 1),
                new(0, -1)
            })
            {
                Vector2Int next = current + dir;

                if (!visited.Contains(next) && TileIsWalkable(next))
                {
                    visited.Add(next);
                    visitedTiles.Add(Tiles[next]);
                    queue.Enqueue((next, dist + 1));
                }
            }
        }

        return (
            new List<Tile>(visitedTiles),
            new List<Vector2Int>(visited)
        );
    }

    private void RightClick(bool pressed, Vector2Int position, float heldTime)
    {
        if (!pressed)
        {
            if (RightClickTookControl)
            {
                GameplayControl();
            }

            return;
        }

        if (Vector2.Distance(Player.PositionCenter, position) < PLAYER_REACH && Tiles.TryGetValue(position, out Tile clickedTile))
        {
            if (SeedHotbar.ContainsKey(SeedHotbarSelection) && SeedCollection.GetValueOrDefault(SeedHotbar[SeedHotbarSelection], 0) > 0)
            {
                if (clickedTile.CanPlantSeed())
                {
                    PlayerControl.Instance.TakeControl(
                        rightClick: RightClick,
                        point: Point
                    );
                    RightClickTookControl = true;
                    Player.SetAnimationAction(Character.AnimationActions.PickUp);
                    Player.SetFacing(position);

                    if ((GodMode || heldTime > .2f) && clickedTile.TryPlantSeed(new Seed(SeedHotbar[SeedHotbarSelection], clickedTile)))
                    {
                        SeedCollection[SeedHotbar[SeedHotbarSelection]]--;
                        if (SeedCollection[SeedHotbar[SeedHotbarSelection]] <= 0)
                        {
                            SeedHotbar.Remove(SeedHotbarSelection);
                        }
                        HotbarUI.Generate();
                        GameplayControl();
                        UpdateGhostSappling();
                        AudioManager.Instance.PlayPlanted = true;
                    }
                }
            }
        }
    }

    public bool TileIsWalkable(Vector2Int position)
    {
        return Tiles.TryGetValue(position, out Tile tile) && tile.IsWalkable;
    }

    public bool TileIsDestructable(Vector2Int position)
    {
        return Tiles.TryGetValue(position, out Tile tile) && tile.IsDestructable;
    }

    public void SeedDiscovered(SeedType seedType)
    {
        if (!SeedsDiscovered.Contains(seedType))
        {
            SeedsDiscovered.Add(seedType);
        }
    }

    public void GameLost()
    {
        DeleteGameState();
        RootUI.Instance.GameOver();
    }

    public void GameWon()
    {
#pragma warning disable CS0162 // Unreachable code detected
        if (Loader.IS_DEMO)
        {
            DeleteGameState();
            RootUI.Instance.GameWon();
            return;
        }

        bool newInfectionLevelUnlocked = false;

        if (CurrentRunState.InfectionLevel.GetTotal() == 0 && Loader.Instance.GameState.MaxInfectionLevel == 0)
        {
            NewDiscovery(Language.Phrase.help_infection_level_red);
            NewDiscovery(Language.Phrase.help_infection_level_green);
            NewDiscovery(Language.Phrase.help_infection_level_blue);
        }

        if
        (
            CurrentRunState.InfectionLevel.GetTotal() + 1 > Loader.Instance.GameState.MaxInfectionLevel &&
            Loader.Instance.GameState.MaxInfectionLevel < Loader.Instance.MaxTraitValue * Loader.Instance.TraitCount
        )
        {
            Loader.Instance.GameState.MaxInfectionLevel++;
            Loader.Instance.SaveGame();
            newInfectionLevelUnlocked = true;
        }

        AudioManager.Instance.PlayGameWon = true;
        DeleteGameState();
        RootUI.Instance.GameWon(newInfectionLevelUnlocked);
#pragma warning restore CS0162 // Unreachable code detected
    }

    public void BossKilled()
    {
        PlayerControl.Instance.TakeControl();
        Player.SetAnimationAction(Character.AnimationActions.Idle, true);
        CameraController.Instance.SetTarget(ZombieController.Instance.Boss.PositionCenter);

        ZombieController.Instance.ShouldSpawnZombies = false;
        ZombieController.Instance.RemoveAllZombies();

        StartCoroutine(_BossKiled());
    }

    private IEnumerator _BossKiled()
    {
        yield return new WaitForSeconds(3);
        ParticleManager.Instance.ParticleStack.Push(new() { Effect = ParticleManager.Effect.Harvest, Amount = 48, Color = ParticleManager.Red, Position = ZombieController.Instance.Boss.PositionCenter });
        Graphics.Instance.RemoveCharacter(ZombieController.Instance.Boss);
        yield return new WaitForSeconds(2);

        CurrentRunState.IslandsCompleted++;

        if (!GameFinished)
            GameFinished = true;

        if (IsFinalIsland() || (Loader.IS_DEMO && CurrentRunState.IslandsCompleted >= 3))
            GameWon();
        else
        {
            foreach (Tile tile in Tiles.Values)
            {
                if (tile.TryGetSeed(out Seed seed) && seed.CurrentState != Seed.State.Dead)
                {
                    if (!SeedCollection.ContainsKey(seed.SeedType))
                        SeedCollection.TryAdd(seed.SeedType, 1);
                    else
                        SeedCollection[seed.SeedType]++;
                }
            }
            CurrentRunState.LighthouseVisited = false;
            SaveGame();
            RootUI.Instance.EndScene(Loader.Instance.LoadGame);
            RootUI.Instance.DialogBoxPopup(Language.Phrase.old_man_dialog_boss_killed);
        }
    }
}