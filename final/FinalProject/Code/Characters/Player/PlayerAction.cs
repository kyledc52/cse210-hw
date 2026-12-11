public class PlayerAction
{
    private Player _player;
    private Map _map;

    // Initializes the player's action handler with references to the player and the map.
    public PlayerAction(Player player, Map map)
    {
        _player = player;
        _map = map;
    }

    // Moves the player one space in the direction of their current movement state.
    public void Move()
    {
        (int row, int col) = _player.GetPosition();
        int newRow = row;
        int newCol = col;

        if (_player.IsMovingForward())
        {
            newRow = row - 1;
            newCol = col;
        }
        else if (_player.IsMovingBackwards())
        {
            newRow = row + 1;
            newCol = col;
        }
        else if (_player.IsMovingLeft())
        {
            newRow = row;
            newCol = col - 1;
        }
        else if (_player.IsMovingRight())
        {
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

    // Checks whether the monster is occupying the position the player is trying to move to.
    private bool IsMonsterAtPostion(int pRow, int pCol)
    {
        (int mRow, int mCol) = _map.GetMonsterPosition();

        return pRow == mRow && pCol == mCol;
    }

    // Checks whether the player is next to the gate and allows them to attempt to enter its code.
    public void InteractWithGate()
    {
        Gate gate = _map.GetGate();
        (int playerRow, int playerCol) = _player.GetPosition();

        if (gate.IsNextTo(playerRow, playerCol))
        {
            gate.EnterCode();
        }
    }

    // Checks whether the player is next to a closed crate and starts the word game to unlock it.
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