using System.Diagnostics;

public class Monster : Character
{
    private Map _map;
    private MonsterAction _monsterAction;
    private MonsterPatrol _monsterPatrol;
    private _MonsterState _currentMonsterState = _MonsterState.Patrol;
    private int _alertDistance = 5;
    private Stopwatch _attackTimer = new Stopwatch();
    private int _attackCooldown = 1;
    private int _chaseRate = 310;

    // Represents the different behavior states the monster can be in.
    private enum _MonsterState
    {
        Patrol,
        Chase,
        Search,
        ReturnToPatrol
    }

    // Initializes the monster, creates its patrol area, and starts its patrol behavior.
    public Monster(Map map)
    {
        _map = map;

        (int rowAmt, int colAmt) = _map.GetMapDimensions();
        _monsterPatrol = new MonsterPatrol(this, rowAmt / 2, colAmt / 2, 4, 7);
        _monsterPatrol.Patrol();

        _monsterAction = new MonsterAction(this, _monsterPatrol);
    }

    // Returns the monster's current behavior state.
    public Enum GetCurrentMonsterState()
    {
        return _currentMonsterState;
    }

    // Checks whether the monster is currently patrolling.
    public bool IsPatrolling()
    {
        return _currentMonsterState == _MonsterState.Patrol;
    }

    // Checks whether the monster is currently chasing the player.
    public bool IsChasing()
    {
        return _currentMonsterState == _MonsterState.Chase;
    }

    // Checks whether the monster is currently searching for the player.
    public bool IsSearching()
    {
        return _currentMonsterState == _MonsterState.Search;
    }

    // Checks whether the monster is returning to its patrol area.
    public bool IsReturningToPatrol()
    {
        return _currentMonsterState == _MonsterState.ReturnToPatrol;
    }

    // Changes the monster's current state to Patrol.
    public void SetPatrolState()
    {
        _currentMonsterState = _MonsterState.Patrol;
    }

    // Changes the monster's current state to Chase.
    public void SetChaseState()
    {
        _currentMonsterState = _MonsterState.Chase;
    }

    // Changes the monster's current state to Search.
    public void SetSearchState()
    {
        _currentMonsterState = _MonsterState.Search;
    }

    // Changes the monster's current state to ReturnToPatrol.
    public void SetReturnToPatrolState()
    {
        _currentMonsterState = _MonsterState.ReturnToPatrol;
    }

    // Brain of monster
    // Determines which behavior the monster should perform based on its current state and the player's position.
    public void UpdateBehavior(int targetRow, int targetCol)
    {
        if (_currentMonsterState == _MonsterState.Patrol)
        {
            // If it's patrolling and sees a player
            if (IsNearPlayer(targetRow, targetCol, out int rowGap, out int colGap))
            {
                // Start chasining player faster than patrol speed
                _monsterAction.SetMovementDelay(_chaseRate);
                _monsterAction.Chase(targetRow, targetCol);
            }
            else
            {
                // If it doesn't see a player, keep moving
                _monsterAction.SetMovementDelay(1000);
                _monsterPatrol.Patrol();
            }
        }
        else if (_currentMonsterState == _MonsterState.Chase)
        {
            // Console.WriteLine("Entering Chase branch");
            _monsterAction.Chase(targetRow, targetCol);
            // Console.WriteLine("Chasing");
        }
        else if (_currentMonsterState == _MonsterState.Search)
        {
            _monsterAction.Search(targetRow, targetCol);
        }
        else if (_currentMonsterState == _MonsterState.ReturnToPatrol)
        {
            (int returnRow, int returnCol) = _monsterAction.GetReturnRow();
            _monsterAction.SetMovementDelay(1000);
            _monsterAction.ReturnToPatrol(returnRow, returnCol);
        }
    }

    // Determines whether the player is close enough for the monster to detect them.
    public bool IsNearPlayer(int targetRow, int targetCol, out int rowGap, out int colGap) // y, x
    {
        // Get monster position
        (int mRow, int mCol) = GetPosition();

        // Calculate distance to player
        // target minus monster = direction from monster to player
        // start with where you want to go (the target)
        rowGap = targetRow - mRow; // y
        colGap = targetCol - mCol; // x

        // Pythagorean Theorum (straight line distance)
        double distance = Math.Sqrt(Math.Pow(rowGap, 2) + Math.Pow(colGap, 2));

        // Return whether distance is within alert distance
        return distance < _alertDistance;
    }

    // Checks whether enough time has passed for the monster to move again.
    public bool IsTimeToMoveMonster()
    {
        bool move = _monsterAction.IsTimeToMove();
        return move;
    }

    // Returns the map that the monster belongs to.
    public Map GetMap()
    {
        return _map;
    }

    // Returns the stopwatch used to track the monster's attack cooldown.
    public Stopwatch GetAttackTimer()
    {
        return _attackTimer;
    }

    // Attacks the player and uses a timer to control how frequently damage can be dealt.
    public override void Interact()
    {
        // Attack player
        if (!_attackTimer.IsRunning) {
            _map.SubtractFromPlayerHealth(25);
            _attackTimer.Start();
        }

        if (_attackTimer.Elapsed.TotalSeconds >= _attackCooldown)
        {
            _map.SubtractFromPlayerHealth(25);
            _attackTimer.Restart();
        }
    }
}