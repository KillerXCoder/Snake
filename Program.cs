using Snake.ConsoleUI;
using Snake.Core;

var board = new Board(width: 32, height: 16);
var settings = new GameSettings(
    InitialScore: 5,
    TickDuration: TimeSpan.FromMilliseconds(500));

var game = new SnakeGame(
    board,
    settings,
    new ConsoleInputHandler(),
    new ConsoleRenderer(),
    new Random());

game.Run();
