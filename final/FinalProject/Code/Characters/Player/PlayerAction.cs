public class PlayerAction
{
    private Player _player;
    private Map _map;

    public PlayerAction(Player player, Map map)
    {
        _player = player;
        _map = map;
    }

    public void Move()
    {
        (int row, int col) = _player.GetPosition();
        int newRow = row;
        int newCol = col;

        if (_player.IsMovingForward())
        {
            // _player.SetPosition(row - 1, col);
            newRow = row - 1;
            newCol = col;
        }
        else if (_player.IsMovingBackwards())
        {
            // _player.SetPosition(row + 1, col);
            newRow = row + 1;
            newCol = col;
        }
        else if (_player.IsMovingLeft())
        {
            // _player.SetPosition(row, col - 1);
            newRow = row;
            // here
            newCol = col - 1;
        }
        else if (_player.IsMovingRight())
        {
            // _player.SetPosition(row, col + 1);
            newRow = row;
            newCol = col + 1;
        }
        else if (_player.IsIdleing())
        {
            _player.SetPosition(row, col);
        }

        // If the user is inside the map, set the postion
        if (_map.IsInsideMap(newRow, newCol) && !IsMonsterAtPostion(newRow, newCol) && !_map.IsPositionBlocked(newRow, newCol))
        {
            _player.SetPosition(newRow, newCol);
        }
    }

    // Checks to see if the player is going to go to where the monster is. We don't want that
    public bool IsMonsterAtPostion(int pRow, int pCol)
    {
        (int mRow, int mCol) = _map.GetMonsterPosition();

        return pRow == mRow && pCol == mCol;
    }

    public void InteractWithGate()
    {
        Gate gate = _map.GetGate();
        (int playerRow, int playerCol) = _player.GetPosition();

        if (gate.IsNextTo(playerRow, playerCol))
        {
            gate.EnterCode();
        }
    }

    public void InteractWithCrate()
    {
        CrateGroup crategroup = _map.GetCrateGroup();
        WordUnscrableGame wordGame = _map.GetWordGame();
        GateCode gateCode = _map.GetGateCode();

        (int playerRow, int playerCol) = _player.GetPosition();
        List<Crate> crates = crategroup.GetCratesList();

        foreach (Crate crate in crates)
        {
            if (crate.IsNextTo(playerRow, playerCol) && !crate.IsOpened())
            {
                // User opened crate
                bool userWonGame = wordGame.PlayScrambleGame();

                if (wordGame.WasGamePlayed()) {
                    Thread.Sleep(1000);
                    Console.Clear();
                }

                if (userWonGame)
                {
                    crate.SetOpen();
                    gateCode.SetRandomPieceActive();

                    (int row, int col, int height, int width) = crate.GetBounds();
                    _map.FillArea(row, col, height, width, crate.GetDisplayCharacter(), crate.GetDisplayCharacter());
                }
                
                return;
            }
        }
    }
}
