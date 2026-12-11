public class CrateGroup {
    private List<Crate> _crates = new List<Crate>();

    // Initializes an empty list to store the crates on the map.
    public CrateGroup()
    {
    }

    // Adds a crate to the group's list of crates.
    public void AddCrate(Crate crate)
    {
        _crates.Add(crate);
    }

    // Checks whether every crate in the group has been opened.
    public bool IsAllOpened()
    {
        // Checks if all crates are opened
        bool allOpened = true;
        for (int i = 0; i < _crates.Count; i++)
        {
            if (!_crates[i].IsOpened()) {
                allOpened = false;
            }
        }

        return allOpened;
    }

    // Returns the list of crates stored in the group.
    public List<Crate> GetCratesList()
    {
        return _crates;
    }
}