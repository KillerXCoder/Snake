namespace Snake.Core;

public sealed class Board
{
    public Board(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public int Width { get; }

    public int Height { get; }

    public bool IsWall(Position position)
    {
        return position.X == 0
            || position.X == Width - 1
            || position.Y == 0
            || position.Y == Height - 1;
    }
}
