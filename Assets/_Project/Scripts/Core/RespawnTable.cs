using System.Collections.Generic;

public static class RespawnTable
{
    private static readonly Dictionary<string, string> scenes = new Dictionary<string, string>
    {
        { "DungeonBlue_00", "Stage03" },
        { "DungeonBlue_01", "Stage03" },
        { "DungeonYellow",  "Stage06" },
        { "DungeonPurple",  "Stage06" },
    };

    public static string GetScene(string diedScene)
    {
        return scenes.TryGetValue(diedScene, out string respawnScene) ? respawnScene : diedScene;
    }
}
