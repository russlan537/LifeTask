using System;
using Avalonia.Controls;
using Avalonia.Media;

namespace LifeTaskAvalonia;

public class FavoritesWindow : Window
{
    private readonly PatternCanvas _canvas = new();

    public FavoritesWindow()
    {
        Width = 500;
        Height = 500;
        Background = Brushes.Black;
        Content = _canvas;
        Title = "Patterns";
    }

    public void OnPatternDetected(object? sender, PatternDetectedEventArgs e)
    {
        _canvas.SetPatterns(e.PatternMatrix);

        var (w, h) = _canvas.GetMatrixSize();

        Width = w * PatternCanvas.CellSize + 16;
        Height = h * PatternCanvas.CellSize + 39;
        Title = $"Patterns ({_canvas.FilledCount})";
        Console.WriteLine($"Pattern detected: {_canvas.FilledCount} cells highlighted.");

        Show();
        Activate();
    }
}
