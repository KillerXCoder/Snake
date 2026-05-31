using Snake.Core;

namespace Snake.ConsoleUI;

public sealed class ConsoleInputHandler : IInputHandler
{
    public Direction ReadDirection(Direction currentDirection, TimeSpan timeout)
    {
        var selectedDirection = currentDirection;
        var startedAt = DateTime.UtcNow;
        var directionChanged = false;

        while (DateTime.UtcNow - startedAt <= timeout)
        {
            if (!Console.KeyAvailable)
            {
                continue;
            }

            var pressedKey = Console.ReadKey(intercept: true).Key;

            if (directionChanged)
            {
                continue;
            }

            var newDirection = ToDirection(pressedKey);

            if (newDirection is null || IsOppositeDirection(currentDirection, newDirection.Value))
            {
                continue;
            }

            selectedDirection = newDirection.Value;
            directionChanged = true;
        }

        return selectedDirection;
    }

    private static Direction? ToDirection(ConsoleKey key)
    {
        return key switch
        {
            ConsoleKey.UpArrow => Direction.Up,
            ConsoleKey.DownArrow => Direction.Down,
            ConsoleKey.LeftArrow => Direction.Left,
            ConsoleKey.RightArrow => Direction.Right,
            _ => null
        };
    }

    private static bool IsOppositeDirection(Direction currentDirection, Direction newDirection)
    {
        return currentDirection == Direction.Up && newDirection == Direction.Down
            || currentDirection == Direction.Down && newDirection == Direction.Up
            || currentDirection == Direction.Left && newDirection == Direction.Right
            || currentDirection == Direction.Right && newDirection == Direction.Left;
    }
}
