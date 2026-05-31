namespace Snake.Core;

public sealed class Food
{
    public Food(Position position)
    {
        Position = position;
    }

    public Position Position { get; private set; }

    public static Food CreateInitial(Board board, Random random)
    {
        return new Food(new Position(
            random.Next(0, board.Width),
            random.Next(0, board.Height)));
    }

    public void MoveToNextPosition(Board board, Random random)
    {
        Position = new Position(
            random.Next(1, board.Width - 2),
            random.Next(1, board.Height - 2));
    }
}
