using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

public class Graphics : MonoBehaviour
{
    public static Graphics Instance;
    public GameObject CharacterPrefab;
    public GameObject ZombiePrefab;
    public GameObject ZombieBossPrefab;
    private List<Character> CharacterObjects = new();
    public Tilemap FlowerTilemap;
    public Tilemap SapplingTilemap;
    private Dictionary<Vector2Int, bool> IsNegativeAngleFlowers = new();
    private Dictionary<Vector2Int, Light2D> FlowerLights = new();
    private HashSet<Light2D> NewLights = new();
    private HashSet<Light2D> OldLights = new();
    private float FlowerLightMaxIntensity = 1;

    public struct FlowerLight
    {
        public Color Color;
        public GameObject GameObject;
    }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        FlowerLightMaxIntensity = Game.Instance.FlowerLightPrefab.GetComponent<Light2D>().intensity;
    }

    void OnDestroy()
    {
        Instance = null;
    }

    void Update()
    {
        float maxInput = 0.8f; // distance from flower
        float maxOutput = 20f; // flower angle
        ResetAllFlowerRotations();
        Dictionary<Vector2Int, bool> isNegativeAngleFlowers = new();

        foreach (Character character in CharacterObjects)
        {
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    Vector2Int position = Vector2Int.FloorToInt(character.Position) + new Vector2Int(i, j);
                    if (Game.Instance.Tiles.TryGetValue(position, out Tile tile) && tile.TryGetSeed(out _))
                    {
                        float d = Vector2.Distance(position + new Vector2(.5f, .5f), character.Position + new Vector2(.5f, 0));
                        float angle = Mathf.Clamp(maxOutput * (1f - d / maxInput), 0f, maxOutput);
                        if (angle != 0)
                        {
                            if (!IsNegativeAngleFlowers.ContainsKey(position))
                            {
                                IsNegativeAngleFlowers.TryAdd(position, position.x > character.Position.x);
                            }
                            if (IsNegativeAngleFlowers.TryGetValue(position, out bool negative))
                            {
                                angle *= negative ? -1 : 1;
                                isNegativeAngleFlowers.TryAdd(position, negative);
                            }
                        }
                        RotateTileAt(position, angle);
                    }
                }
            }
        }

        IsNegativeAngleFlowers = isNegativeAngleFlowers;

        foreach (Light2D light in new List<Light2D>(NewLights))
        {
            light.intensity += Time.deltaTime;
            if (light.intensity >= FlowerLightMaxIntensity)
            {
                light.intensity = FlowerLightMaxIntensity;
                NewLights.Remove(light);
            }
        }
        foreach (Light2D light in new List<Light2D>(OldLights))
        {
            light.intensity -= Time.deltaTime;
            if (light.intensity <= 0)
            {
                light.intensity = 0;
                OldLights.Remove(light);
            }
        }
    }

    public void AddFlowerLight(Vector2Int position, FlowerLight flowerLight)
    {
        if (!FlowerLights.TryGetValue(position, out Light2D light))
        {
            GameObject gameObject = Instantiate(Game.Instance.FlowerLightPrefab, position + (Vector2.one / 2), Quaternion.identity, transform);
            light = gameObject.GetComponent<Light2D>();
        }

        light.color = flowerLight.Color;
        FlowerLights[position] = light;
        light.intensity = 0;
        OldLights.Remove(light);
        NewLights.Add(light);
    }

    public void RemoveFlowerLight(Vector2Int position)
    {
        if (FlowerLights.TryGetValue(position, out Light2D light))
        {
            NewLights.Remove(light);
            OldLights.Add(light);
        }
    }

    public void RemoveCharacter(Character character)
    {
        GameObject.Destroy(character.gameObject);
        CharacterObjects.Remove(character);
    }

    public Character RenderCharacter()
    {
        GameObject characterObject = Instantiate(CharacterPrefab);
        Character character = characterObject.GetComponent<Character>();
        CharacterObjects.Add(character);

        return character;
    }

    public Character RenderZombie()
    {
        GameObject characterObject = Instantiate(ZombiePrefab);
        Character character = characterObject.GetComponent<Character>();
        CharacterObjects.Add(character);

        return character;
    }
    public Character RenderZombieBoss()
    {
        GameObject characterObject = Instantiate(ZombieBossPrefab);
        Character character = characterObject.GetComponent<Character>();
        CharacterObjects.Add(character);

        return character;
    }

    public void UpdateTile(Tile tile)
    {
        if (tile.TryGetSeed(out Seed seed))
        {
            if (seed.CurrentState == Seed.State.Dead)
            {
                FlowerTilemap.SetTile((Vector3Int)tile.Position, null);
                SapplingTilemap.SetTile((Vector3Int)tile.Position, seed.SeedType.DeadSappling);
            }
            else if (seed.CurrentState == Seed.State.Grown)
            {
                FlowerTilemap.SetTile((Vector3Int)tile.Position, seed.SeedType.Flower);
                SapplingTilemap.SetTile((Vector3Int)tile.Position, null);
            }
            else
            {
                FlowerTilemap.SetTile((Vector3Int)tile.Position, null);
                SapplingTilemap.SetTile((Vector3Int)tile.Position, seed.SeedType.Sappling);
            }
        }
        else
        {
            FlowerTilemap.SetTile((Vector3Int)tile.Position, null);
            SapplingTilemap.SetTile((Vector3Int)tile.Position, null);
        }

        if (FlowerLights.TryGetValue(tile.Position, out Light2D light))
        {
            if (seed != null)
            {
                if (light.intensity != FlowerLightMaxIntensity && !NewLights.Contains(light))
                    NewLights.Add(light);
            }
            else
            {
                if (light.intensity <= 0 && !OldLights.Contains(light))
                    OldLights.Add(light);
            }
        }
    }

    private void RotateTileAt(Vector2Int tilePosition, float angle)
    {
        TileBase tile = FlowerTilemap.GetTile((Vector3Int)tilePosition);
        if (tile == null) return;

        Sprite sprite = (tile as UnityEngine.Tilemaps.Tile)?.sprite;
        if (sprite == null) return;


        // Build matrix to rotate around pivot
        Matrix4x4 matrix =
            Matrix4x4.Rotate(Quaternion.Euler(0, 0, angle));

        FlowerTilemap.SetTransformMatrix((Vector3Int)tilePosition, matrix);
    }

    private void ResetAllFlowerRotations()
    {
        BoundsInt bounds = FlowerTilemap.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (FlowerTilemap.HasTile(pos))
            {
                FlowerTilemap.SetTransformMatrix(pos, Matrix4x4.identity);
            }
        }
    }

}