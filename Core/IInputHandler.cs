namespace Snake.Core;

public interface IInputHandler
{
    Direction ReadDirection(Direction currentDirection, TimeSpan timeout);
}
