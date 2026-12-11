using System.Diagnostics;

public class MonsterAction
{
    private Monster _monster;
    private MonsterPatrol _monsterPatrol;

    private DateTime _lastMoveTime = DateTime.Now;
    private Stopwatch _searchTimer = new Stopwatch();
    private int _movementDelay = 1000;
    private int _searchDelay = 6;
    private int _lastSeenPosRow;
    private int _lastSeenPosCol;
    private int _returnTargetRow;
    private int _returnTargetCol;
    private bool _isNextToPlayerPosition;

    // Initializes the monster's actions and gives it access to its patrol behavior.
    public MonsterAction(Monster monster, MonsterPatrol mPatrol)
    {
        _monster = monster;
        _monsterPatrol = mPatrol;
    }

    // Returns the coordinates of the location the monster should return to when resuming its patrol.
    public (int, int) GetReturnRow()
    {
        return (_returnTargetRow, _returnTargetCol);
    }

    // Sets how many milliseconds the monster must wait before moving again.
    public void SetMovementDelay(int milliseconds)
    {
        _movementDelay = milliseconds;
    } 

    // Checks whether enough time has passed for the monster to make its next move.
    public bool IsTimeToMove()
    {
        // Count up til we get to movement delay value
        if ((DateTime.Now - _lastMoveTime).TotalMilliseconds >= _movementDelay)
        {
            _lastMoveTime = DateTime.Now;
            return true;
        }
        
        // Console.WriteLine("Time to not move!");
        return false;
    }

    // Calculates the monster's next position by moving one space toward the target.
    private (int row, int col) GetNextPosition(int newRow, int newCol, int rowGap, int colGap)
    {
        // What path should the monster take (take the biggest gap first until we reach the player)
        if (Math.Abs(rowGap) >= Math.Abs(colGap))
        {
            // if the row gap is larger than the col gap -> take rowGap route
            newRow += Math.Sign(rowGap);
        }
        else
        {
            // if the col gap is larger than the row gap, take the col gap route
            newCol += Math.Sign(colGap);
        }

        return (newRow, newCol);
    }

    // Updates the monster's position and checks whether it is directly next to the player.
    // newRow = The row the monster is trying to move to.
    // targetRow = The row the player is currently standing on.
    public void UpdateMonsterPosition(int nextMonsterRow, int nextMonsterCol, int playerRow, int playerCol, bool stopBeforeTarget)
    {
        if (stopBeforeTarget && nextMonsterRow == playerRow && nextMonsterCol == playerCol)
        {
            // don't move onto the player
            return;
        }
        else
        {
            // Player isn't here
            _monster.SetPosition(nextMonsterRow, nextMonsterCol);
        }

        // Check the monster's actual position after attempting to move
        (int mRow, int mCol) = _monster.GetPosition();

        int rowDistance = Math.Abs(nextMonsterRow - playerRow);
        int colDistance = Math.Abs(nextMonsterCol - playerCol);

        _isNextToPlayerPosition = rowDistance + colDistance == 1; // 0 + 1 or 1 + 0
    }

    // Moves the monster one space at a time toward a target and handles attacking when next to the player.
    // Makes monster move to specified target using SetPosition() -> Map uses those values to move
    // runs 1 space at a time
    private void MoveTowards(int targetRow, int targetCol, bool stopBeforeTarget = false)
    {
        // Get amount of space between monster and target
        (int mRow, int mCol) = _monster.GetPosition();
        int newRow = mRow;
        int newCol = mCol;
        int rowGap = targetRow - mRow; // y
        int colGap = targetCol - mCol; // x

        // Used for Search()
        if (rowGap == 0 && colGap == 0) {
            // Monster has arrived :)
            return;
        } 

        // Get the monsters next moving position on the map.
        (newRow, newCol) = GetNextPosition(newRow, newCol, rowGap, colGap);

        // Move the monster to the correct position
        UpdateMonsterPosition(newRow, newCol, targetRow, targetCol, stopBeforeTarget);

        if (_isNextToPlayerPosition && _monster.IsChasing())
        {
            _monster.Interact();
        }
        else
        {
            _monster.GetAttackTimer().Reset();
        }
    }


    // Makes monster move toward the player's current location while keeping track of where the player was last seen.
    // Tells monster where to go to chase the player down.
    public void Chase(int targetRow, int targetCol)
    {
        // Get monster position
        (int mRow, int mCol) = _monster.GetPosition();

        // We need this if statement in case the player goes out of distance.
        if (_monster.IsNearPlayer(targetRow, targetCol, out int rowGap, out int colGap))
        {
            _monster.SetChaseState();

            MoveTowards(targetRow, targetCol, true);

            _lastSeenPosRow = targetRow;
            _lastSeenPosCol = targetCol;
        }
        else
        {
            _monster.SetSearchState();
            Search(targetRow, targetCol);
        }
    }

    // Searches the player's last known location and starts a timer before returning to patrol.
    public void Search(int targetRow, int targetCol)
    {
        // Break out of search if player is near by
        if (_monster.IsNearPlayer(targetRow, targetCol, out int rowGap, out int colGap))
        {
            _searchTimer.Stop();
            _searchTimer.Reset();
            _monster.SetChaseState();
            return;
        }

        // Search for 6 seconds
        // if monster is at last seen postion
        if (_monster.GetPosition() == (_lastSeenPosRow, _lastSeenPosCol))
        {
            _searchTimer.Start(); 
            if (_searchTimer.Elapsed.TotalSeconds >= _searchDelay)
            {
                _searchTimer.Stop();

                // Return to patrol
                _searchTimer.Reset();
                (_returnTargetRow, _returnTargetCol) = _monsterPatrol.GetClosestPoint();
                _monster.SetReturnToPatrolState();
                ReturnToPatrol(_returnTargetRow, _returnTargetCol);
            }

            return;
        }

        // Move to location
        MoveTowards(_lastSeenPosRow, _lastSeenPosCol);
    }

    // Moves the monster back to its patrol area and resumes its patrol behavior once it arrives.
    public void ReturnToPatrol(int targetRow, int targetCol)
    {
        MoveTowards(targetRow, targetCol);

        // Get updated position
        (int mRow, int mCol) = _monster.GetPosition();

        if (mRow == targetRow && mCol == targetCol)
        {
            // Classify where to start patrolling???
            _monsterPatrol.SetPatrolPosition(targetRow, targetCol);
            _monster.SetPatrolState();
            _monsterPatrol.Patrol();
        }
    }
}