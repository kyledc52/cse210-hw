
public class Monster : Character
{
    private Map _map;
    private MonsterAction _monsterAction;
    private MonsterPatrol _monsterPatrol;
    private _MonsterState _currentMonsterState = _MonsterState.Patrol;
    private int _alertDistance = 10;
    private enum _MonsterState
    {
        Patrol,
        Chase,
        Search,
        ReturnToPatrol
    }

    public Monster(Map map)
    {
        _map = map;

        (int rowAmt, int colAmt) = _map.GetRowColPos();
        _monsterPatrol = new MonsterPatrol(this, rowAmt / 2, colAmt / 2, 4, 7);
        _monsterPatrol.Patrol();

        _monsterAction = new MonsterAction(this, _monsterPatrol);
    }

    public Enum GetCurrentMonsterState()
    {
        return _currentMonsterState;
    }

    public bool IsPatrolling()
    {
        return _currentMonsterState == _MonsterState.Patrol;
    }

    public bool IsChasing()
    {
        return _currentMonsterState == _MonsterState.Chase;
    }

    public bool IsSearching()
    {
        return _currentMonsterState == _MonsterState.Search;
    }

    public bool IsReturningToPatrol()
    {
        return _currentMonsterState == _MonsterState.ReturnToPatrol;
    }

    public void SetPatrolState()
    {
        _currentMonsterState = _MonsterState.Patrol;
    }

    public void SetChaseState()
    {
        _currentMonsterState = _MonsterState.Chase;
    }

    public void SetSearchState()
    {
        _currentMonsterState = _MonsterState.Search;
    }

    public void SetReturnToPatrolState()
    {
        _currentMonsterState = _MonsterState.ReturnToPatrol;
    }

    public void UpdateBehavior(int targetRow, int targetCol)
    {
        if (_currentMonsterState == _MonsterState.Patrol)
        {
            if (IsNearPlayer(targetRow, targetCol, out int rowGap, out int colGap))
            {
                // Start chasining
                _monsterAction.SetMovementDelay(500);
                _monsterAction.Chase(targetRow, targetCol);
            }
            else
            {
                // Just keep patrolling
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
            _monsterAction.Search();
        }
        else if (_currentMonsterState == _MonsterState.ReturnToPatrol)
        {
            _monsterAction.SetMovementDelay(1000);
            _monsterAction.ReturnToPatrol();
        }
    }

    public bool IsNearPlayer(int targetRow, int targetCol, out int rowGap, out int colGap) // y, x
    {
        // Get monster position
        (int row, int col) monsterPos = GetPosition();

        // Calculate distance to player
        // target minus monster = direction from monster to player
        // start with where you want to go (the target)
        rowGap = targetRow - monsterPos.row; // y
        colGap = targetCol - monsterPos.col; // x

        // Pythagorean Theorum (straight line distance)
        double distance = Math.Sqrt(Math.Pow(rowGap, 2) + Math.Pow(colGap, 2));

        // Return whether distance is within alert distance
        return distance < _alertDistance;
    }

    public bool IsTimeToMoveMonster()
    {
        bool move = _monsterAction.IsTimeToMove();
        return move;
    }

    public override void Interact()
    {

    }
}
