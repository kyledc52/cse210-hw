using System;
using System.Collections.Generic;

public class Map
{
    List<List<char>> _map = new List<List<char>>();
    List<MapObject> _objects = new List<MapObject>();
    private string _mapName;
    private int _rowAmt = 0;
    private int _colAmt = 0;
    private bool _isMainMap;
    private Gate _gate;
    private Generator _generator;
    private Monster _monster;
    private Player _player;
    private CrateGroup _crateGroup;
    private CrateInteraction _crateInteraction;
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
        _generator = new Generator(13, 12, 2, 3);
        _crateGroup = new CrateGroup();
        _crateInteraction = new CrateInteraction();

        GenerateMap();

        if (_isMainMap)
        {
            GenerateObjects();
            PlacePlayer();
            PlaceMonster();
        }
    }

    public void SubtractFromPlayerHealth(int amt)
    {
        _player.SubtractAmountFromHealth(25);
    }

    public (int, int) GetMonsterPosition()
    {
        return _monster.GetPosition();
    }

    public void InteractWithCrate()
    {
        (int playerRow, int playerCol) = _player.GetPosition();
        List<Crate> crates = _crateGroup.GetCratesList();

        foreach (Crate crate in crates)
        {
            if (crate.IsNextTo(playerRow, playerCol) && !crate.IsOpened())
            {
                crate.SetOpen();

                (int row, int col, int height, int width) = crate.GetBounds();
                FillArea(row, col, height, width, crate.GetDisplayCharacter(), crate.GetDisplayCharacter());
                
                return;
            }
        }
    }

    public bool IsPositionBlocked(int targetRow, int targetCol)
    {
        for (int i = 0; i < _objects.Count; i++)
        {
            MapObject obj = _objects[i];
            
            // Get object position
            // row goes with height & col goes with width
            (int row, int col, int height, int width) = obj.GetBounds();

            if (targetRow >= row && targetRow < row + height)
            {
                if (targetCol >= col && targetCol < col + width)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public (int, int) GetRowColPos()
    {
        return (_rowAmt, _colAmt);
    }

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

    public void MovePlayer()
    {
        (int oldRow, int oldCol) = _player.GetPosition();
        _map[oldRow][oldCol] = _charUnderPlayer;

        // Calls move() in player
        _player.UpdateUserPosition();

        PlacePlayer();
    }

    public bool IsInsideMap(int targetRow, int targetCol)
    {
        if (targetRow >= 0 && targetRow < _rowAmt)
        {
            // Inside row dimension
            if (targetCol >= 0 && targetCol < _colAmt)
            {
                // Inside col dimension
                return true;
            }
        }
        
        return false;
    }

    public void MoveMonster()
    {
        (int oldRow, int oldCol) = _monster.GetPosition();
        _map[oldRow][oldCol] = _charUnderMonster;

        (int pRow, int pCol) = _player.GetPosition();

        _monster.UpdateBehavior(pRow, pCol);

        PlaceMonster();
    }

    public void MoveMonsterIfReady()
    {
        if (_monster.IsTimeToMoveMonster())
        {
            MoveMonster();
        }
    }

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

    public void GenerateObjects()
    {
        GenerateGate();
        _objects.Add(_gate);

        GenerateGenerator();
        _objects.Add(_generator);

        GenerateCrates();
    }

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
            Crate crate = new Crate(row, col, 1, 1);
            _crateGroup.AddCrate(crate);
            
            _objects.Add(crate);

            FillArea(row, col, 1, 1, 'C', 'C');
        }
    }

    private void GenerateGenerator()
    {
        if (!_isMainMap)
        {
            return;
        }

        (int row, int col, int height, int width) = _generator.GetBounds();

        FillArea(row, col, height, width, '[', ']');

        _generator.SetIndex(row, col);
        _generator.SetSize(height, width);
    }

    private void GenerateGate()
    {
        int gateWidth = 5; // Right Center
        int gateStart = (_colAmt - gateWidth) / 2; // Left Center

        _gate = new Gate(0, gateStart, 1, gateWidth);

        FillArea(0, gateStart, 1, gateWidth, '|', '|', '=');
    }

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
    }

    public void ChangeChar(int row, int col, char c)
    {
        _map[row][col] = c;
    }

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