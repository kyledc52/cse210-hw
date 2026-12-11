public class Player : Character
{
    private PlayerAction _playerAction;
    private PlayerState _currentState;
    private int _health = 100;

    // Initializes the player at the starting coordinates and creates its action handler.
    public Player(int startRow, int startCol, Map map)
    {
        SetPosition(startRow, startCol);

        _playerAction = new PlayerAction(this, map);
    }

    // Represents the different movement states the player can be in.
    private enum PlayerState
    {
        Idle,
        Forward,
        Backwards,
        Left,
        Right
    }

    // Returns the player's current health.
    public int GetHealth()
    {
        return _health;
    }

    // Reduces the player's health by the specified amount without allowing it to drop below zero.
    public void SubtractAmountFromHealth(int healthAmt)
    {
        _health = _health - healthAmt;

        if (_health < 0)
        {
            _health = 0;
        }
    }

    // Updates the player's position based on their current movement input.
    public void UpdateUserPosition()
    {
        _playerAction.Move();
    }

    // Checks whether the player is currently idle.
    public bool IsIdleing()
    {
        return _currentState == PlayerState.Idle;
    }

    // Checks whether the player is moving forward.
    public bool IsMovingForward()
    {
        return _currentState == PlayerState.Forward;
    }

    // Checks whether the player is moving backward.
    public bool IsMovingBackwards()
    {
        return _currentState == PlayerState.Backwards;
    }

    // Checks whether the player is moving left.
    public bool IsMovingLeft()
    {
        return _currentState == PlayerState.Left;
    }

    // Checks whether the player is moving right.
    public bool IsMovingRight()
    {
        return _currentState == PlayerState.Right;
    }

    // Changes the player's current state to Idle.
    public void SetIdleState()
    {
        _currentState = PlayerState.Idle;
    }

    // Changes the player's current state to Forward.
    public void SetForwardState()
    {
        _currentState = PlayerState.Forward;
    }

    // Changes the player's current state to Backwards.
    public void SetBackwardsState()
    {
        _currentState = PlayerState.Backwards;
    }

    // Changes the player's current state to Left.
    public void SetLeftState()
    {
        _currentState = PlayerState.Left;
    }

    // Changes the player's current state to Right.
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