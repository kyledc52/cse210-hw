public class Player : Character
{
    private PlayerAction _playerAction;
    private PlayerState _currentState;

    private int _health = 100;

    public Player(int startRow, int startCol, Map map)
    {
        SetPosition(startRow, startCol);

        _playerAction = new PlayerAction(this, map);
    }

    private enum PlayerState
    {
        Idle,
        Forward,
        Backwards,
        Left,
        Right
    }

    public int GetHealth()
    {
        return _health;
    }

    public void SubtractAmountFromHealth(int healthAmt)
    {
        _health = _health - healthAmt;

        if (_health < 0)
        {
            _health = 0;
        }
    }

    public void UpdateUserPosition()
    {
        _playerAction.Move();
    }

    public bool IsIdleing()
    {
        return _currentState == PlayerState.Idle;
    }

    public bool IsMovingForward()
    {
        return _currentState == PlayerState.Forward;
    }

    public bool IsMovingBackwards()
    {
        return _currentState == PlayerState.Backwards;
    }

    public bool IsMovingLeft()
    {
        return _currentState == PlayerState.Left;
    }

    public bool IsMovingRight()
    {
        return _currentState == PlayerState.Right;
    }

    public void SetIdleState()
    {
        _currentState = PlayerState.Idle;
    }

    public void SetForwardState()
    {
        _currentState = PlayerState.Forward;
    }

    public void SetBackwardsState()
    {
        _currentState = PlayerState.Backwards;
    }

    public void SetLeftState()
    {
        _currentState = PlayerState.Left;
    }

    public void SetRightState()
    {
        _currentState = PlayerState.Right;
    }

    // Allows the player to interact with objects.
    public override void Interact()
    {
        _playerAction.InteractWithCrate();
        _playerAction.InteractWithGate();
    }
}