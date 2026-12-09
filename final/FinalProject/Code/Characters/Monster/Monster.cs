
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

    // Brain of monster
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

    public bool IsTimeToMoveMonster()
    {
        bool move = _monsterAction.IsTimeToMove();
        return move;
    }

    public Map GetMap()
    {
        return _map;
    }

    public Stopwatch GetAttackTimer()
    {
        return _attackTimer;
    }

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
