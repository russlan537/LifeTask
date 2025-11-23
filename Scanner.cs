using System;
using Avalonia.Markup.Xaml.MarkupExtensions;

namespace LifeTaskAvalonia;

public class Scanner
{
    private readonly Terrain _terrain;

    public event EventHandler<PatternDetectedEventArgs>? PatternDetected;

    public Scanner(Terrain terrain)
    {
        _terrain = terrain;

        _terrain.TurnFinished += OnTurnFinished;
    }

    private void OnTurnFinished(object? sender, EventArgs e)
    {
        bool[,] patterns = FindPatterns();

        if (HasAnyTrue(patterns))
        {
            PatternDetected?.Invoke(this, new PatternDetectedEventArgs(patterns));
        }
    }

    private bool HasAnyTrue(bool[,] matrix)
    {
        int h = matrix.GetLength(0);
        int w = matrix.GetLength(1);

        for (int i = 0; i < h; i++)
        {
            for (int j = 0; j < w; j++)
            {
                if (matrix[i, j])
                {
                    return true;
                }
            }
        }
        return false;
    }

    private bool[,] FindPatterns()
    {
        int height = _terrain.Height;
        int width = _terrain.Width;

        bool[,] result = new bool[height, width];

        //Паттерн квадрат
        for (int y = 0; y < height - 1; y++)
        {
            for (int x = 0; x < width - 1; x++)
            {
                bool a = _terrain.IsAlive(x, y);
                bool b = _terrain.IsAlive(x + 1, y);
                bool c = _terrain.IsAlive(x, y + 1);
                bool d = _terrain.IsAlive(x + 1, y + 1);

                if (a && b && c && d)
                {
                    result[y,x] = true;
                    result[y,x + 1] = true;
                    result[y + 1,x] = true;
                    result[y + 1,x + 1] = true;
                }
            }
        }
        //Паттерн линия горизонтальная
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width - 2; x++)
            {
                bool a = _terrain.IsAlive(x,     y);
                bool b = _terrain.IsAlive(x + 1, y);
                bool c = _terrain.IsAlive(x + 2, y);

                if (a && b && c)
                {
                    result[y, x]     = true;
                    result[y, x + 1] = true;
                    result[y, x + 2] = true;
                }
            }
        }
        //Паттерн линия вертикальная
        for (int y = 0; y < height - 2; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool a = _terrain.IsAlive(x, y);
                bool b = _terrain.IsAlive(x, y + 1);
                bool c = _terrain.IsAlive(x, y + 2);

                if (a && b && c)
                {
                    result[y,     x] = true;
                    result[y + 1, x] = true;
                    result[y + 2, x] = true;
                }
            }
        }
        //Улей
        for (int y = 0; y < height - 2; y++)
        {
            for (int x = 0; x < width - 3; x++)
            {
                bool a = _terrain.IsAlive(x + 1, y);
                bool b = _terrain.IsAlive(x + 2, y);
                bool c = _terrain.IsAlive(x,     y + 1);
                bool d = _terrain.IsAlive(x + 3, y + 1);
                bool e = _terrain.IsAlive(x + 1, y + 2);
                bool f = _terrain.IsAlive(x + 2, y + 2);

                if (a && b && c && d && e && f)
                {
                    result[y,     x + 1] = true;
                    result[y,     x + 2] = true;
                    result[y + 1, x]     = true;
                    result[y + 1, x + 3] = true;
                    result[y + 2, x + 1] = true;
                    result[y + 2, x + 2] = true;
                }
            }
        }

        //Планер
        for (int y = 0; y < height - 2; y++)
        {
            for (int x = 0; x < width - 2; x++)
            {
                bool a = _terrain.IsAlive(x + 1, y);
                bool b = _terrain.IsAlive(x + 2, y + 1);
                bool c = _terrain.IsAlive(x,     y + 2);
                bool d = _terrain.IsAlive(x + 1, y + 2);
                bool e = _terrain.IsAlive(x + 2, y + 2);

                if (a && b && c && d && e)
                {
                    result[y,     x + 1] = true;
                    result[y + 1, x + 2] = true;
                    result[y + 2, x]     = true;
                    result[y + 2, x + 1] = true;
                    result[y + 2, x + 2] = true;
                }
            }
        }

        //Пентадекталон
        for (int y = 0; y < height - 2; y++)
        {
            for (int x = 0; x < width - 9; x++)
            {
                bool a = _terrain.IsAlive(x + 2, y);
                bool b = _terrain.IsAlive(x + 7, y);

                bool c = _terrain.IsAlive(x,     y + 1);
                bool d = _terrain.IsAlive(x + 1, y + 1);
                bool e = _terrain.IsAlive(x + 3, y + 1);
                bool f = _terrain.IsAlive(x + 4, y + 1);
                bool g = _terrain.IsAlive(x + 5, y + 1);
                bool h = _terrain.IsAlive(x + 6, y + 1);
                bool i = _terrain.IsAlive(x + 8, y + 1);
                bool j = _terrain.IsAlive(x + 9, y + 1);

                bool k = _terrain.IsAlive(x + 2, y + 2);
                bool l = _terrain.IsAlive(x + 7, y + 2);

                if (a && b && c && d && e && f && g && h && i && j && k && l)
                {
                    result[y,     x + 2] = true;
                    result[y,     x + 7] = true;

                    result[y + 1, x]     = true;
                    result[y + 1, x + 1] = true;
                    result[y + 1, x + 3] = true;
                    result[y + 1, x + 4] = true;
                    result[y + 1, x + 5] = true;
                    result[y + 1, x + 6] = true;
                    result[y + 1, x + 8] = true;
                    result[y + 1, x + 9] = true;

                    result[y + 2, x + 2] = true;
                    result[y + 2, x + 7] = true;
                }
            }
        }
        return result;
    }
}