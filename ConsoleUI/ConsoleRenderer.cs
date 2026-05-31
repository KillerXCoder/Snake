using Snake.Core;

namespace Snake.ConsoleUI;

public sealed class ConsoleRenderer : IRenderer
{
    private const char Pixel = '■';

    public void Prepare(Board board)
    {
        Console.WindowHeight = board.Height;
        Console.WindowWidth = board.Width;
    }

    public void Clear()
    {
        Console.Clear();
    }

    public void DrawBoard(Board board)
    {
        for (var x = 0; x < board.Width; x++)
        {
            DrawAt(x, 0, Pixel);
            DrawAt(x, board.Height - 1, Pixel);
        }

        for (var y = 0; y < board.Height; y++)
        {
            DrawAt(0, y, Pixel);
            DrawAt(board.Width - 1, y, Pixel);
        }
    }

    public void DrawFood(Food food)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        DrawAt(food.Position, Pixel);
    }

    public void DrawSnakeBody(Core.Snake snake)
    {
        Console.ForegroundColor = ConsoleColor.Green;

        foreach (var position in snake.Body)
        {
            DrawAt(position, Pixel);
        }
    }

    public void DrawSnakeHead(Core.Snake snake)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        DrawAt(snake.Head, Pixel);
    }

    public void DrawGameOver(Board board, int score)
    {
        Console.SetCursorPosition(board.Width / 5, board.Height / 2);
        Console.WriteLine($"Game over, Score: {score}");
        Console.SetCursorPosition(board.Width / 5, board.Height / 2 + 1);
    }

    private static void DrawAt(Position position, char character)
    {
        DrawAt(position.X, position.Y, character);
    }

    private static void DrawAt(int x, int y, char character)
    {
        Console.SetCursorPosition(x, y);
        Console.Write(character);
    }
}
