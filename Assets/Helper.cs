using System.Collections.Generic;
using Steamworks;
using UnityEngine;

public static class Helper
{
    public static void SteamStorePageCTA()
    {
        SteamFriends.ActivateGameOverlayToStore((AppId_t)3823300, 0);
    }

    public static List<Vector2Int> GetCircularArea(Vector2Int center, int radius, int? strength = null)
    {
        List<Vector2Int> positions = new();

        int sqrRadius = radius * radius + 1;

        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                Vector2Int offset = new(x, y);
                if (offset.sqrMagnitude <= sqrRadius)
                {
                    positions.Add(center + offset);
                }
            }
        }

        if (strength is not null && strength < positions.Count)
        {
            positions = RandomiseList(positions);
            positions.RemoveRange(0, (int)(positions.Count - strength));
        }

        return positions;
    }

    public static List<T> RandomiseList<T>(List<T> list)
    {
        List<T> _list = new(list);
        List<T> newList = new();
        while (_list.Count > 0)
        {
            int randomPosition = Mathf.RoundToInt(UnityEngine.Random.value * (_list.Count - 1));
            newList.Add(_list[randomPosition]);
            _list.RemoveAt(randomPosition);
        }

        return newList;
    }
}