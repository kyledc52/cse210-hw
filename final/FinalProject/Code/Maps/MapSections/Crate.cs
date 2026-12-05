public class Crate : MapObject
{
    private bool _isOpen = false;

    public Crate(int row, int col, int height, int width) : base(row, col, height, width)
    {
    }

    public bool IsOpened()
    {
        return _isOpen;
    }

    public void SetOpen()
    {
        _isOpen = true;
    }

    public char GetDisplayCharacter()
    {
        if (_isOpen)
        {
            return 'c';
        }

        return 'C';
    }

    // Check to see if player is next to crate
    public bool IsNextTo(int playerRow, int playerCol)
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