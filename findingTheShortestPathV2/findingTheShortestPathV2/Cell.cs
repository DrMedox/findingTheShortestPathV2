using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace findingTheShortestPastV2;

public class Cell
{
    public int Row { get; }
    public int Column { get; }

    public TerrainType Terrain { get; set; } = TerrainType.Plain;

    public int GCost { get; set; } = int.MaxValue;
    public int HCost { get; set; }

    public int FCost
    {
        get
        {
            if (GCost == int.MaxValue)
                return int.MaxValue;

            return GCost + HCost;
        }
    }

    public Cell? Parent { get; set; }

    public Cell(int row, int column)
    {
        Row = row;
        Column = column;
    }

    public void ResetPathData()
    {
        GCost = int.MaxValue;
        HCost = 0;
        Parent = null;
    }
}
