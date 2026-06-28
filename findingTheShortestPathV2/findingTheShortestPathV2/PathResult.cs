using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace findingTheShortestPastV2;

public class PathResult
{
    public List<Cell> Cells { get; }

    public int TotalTime { get; }

    public bool IsFound
    {
        get
        {
            return Cells.Count > 0;
        }
    }

    public int Steps
    {
        get
        {
            if (!IsFound)
                return 0;

            return Cells.Count - 1;
        }
    }

    public double ConditionalTime
    {
        get
        {
            return TotalTime / 10.0;
        }
    }

    public PathResult(List<Cell> cells, int totalTime)
    {
        Cells = cells;
        TotalTime = totalTime;
    }

    public static PathResult Empty()
    {
        return new PathResult(new List<Cell>(), 0);
    }
}
