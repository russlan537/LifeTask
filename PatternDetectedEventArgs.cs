using System;

namespace LifeTaskAvalonia;

public class PatternDetectedEventArgs : EventArgs
{
    public bool[,] PatternMatrix {get; }

    public PatternDetectedEventArgs(bool[,] patternMatrix)
    {
        PatternMatrix = patternMatrix;
    }
}