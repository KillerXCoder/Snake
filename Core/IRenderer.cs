namespace Snake.Core;

public interface IRenderer
{
    void Prepare(Board board);

    void Clear();

    void DrawBoard(Board board);

    void DrawFood(Food food);

    void DrawSnakeBody(Snake snake);

    void DrawSnakeHead(Snake snake);

    void DrawGameOver(Board board, int score);
}
