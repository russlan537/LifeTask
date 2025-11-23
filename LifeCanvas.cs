using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;

namespace LifeTaskAvalonia;

public class LifeCanvas : Control
{
    private readonly Terrain _terrain;
    private readonly Scanner _scanner;
    private readonly FavoritesWindow _favorites;
    private readonly DispatcherTimer _timer;

    private const int CellSize = 10;

    public LifeCanvas()
    {
        _terrain = new Terrain(50, 50);
        _terrain.InitRandom(500);
        _favorites = new FavoritesWindow();
        _scanner = new Scanner(_terrain);
        _scanner.PatternDetected += _favorites.OnPatternDetected;
        _terrain.TurnFinished += (_, _) => InvalidateVisual();

        Width  = _terrain.Width  * CellSize;
        Height = _terrain.Height * CellSize;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(300)
        };

        _timer.Tick += (_, _) =>
        {
            _terrain.NextTurn();
        };

        _timer.Start();
    }

    private void OnPatternDetected(object? sender, PatternDetectedEventArgs e)
    {
        Console.WriteLine("Pattern detected!");


    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        context.FillRectangle(Brushes.Black, new Rect(Bounds.Size));

        for (int y = 0; y < _terrain.Height; y++)
        {
            for (int x = 0; x < _terrain.Width; x++)
            {
                if (_terrain.IsAlive(x, y))
                {
                    var rect = new Rect(
                        x * CellSize,
                        y * CellSize,
                        CellSize,
                        CellSize);

                    context.FillRectangle(Brushes.White, rect);
                }
            }
        }
    }
}
