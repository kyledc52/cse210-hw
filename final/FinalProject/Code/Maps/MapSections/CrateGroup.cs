public class CrateGroup {
    private List<Crate> _crates = new List<Crate>();

    public CrateGroup()
    {
    }

    public void AddCrate(Crate crate)
    {
        _crates.Add(crate);
    }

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

    public List<Crate> GetCratesList()
    {
        return _crates;
    }
}