using System;
using System.Collections.Generic;

public class Map
{
    private List<List<char>> _map = new List<List<char>>();
    private List<MapObject> _objects = new List<MapObject>();
    private GateCode _gateCode = new GateCode();
    private WordUnscrableGame _wordGame = new WordUnscrableGame();
    private Gate _gate;
    private Monster _monster;
    private Player _player;
    private CrateGroup _crateGroup;
    private string _mapName;
    private int _rowAmt = 0;
    private int _colAmt = 0;
    private bool _isMainMap;
    private char _charUnderMonster;
    private char _charUnderPlayer;

    public Map(string mapName, int rowAmt, int colAmt, bool isMainMap = false)
    {
        _mapName = mapName;
        _rowAmt = rowAmt;
        _colAmt = colAmt;
        _isMainMap = isMainMap;

        _monster = new Monster(this);
        _player = new Player(14, 0, this);
        _crateGroup = new CrateGroup();

        GenerateMap();

        if (_isMainMap)
        {
            GenerateObjects();
            PlacePlayer();
            PlaceMonster();
        }
    }

    // Return gate object
    public Gate GetGate()
    {
        return _gate;
    }

    // Return the correct gate code
    public GateCode GetGateCode()
    {
        return _gateCode;
    }

    // Allows the player to interact with objects
    public void InteractWithPlayer()
    {
        _player.Interact();
    }
    
    // Returns if the player was defeated.
    public bool PlayerHealthIsZero()
    {
        if (_player.GetHealth() == 0)
        {
            return true;
        }

        return false;
    }

    // Remove health from plauyer
    public void SubtractFromPlayerHealth(int amt)
    {
        _player.SubtractAmountFromHealth(25);
    }

    // Returns current monster position
    public (int, int) GetMonsterPosition()
    {
        return _monster.GetPosition();
    }

    // Returns the group of crates
    public CrateGroup GetCrateGroup()
    {
        return _crateGroup;
    }

    // Returns the scramble game to be used for interaction
    public WordUnscrableGame GetWordGame()
    {
        return _wordGame;
    }

    // Returns true if the player walked inside the gate. It's used to detect if the player escaped,
    // which means the player won.
    public bool HasEnteredGate()
    {
        (int playerRow, int playerCol) = _player.GetPosition();

        return _gate.IsOpen() && _gate.IsInsideObject(playerRow, playerCol);
    }

    // Checks whether the specified position is occupied by a map object. Commentary added to help understand method
    public bool IsPositionBlocked(int nextRowPos, int nextColPos)
    {
        for (int i = 0; i < _objects.Count; i++)
        {
            MapObject obj = _objects[i];

            if (obj is Gate gate && gate.IsOpen())
            {
                // Skip through the rest of the iteration
                continue;
            }
            
            // row goes with height & col goes with width
            (int objRow, int objCol, int objHeight, int objWidth) = obj.GetBounds();

            int objRowEnd = objRow + objHeight;
            int objColEnd = objCol + objWidth;
        
            // Check if the next row position is within the objects verticle boundaries.
            // nextRowPos >= objRow -> next row position is at or below objects starting row
            // nextRowPos < objRowEnd -> next column position is before objects ending row
            if (nextRowPos >= objRow && nextRowPos < objRowEnd) // Down is greater and up is less
            {
                // Check if next column position is within the object's horizontal boundaries.
                // nextColPos >= objCol -> next column position is at or to the right of object column
                // nextColPos < objColEnd -> next column position is before the objects ending column
                if (nextColPos >= objCol && nextColPos < objColEnd)
                {
                    // Both conditions are true, which means the the next row position and next column position
                    // are inside the object object.
                    return true;
                }
            }
        }

        // No objects are in next row position and next column position.
        return false;
    }

    // Returns the dimensions of the map
    public (int, int) GetMapDimensions()
    {
        return (_rowAmt, _colAmt);
    }

    // Places the monster on the map
    private void PlaceMonster()
    {
        (int row, int col) = _monster.GetPosition();
        _charUnderMonster = _map[row][col];

        if (_charUnderPlayer == 'P')
        {
            _charUnderPlayer = '-';
        }

        _map[row][col] = 'M';
    }

    // Places the player on the map.
    private void PlacePlayer()
    {
        (int newRow, int newCol) = _player.GetPosition();

        // if the player is not inside the map
        if (!IsInsideMap(newRow, newCol)) { return; }

        _charUnderPlayer = _map[newRow][newCol];

        if (_charUnderPlayer == 'M')
        {
            _charUnderPlayer = '-';
        }

        _map[newRow][newCol] = 'P';
    }

    // Updates the player's position.
    public void MovePlayer()
    {
        (int oldRow, int oldCol) = _player.GetPosition();
        _map[oldRow][oldCol] = _charUnderPlayer;

        // Calls move() in player
        _player.UpdateUserPosition();

        PlacePlayer();
    }

    // Forces the player to stay inside the map.
    public bool IsInsideMap(int nextRow, int nextCol)
    {
        if (nextRow >= 0 && nextRow < _rowAmt)
        {
            // Inside row dimension
            if (nextCol >= 0 && nextCol < _colAmt)
            {
                // Inside col dimension
                return true;
            }
        }
        
        return false;
    }

    // Updates monster postion
    public void MoveMonster()
    {
        (int oldRow, int oldCol) = _monster.GetPosition();
        _map[oldRow][oldCol] = _charUnderMonster;

        (int pRow, int pCol) = _player.GetPosition();

        _monster.UpdateBehavior(pRow, pCol);

        PlaceMonster();
    }

    // Moves the monster on a delay
    public void MoveMonsterIfReady()
    {
        if (_monster.IsTimeToMoveMonster())
        {
            MoveMonster();
        }
    }

    // Gets player movement input to see which way the player should move
    public void SetPlayerInput(ConsoleKey key)
    {
        if (key == ConsoleKey.W)
        {
            _player.SetForwardState();
        }
        else if (key == ConsoleKey.S)
        {
            _player.SetBackwardsState();
        }
        else if (key == ConsoleKey.A)
        {
            _player.SetLeftState();
        }
        else if (key == ConsoleKey.D)
        {
            _player.SetRightState();
        }
        else
        {
            _player.SetIdleState();
        }
    }

    // Generates all defined objects, like crates and the gate onto the map
    public void GenerateObjects()
    {
        GenerateGate();
        _objects.Add(_gate);

        GenerateCrates();
    }

    // Generates the crates onto the map
    public void GenerateCrates()
    {
        List<(int, int)> posList = [
            (3, 3),
            (4, 11),
            (9, 5),
            (11, 10)
        ];

        foreach (var (row, col) in posList)
        {
            Crate crate = new Crate(this, row, col, 1, 1);
            _crateGroup.AddCrate(crate);
            
            _objects.Add(crate);

            FillArea(row, col, 1, 1, 'C', 'C');
        }
    }

    // Generates the Gate onto the map
    private void GenerateGate()
    {
        int gateWidth = 5; // Right Center
        int gateStart = (_colAmt - gateWidth) / 2; // Left Center

        _gate = new Gate(_gateCode, this, 0, gateStart, 1, gateWidth);

        FillArea(0, gateStart, 1, gateWidth, '|', '|', '=');
    }

    // Generates the map
    private void GenerateMap()
    {
        for (int row = 0; row < _rowAmt; row++)
        {
            List<char> curRow = new List<char>();

            for (int col = 0; col < _colAmt; col++)
            {
                curRow.Add('-');
            }

            _map.Add(curRow);
        }
    }

    // Controls what the user sees on the map every 16 milliseconds.
    public void Display()
    {
        foreach (List<char> row in _map)
        {
            foreach (char c in row)
            {
                Console.Write($"  {c}  ");
            }

            Console.WriteLine();
        }

        Console.WriteLine($"Health: {_player.GetHealth()}      ");
        _gateCode.Display();
    }

    // Changes a character on the map
    public void ChangeChar(int row, int col, char c)
    {
        _map[row][col] = c;
    }

    // Changes a 2d area on the map
    public void FillArea(int row, int col, int height, int width,
        char startChar, char endChar, char middleChar = '~')
    {
        for (int r = row; r < row + height; r++)
        {
            for (int cl = col; cl < col + width; cl++)
            {
                if (cl == col)
                {
                    _map[r][cl] = startChar;
                }
                else if (cl == col + width - 1)
                {
                    _map[r][cl] = endChar;
                }
                else
                {
                    _map[r][cl] = middleChar;
                }
            }
        }
    }
}