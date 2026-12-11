public class MonsterPatrol
{
    public Monster _monster;
    private int _centerRow;
    private int _centerCol;
    private int _radiusRow;
    private int _radiusCol;
    private double _angle = 0;
    private double _step = 0.25;
    private int _direction = 1;

    private List<(int, int)> _patrolPoints = new List<(int, int)>();

    // Initializes the monster's patrol area and calculates the points along its elliptical path.
    public MonsterPatrol(Monster monster, int centerRow, int centerCol, int radiusRow, int radiusCol)
    {
        _monster = monster;
        _centerRow = centerRow;
        _centerCol = centerCol;
        _radiusRow = radiusRow;
        _radiusCol = radiusCol;

        CalculatePatrolPoints();
    }

    // Returns the list of coordinates that make up the monster's patrol path.
    public List<(int, int)> GetPatrolPoints()
    {
        return _patrolPoints;
    }

    // Makes the monster change movement direction (5%)
    private void RandomlyChangeDirection()
    {
        if (new Random().Next(0, 100) < 5)
        {
            _direction *= -1;
        }
    }

    // Moves the monster to the next position along its elliptical patrol path.
    public void Patrol()
    {
        // Triangles tell us where a point is on a circle
        RandomlyChangeDirection();
        _angle += _step * _direction;

        // Cosine is X value -> links with columns
        // Cosine gives us the X value (col value)
        int col = _centerCol + (int)Math.Round(_radiusCol * Math.Cos(_angle)); // x

        // Sin is Y value -> links with rows
        // Sin gives us the Y value (row value)
        int row = _centerRow + (int)Math.Round(_radiusRow * Math.Sin(_angle)); // y

        _monster.SetPosition(row, col);
    }

    // Calculates the angle that corresponds to a given position so the monster can resume its patrol from that location.
    public void SetPatrolPosition(int targetRow, int targetCol)
    {
        // Calculate the position's relative distance from the center of the ellipse.
        // Divide by the radius to undo the scaling used in the ellipse calculation.
        double colRatio = (targetCol - _centerCol) / (double)_radiusCol;
        double rowRatio = (targetRow - _centerRow) / (double)_radiusRow;

        // Use Atan2 to calculate the angle of this position around the ellipse.
        // This allows the monster to resume its patrol from the correct point.
        _angle = Math.Atan2(rowRatio, colRatio);
    }

    // Generates and stores the unique coordinates along the monster's elliptical patrol path.
    private void CalculatePatrolPoints()
    {
        // One full rotation is equivalent to 2 Pi radians (360 degrees)
        for (double angle = 0; angle <= Math.PI * 2; angle += _step)
        {
            int col = _centerCol + (int)Math.Round(_radiusCol * Math.Cos(angle));
            int row = _centerRow + (int)Math.Round(_radiusRow * Math.Sin(angle));

            // Skip the duplicate values
            if (!_patrolPoints.Contains((row,col)))
            {
                _patrolPoints.Add((row, col));
            }
        }
    }

    // Finds and returns the patrol point that is closest to the monster's current position.
    public (int, int) GetClosestPoint()
    {
        (int mRow, int mCol) = _monster.GetPosition();
        (int closestRow, int closestCol) closestPoint = (0, 0);

        // Loop through and compare all row and col values to monster value and pick closest one
        double closestDistance = double.MaxValue;
        for (int i = 0; i < _patrolPoints.Count; i++)
        {
            (int patrolPointRow, int patrolPointCol) = _patrolPoints[i];

            // Get distance between monster and current patrol point
            double distanceToPatrolPoint = CalculateDistance((mRow, mCol), (patrolPointRow, patrolPointCol));

            // Compare patrol point distance to closest distance
            if (distanceToPatrolPoint < closestDistance)
            {
                closestPoint = _patrolPoints[i];
                closestDistance = distanceToPatrolPoint;
            }
        }

        return closestPoint;
    }

    // Calculates the straight-line distance between two positions on the map.
    private double CalculateDistance((int row1, int col1) pos1, (int row2, int col2) pos2)
    {
        // Distance formula
        double distance = Math.Sqrt(
            Math.Pow(pos2.col2 - pos1.col1, 2) +
            Math.Pow(pos2.row2 - pos1.row1, 2));

        return distance;
    }
}