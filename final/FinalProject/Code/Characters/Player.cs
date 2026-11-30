public class Player : Character
{
    private Map _map;
    private PlayerAction _playerAction;
    private PlayerState _currentState;

    public Player(int startRow, int startCol, Map map)
    {
        SetPosition(startRow, startCol);

        _playerAction = new PlayerAction(this, map);
        _map = map;
    }

    private enum PlayerState
    {
        Idle,
        Forward,
        Backwards,
        Left,
        Right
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

    public override void Interact()
    {

    }
}