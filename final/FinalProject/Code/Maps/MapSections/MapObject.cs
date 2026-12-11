public abstract class MapObject
{
    private int _row;
    private int _col;
    private int _height;
    private int _width;
    protected Map _map;

    // Initializes a map object with its map reference, position, and dimensions.
    public MapObject(Map map, int row, int col, int height, int width)
    {
        _map = map;
        _row = row;
        _col = col;
        _height = height;
        _width = width;
    }

    // Returns the object's starting row, starting column, height, and width.
    public (int, int, int, int) GetBounds() 
    {
        return (_row, _col, _height, _width);
    }

    // Returns the object's starting row and column.
    public (int, int) GetPositon()
    {
        return (_row, _col);
    }

    // Updates the object's height and width.
    public void SetSize(int height, int width)
    {
        _height = height;
        _width = width;
    }

    // Updates the object's starting position on the map.
    public void SetIndex(int row, int col)
    {
        _row = row;
        _col = col;
    }

    // Checks whether a given position falls within the object's boundaries.
    public bool IsInsideObject(int playerRow, int playerCol)
    {
        // checks 4 end and start for both row and column
        // adding height and width is always 1 more than need so we use less than.
        return playerRow >= _row && playerRow < _row + _height && playerCol >= _col && playerCol < _col + _width;
    }

    // Requires child classes to define how the player interacts with or detects proximity to the object.
    public abstract bool IsNextTo(int playerRow, int playerCol);
}