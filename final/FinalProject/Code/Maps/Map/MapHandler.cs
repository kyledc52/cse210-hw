public class MapHandler
{
    private Dictionary<string, Map> _maps = new Dictionary<string, Map>();

    // Creates a new map with the specified dimensions and stores it in the dictionary using its name.
    public void GenerateMapObject(string mapName, int rowAmt, int colAmt, bool isMainMap = false)
    {
        string lowerMapName = mapName.ToLower();

        // Create Map object
        Map map = new Map(lowerMapName, rowAmt, colAmt, isMainMap);

        _maps[lowerMapName] = map;
    }

    // Finds the map with the given name and displays it on the console.
    public void DisplayMap(string mapName)
    {
        _maps[mapName.ToLower()].Display();
    }

    // Finds and returns the map with the given name from the dictionary.
    public Map GetMap(string mapName)
    {
        return _maps[mapName.ToLower()];
    }
}