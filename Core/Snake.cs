namespace Snake.Core;

public sealed class Snake
{
    private readonly List<Position> _body = new();

    public Snake(Position head, Direction direction)
    {
        Head = head;
        Direction = direction;
    }

    public Position Head { get; private set; }

    public Direction Direction { get; private set; }

    public IReadOnlyList<Position> Body => _body;

    public void ChangeDirection(Direction newDirection)
    {
        if (IsOppositeDirection(newDirection))
        {
            return;
        }

        Direction = newDirection;
    }

    public bool IsTouchingOwnBody()
    {
        return _body.Contains(Head);
    }

    public void Move(int maxBodyLength)
    {
        _body.Add(Head);
        Head = Head.Move(Direction);

        if (_body.Count > maxBodyLength)
        {
            _body.RemoveAt(0);
        }
    }

    private bool IsOppositeDirection(Direction newDirection)
    {
        return Direction == Direction.Up && newDirection == Direction.Down
            || Direction == Direction.Down && newDirection == Direction.Up
            || Direction == Direction.Left && newDirection == Direction.Right
            || Direction == Direction.Right && newDirection == Direction.Left;
    }
}
