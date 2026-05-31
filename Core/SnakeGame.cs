namespace Snake.Core;

public sealed class SnakeGame
{
    private readonly Board _board;
    private readonly GameSettings _settings;
    private readonly IInputHandler _inputHandler;
    private readonly IRenderer _renderer;
    private readonly Random _random;
    private readonly Snake _snake;
    private readonly Food _food;

    private int _score;
    private bool _isGameOver;

    public SnakeGame(
        Board board,
        GameSettings settings,
        IInputHandler inputHandler,
        IRenderer renderer,
        Random random)
    {
        _board = board;
        _settings = settings;
        _inputHandler = inputHandler;
        _renderer = renderer;
        _random = random;

        _score = settings.InitialScore;
        _snake = new Snake(new Position(board.Width / 2, board.Height / 2), Direction.Right);
        _food = Food.CreateInitial(board, random);
    }

    public void Run()
    {
        _renderer.Prepare(_board);

        while (!_isGameOver)
        {
            PlayOneTurn();
        }

        _renderer.DrawGameOver(_board, _score);
    }

    private void PlayOneTurn()
    {
        _renderer.Clear();
        CheckWallCollision();
        _renderer.DrawBoard(_board);

        if (_snake.Head == _food.Position)
        {
            _score++;
            _food.MoveToNextPosition(_board, _random);
        }

        _renderer.DrawSnakeBody(_snake);
        CheckBodyCollision();

        if (_isGameOver)
        {
            return;
        }

        _renderer.DrawSnakeHead(_snake);
        _renderer.DrawFood(_food);

        var nextDirection = _inputHandler.ReadDirection(_snake.Direction, _settings.TickDuration);
        _snake.ChangeDirection(nextDirection);
        _snake.Move(_score);
    }

    private void CheckWallCollision()
    {
        if (_board.IsWall(_snake.Head))
        {
            _isGameOver = true;
        }
    }

    private void CheckBodyCollision()
    {
        if (_snake.IsTouchingOwnBody())
        {
            _isGameOver = true;
        }
    }
}
