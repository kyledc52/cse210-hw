public abstract class MapObject
{
    private int _row;
    private int _col;
    private int _height;
    private int _width;
    protected Map _map;

    public MapObject(Map map, int row, int col, int height, int width)
    {
        _map = map;
        _row = row;
        _col = col;
        _height = height;
        _width = width;
    }

    public (int, int, int, int) GetBounds() 
    {
        return (_row, _col, _height, _width);
    }

    public (int, int) GetPositon()
    {
        return (_row, _col);
    }

    public void SetSize(int height, int width)
    {
        _height = height;
        _width = width;
    }

    public void SetIndex(int row, int col)
    {
        _row = row;
        _col = col;
    }

    public bool IsInsideObject(int playerRow, int playerCol)
    {
        // checks 4 end and start for both row and column
        // adding height and width is always 1 more than need so we use less than.
        return playerRow >= _row && playerRow < _row + _height && playerCol >= _col && playerCol < _col + _width;
    }

    public abstract bool IsNextTo(int playerRow, int playerCol);
}