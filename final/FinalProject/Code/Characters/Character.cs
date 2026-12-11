public abstract class Character()
{
    private int _row;
    private int _col;

    // Returns the character's current row and column on the map.
    public (int, int) GetPosition()
    {
        return (_row, _col);
    }

    // Updates the character's position to the specified row and column.
    public void SetPosition(int row, int col)
    {
        _row = row;
        _col = col;
    }

    // Requires child classes to define their own interaction behavior.
    public abstract void Interact();
}