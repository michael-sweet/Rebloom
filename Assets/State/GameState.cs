using System;

[Serializable]
public class GameState
{
    public int MaxInfectionLevel = 0;
    public InfectionLevelState LastInfectionLevelSelected = new();
}