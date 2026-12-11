// Represents an individual character of the code that the player can retrieve.
public class CodePiece
{
    private char _piece;
    private bool _isRetrieved = false;

    // Creates a code piece with the character it contains.
    public CodePiece(char piece)
    {
        _piece = piece;
    }

    // Changes the character stored in this code piece.
    public void SetPiece(char c)
    {
        _piece = c;
    }

    // Returns the character stored in this code piece.
    public char GetPiece()
    {
        return _piece;
    }

    // Marks this code piece as retrieved by the player.
    public void SetAsRetrieved()
    {
        _isRetrieved = true;
    }

    // Checks whether the player has retrieved this code piece.
    public bool IsRetrieved()
    {
        return _isRetrieved;
    }
}