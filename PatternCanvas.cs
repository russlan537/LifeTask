using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace LifeTaskAvalonia;

public class PatternCanvas : Control
{
    public const int CellSize = 10;
    private bool[,]? _patterns;

    public int FilledCount
    {
        get
        {
            if (_patterns == null) return 0;

            int count = 0;
            int h = _patterns.GetLength(0);
            int w = _patterns.GetLength(1);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (_patterns[y, x]) count++;
                }
            }

            return count;
        }
    }

    public (int Width, int Height) GetMatrixSize()
    {
        if (_patterns == null) return (0, 0);

        return (_patterns.GetLength(1), _patterns.GetLength(0));
    }

    public void SetPatterns(bool[,] matrix)
    {
        _patterns = (bool[,])matrix.Clone();
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        context.FillRectangle(Brushes.Black, new Rect(Bounds.Size));

        if (_patterns == null) return;

        int height = _patterns.GetLength(0);
        int width = _patterns.GetLength(1);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (_patterns[y, x])
                {
                    context.FillRectangle(Brushes.White, new Rect(x * CellSize, y * CellSize, CellSize, CellSize));
                }
            }
        }
    }
}
