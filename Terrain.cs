using System;

namespace LifeTaskAvalonia;

public class Terrain
{
    public int Width  { get; }
    public int Height { get; }
    private bool[,] _cells;
    public event EventHandler? TurnFinished;

    public Terrain(int width, int height)
    {
        Width  = width;
        Height = height;
        _cells = new bool[height, width];
    }

    public void InitRandom(int aliveCount)
    {
        var rnd  = new Random();
        int max  = Width * Height;
        if (aliveCount < 0) aliveCount = 0;
        if (aliveCount > max) aliveCount = max;

        int placed = 0;
        while (placed < aliveCount)
        {
            int x = rnd.Next(0, Width);
            int y = rnd.Next(0, Height);

            if (!_cells[y, x])
            {
                _cells[y, x] = true;
                placed++;
            }
        }
    }


    public void NextTurn()
    {
        bool[,] next = new bool[Height, Width];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                int count = NeighborIsAlive(y, x);
                bool alive = _cells[y, x];

                if (alive)
                    next[y, x] = (count == 2 || count == 3);
                else if (count == 3)
                    next[y, x] = true;
            }
        }

        _cells = next;
        TurnFinished?.Invoke(this, EventArgs.Empty);
    }

    private int NeighborIsAlive(int y, int x)
    {
        int count = 0;

        for (int dx = -1; dx <= 1; dx++)
        for (int dy = -1; dy <= 1; dy++)
        {
            if (dx == 0 && dy == 0)
                continue;

            int nx = x + dx;
            int ny = y + dy;

            if (nx >= 0 && nx < Width &&
                ny >= 0 && ny < Height &&
                _cells[ny, nx])
            {
                count++;
            }
        }

        return count;
    }

    public bool IsAlive(int x, int y) => _cells[y, x];
}
