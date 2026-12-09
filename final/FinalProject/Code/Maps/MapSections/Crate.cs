public class Crate : MapObject
{
    private bool _isOpen = false;

    public Crate(Map map, int row, int col, int height, int width) : base(map, row, col, height, width)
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

    // Check to see if player is next to crate (1x1)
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