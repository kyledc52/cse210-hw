public class CodePiece
{
    private char _piece;
    private bool _isRetrieved = false;

    public CodePiece(char piece)
    {
        _piece = piece;
    }

    public void SetPiece(char c)
    {
        _piece = c;
    }

    public char GetPiece()
    {
        return _piece;
    }

    public void SetAsRetrieved()
    {
        _isRetrieved = true;
    }

    public bool IsRetrieved()
    {
        return _isRetrieved;
    }
}