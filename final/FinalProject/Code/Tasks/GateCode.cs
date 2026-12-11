// Manages the gate's four-digit code and tracks which digits the player has retrieved.
public class GateCode
{
    private List<CodePiece> _gateCode = new List<CodePiece>();
    private Random _random = new Random();

    // Generates a random four-digit code when a GateCode object is created.
    public GateCode()
    {
        // randomly generate a code (only integers)
        for (int i = 0; i < 4; i++)
        {
            // Use '0' to get an integer char and not the char numeric value
            _gateCode.Add(new CodePiece((char)('0' + _random.Next(1, 10))));
        }
    }

    // Returns the list of code pieces that make up the gate code.
    public List<CodePiece> GetGateGodeList()
    {
        return _gateCode;
    }

    // Combines all the code pieces into a single string and returns the full code.
    public string GetGateCode()
    {
        string str = "";
        foreach (CodePiece piece in _gateCode)
        {
            str += piece.GetPiece();
        }
        return str;
    }

    // Checks whether every piece of the gate code has been retrieved.
    public bool HasFullCode()
    {
        for (int i = 0; i < _gateCode.Count; i++)
        {
            if (!_gateCode[i].IsRetrieved())
            {
                return false;
            }
        }

        return true;
    }

    // Randomly selects one code piece that has not yet been retrieved.
    public void SetRandomPieceActive()
    {
        List<int> availablePieces = new List<int>();

        for (int i = 0; i < _gateCode.Count; i++)
        {
            if (!_gateCode[i].IsRetrieved())
            {
                availablePieces.Add(i);
            }
        }

        if (availablePieces.Count == 0) {
            return;
        }

        int randomIndex = _random.Next(0, availablePieces.Count); // Get random specified index so we can reference
        _gateCode[availablePieces[randomIndex]].SetAsRetrieved(); // Set that specified index as retrieved
    }

    // Displays the gate code, showing retrieved digits and hiding the remaining digits.
    public void Display()
    {
        Console.Write("Code: ");
        foreach (CodePiece piece in _gateCode)
        {
            // 0, 1, 2, 3
            if (piece.IsRetrieved())
            {
                Console.Write(piece.GetPiece());
            } 
            else
            {
                Console.Write("_");
            }
        }
    }
}