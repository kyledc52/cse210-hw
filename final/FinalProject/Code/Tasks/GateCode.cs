public class GateCode
{
    private List<CodePiece> _gateCode = new List<CodePiece>();
    private Random _random = new Random();

    public GateCode()
    {
        // randomly generate a code (only integers)
        for (int i = 0; i < 4; i++)
        {
            // Use '0' to get an integer char and not the char numeric value
            _gateCode.Add(new CodePiece((char)('0' + _random.Next(1, 10))));
        }
    }

    public List<CodePiece> GetGateGodeList()
    {
        return _gateCode;
    }

    public string GetGateCode()
    {
        string str = "";
        foreach (CodePiece piece in _gateCode)
        {
            str += piece.GetPiece();
        }
        return str;
    }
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