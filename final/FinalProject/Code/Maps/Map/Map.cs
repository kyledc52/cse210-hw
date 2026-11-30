using System;
using System.Collections.Generic;

public class Map
{
    List<List<char>> _map = new List<List<char>>();
    private string _mapName;
    private int _rowAmt = 0;
    private int _colAmt = 0;
    private bool _isMainMap;
    private Gate gate = new Gate();
    private Generator _generator = new Generator();
    private Monster _monster;
    private Player _player;
    private char _charUnderMonster;
    private char _charUnderPlayer;

    public Map(string mapName, int rowAmt, int colAmt, bool isMainMap = false)
    {
        _mapName = mapName;
        _rowAmt = rowAmt;
        _colAmt = colAmt;
        _isMainMap = isMainMap;

        _monster = new Monster(this);
        _player = new Player(0, 0, this);

        GenerateMap();

        if (_isMainMap)
        {
            GenerateObjects();
            PlacePlayer();
            PlaceMonster();
        }
    }

    public (int, int) GetMonsterPosition()
    {
        return _monster.GetPosition();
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
        _charUnderPlayer = _map[newRow][newCol];

        if (_charUnderPlayer == 'M')
        {
            _charUnderPlayer = '-';
        }

        _map[newRow][newCol] = 'P';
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

    public void MovePlayer()
    {
        (int oldRow, int oldCol) = _player.GetPosition();
        _map[oldRow][oldCol] = _charUnderPlayer;

        _player.UpdateUserPosition();

        PlacePlayer();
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
        GenerateGenerator();
    }

    private void GenerateGenerator()
    {
        if (!_isMainMap)
        {
            return;
        }

        int row = 13, col = 12, height = 2, width = 3;

        FillArea(row, col, height, width, '[', ']');

        _generator.SetIndex(row, col);
        _generator.SetSize(height, width);
    }

    private void GenerateGate()
    {
        int len = _map[0].Count;

        int leftMiddle = (len - 1) / 2;
        int rightMiddle = len / 2;

        int gateStart = leftMiddle - 1;
        int gateEnd = rightMiddle + 2;

        int width = gateEnd - gateStart;

        FillArea(0, gateStart, 1, width, '|', '|', '=');

        gate.SetIndex(0, gateEnd);
        gate.SetSize(1, width);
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