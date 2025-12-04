using System;

namespace GameApp
{
    public class Player
    {
        private int _x;
        private int _y;
        private char _symbol;

        public Player(int x, int y, char symbol)
        {
            _x = x;
            _y = y;
            _symbol = symbol;
        }

        public int X
        {
            get { return _x; }
            set { _x = value; }
        }

        public int Y
        {
            get { return _y; }
            set { _y = value; }
        }

        public char Symbol
        {
            get { return _symbol; }
            set { _symbol = value; }
        }
    }

    public class Renderer
    {
        private const int FieldWidth = 20;
        private const int FieldHeight = 10;
        private char[,] _field;
        private static int s_instanceCount = 0;

        public Renderer()
        {
            _field = new char[FieldHeight, FieldWidth];
            s_instanceCount++;
        }

        public void Render(Player player)
        {
            ClearField();

            if (IsPositionValid(player.X, player.Y))
            {
                _field[player.Y, player.X] = player.Symbol;
            }

            DrawField();
            Console.WriteLine($"Визуализация: {s_instanceCount}");
        }

        private bool IsPositionValid(int x, int y)
        {
            return x >= 0 && x < FieldWidth && y >= 0 && y < FieldHeight;
        }

        private void ClearField()
        {
            for (int i = 0; i < FieldHeight; i++)
            {
                for (int j = 0; j < FieldWidth; j++)
                {
                    _field[i, j] = '.';
                }
            }
        }

        private void DrawField()
        {
            for (int i = 0; i < FieldHeight; i++)
            {
                for (int j = 0; j < FieldWidth; j++)
                {
                    Console.Write(_field[i, j]);
                }
                Console.WriteLine();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player(5, 5, '@');
            Renderer renderer = new Renderer();

            Console.WriteLine("Начальный рендеринг:");
            renderer.Render(player);

            Console.WriteLine("\nПосле перемещения игрока:");
            player.X = 8;
            player.Y = 3;
            renderer.Render(player);
        }
    }
}