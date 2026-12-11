public class Crate : MapObject
{
    private bool _isOpen = false;

    // Initializes a crate at the specified position and dimensions on the map.
    public Crate(Map map, int row, int col, int height, int width) : base(map, row, col, height, width)
    {
    }

    // Returns whether the crate has been opened.
    public bool IsOpened()
    {
        return _isOpen;
    }

    // Changes the crate's state to open.
    public void SetOpen()
    {
        _isOpen = true;
    }

    // Returns the character used to display the crate based on whether it is open or closed.
    public char GetDisplayCharacter()
    {
        if (_isOpen)
        {
            return 'c';
        }

        return 'C';
    }

    // Determines whether the player is directly next to the crate (1x1 area)
    public override bool IsNextTo(int playerRow, int playerCol)
    {
        (int crateRow, int crateCol) = GetPositon();

        // Left and Right
        if (crateRow == playerRow && (crateCol == playerCol + 1 || crateCol == playerCol - 1))
        {
            return true;
        }

        // Up and Down
        if (crateCol == playerCol && (crateRow == playerRow + 1 || crateRow == playerRow - 1))
        {
            return true;
        }

        return false;
    }
}