using snake0604.Models;
using System.Xml.Linq;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Start Game");
        bool start = true;
        Snake snake = new Snake();

        while (start)
        {
            Console.WriteLine($"\n{snake.Coordinate}");
            Console.WriteLine("w(вверх), s(вниз), a(лево), d(право), 1(выход)");

            char move = Console.ReadKey().KeyChar;

            switch (move)
            {
                case 'w':
                    {
                        try
                        {
                            snake.Vector.MoveUp(); 
                            snake.Move(); 
                            Console.WriteLine($"\n{snake.Coordinate.X}:{snake.Coordinate.Y}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\n{ex.Message}");
                        }
                        break;
                    }
                case 's':
                    {
                        try
                        {
                            snake.Vector.MoveDown();
                            snake.Move();
                            Console.WriteLine($"\n{snake.Coordinate.X}:{snake.Coordinate.Y}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\n{ex.Message}");
                        }
                        break;
                    }
                case 'a':
                    {
                        try
                        {
                            snake.Vector.MoveLeft();
                            snake.Move();
                            Console.WriteLine($"\n{snake.Coordinate.X}:{snake.Coordinate.Y}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\n{ex.Message}");
                        }
                        break;
                    }
                case 'd':
                    {
                        try
                        {
                            snake.Vector.MoveRight();
                            snake.Move();
                            Console.WriteLine($"\n{snake.Coordinate.X}:{snake.Coordinate.Y}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\n{ex.Message}");
                        }
                        break;
                    }
                case '1':
                    {
                        start = false;
                        break;
                    }
                default:
                    {
                        Console.WriteLine("\n");
                        break;
                    }
            }
        }
        Console.WriteLine("End Game");
    }
}
