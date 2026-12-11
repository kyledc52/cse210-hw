// Holds gate function

public class Gate : MapObject
{
    private bool _gateIsOpen = false;
    public GateCode _gateCode;

    // Initializes the gate with its code and position on the map.
    public Gate(GateCode gateCode, Map map, int row, int col, int height, int width) : base(map, row, col, height, width)
    {
        _gateCode = gateCode;
    }

    // Opens the gate if the required code has been completed.
    public void OpenGate()
    {
        (int row, int col, int height, int width) = GetBounds();

        if (IsReadyToOpen())
        {
            _gateIsOpen = true;
            _map.FillArea(row, col, height, width, '|', '|', '-');
        }
    }

    // Returns whether the gate is currently open.
    public bool IsOpen()
    {
        return _gateIsOpen;
    }

    // Checks whether the player has collected all the required pieces of the gate code.
    public bool IsReadyToOpen()
    {
        if (_gateCode.HasFullCode())
        {
            return true;
        }

        return false;
    }

    // Changes the gate's state to open.
    public void SetOpen()
    {
        _gateIsOpen = true;
    }

    // Prompts the player to enter the gate code and checks whether it is correct.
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

    // Reads and returns the code entered by the player in the console.
    public string GetCodeInput()
    {
        return Console.ReadLine();
    }

    // Checks whether the player is standing directly in front of the gate.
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