// Holds gate function

public class Gate : MapObject
{
    private bool _gateIsOpen = false;
    public GateCode _gateCode;
    public Gate(GateCode gateCode, Map map, int row, int col, int height, int width) : base(map, row, col, height, width)
    {
        _gateCode = gateCode;
    }

    public void OpenGate()
    {
        (int row, int col, int height, int width) = GetBounds();

        if (IsReadyToOpen())
        {
            _gateIsOpen = true;
            _map.FillArea(row, col, height, width, '|', '|', '-');
        }
    }

    public bool IsOpen()
    {
        return _gateIsOpen;
    }

    public bool IsReadyToOpen()
    {
        if (_gateCode.HasFullCode())
        {
            return true;
        }

        return false;
    }

    public void SetOpen()
    {
        _gateIsOpen = true;
    }

    public void EnterCode()
    {
        if (_gateIsOpen)
        {
            // Gate is already open.
            return;
        }

        string code = _gateCode.GetGateCode();
        Console.Write("\nEnter Code: ");
        string input = GetCodeInput().Trim();

        if (input != code)
        {
            // User entered incorrect code.
            Console.WriteLine("Incorrect.");
            Console.Clear();
            return;
        }

        // Correct Code
        Console.WriteLine("Correct.");
        Console.Clear();
        OpenGate();
    }

    public string GetCodeInput()
    {
        return Console.ReadLine();
    }

    public override bool IsNextTo(int playerRow, int playerCol)
    {
        (int gateStartRow, int gateStartCol, int gateHeight, int gateWidth) = GetBounds();

        if (playerRow == gateStartRow + gateHeight && playerCol >= gateStartCol && playerCol < gateStartCol + gateWidth)
        {
            // Player is in front of gate
            return true;
        }
        
        return false;
    }
}