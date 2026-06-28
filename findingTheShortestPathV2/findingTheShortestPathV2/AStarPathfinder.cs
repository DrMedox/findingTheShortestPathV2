using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace findingTheShortestPastV2;

public class AStarPathfinder
{
    private const int DefaultStepCost = 10;

    private readonly Cell[,] _grid;
    private readonly int _rows;
    private readonly int _columns;

    public AStarPathfinder(Cell[,] grid)
    {
        _grid = grid;
        _rows = grid.GetLength(0);
        _columns = grid.GetLength(1);
    }

    public PathResult FindPath(Cell start, Cell finish, PathSearchMode mode)
    {
        ResetCells();

        List<Cell> openList = new();
        HashSet<Cell> closedList = new();

        start.GCost = 0;
        start.HCost = CalculateHeuristic(start, finish);

        openList.Add(start);

        while (openList.Count > 0)
        {
            Cell current = GetCellWithLowestCost(openList);

            if (current == finish)
            {
                List<Cell> path = BuildPath(finish);
                int totalTime = CalculateActualMovementTime(path);

                return new PathResult(path, totalTime);
            }

            openList.Remove(current);
            closedList.Add(current);

            foreach (Cell neighbor in GetNeighbors(current))
            {
                if (!TerrainInfo.IsWalkable(neighbor.Terrain))
                    continue;

                if (closedList.Contains(neighbor))
                    continue;

                int stepSearchCost = GetStepSearchCost(neighbor, mode);
                int newGCost = current.GCost + stepSearchCost;

                if (newGCost < neighbor.GCost)
                {
                    neighbor.Parent = current;
                    neighbor.GCost = newGCost;
                    neighbor.HCost = CalculateHeuristic(neighbor, finish);

                    if (!openList.Contains(neighbor))
                        openList.Add(neighbor);
                }
            }
        }

        return PathResult.Empty();
    }

    private int GetStepSearchCost(Cell neighbor, PathSearchMode mode)
    {
        if (mode == PathSearchMode.ShortestDistance)
            return DefaultStepCost;

        return TerrainInfo.GetMovementCost(neighbor.Terrain);
    }

    private int CalculateActualMovementTime(List<Cell> path)
    {
        if (path.Count == 0)
            return 0;

        int totalTime = 0;

        for (int i = 1; i < path.Count; i++)
        {
            totalTime += TerrainInfo.GetMovementCost(path[i].Terrain);
        }

        return totalTime;
    }

    private void ResetCells()
    {
        foreach (Cell cell in _grid)
        {
            cell.ResetPathData();
        }
    }

    private List<Cell> GetNeighbors(Cell cell)
    {
        List<Cell> neighbors = new();

        AddNeighbor(neighbors, cell.Row - 1, cell.Column);
        AddNeighbor(neighbors, cell.Row + 1, cell.Column);
        AddNeighbor(neighbors, cell.Row, cell.Column - 1);
        AddNeighbor(neighbors, cell.Row, cell.Column + 1);

        return neighbors;
    }

    private void AddNeighbor(List<Cell> neighbors, int row, int column)
    {
        if (row < 0 || row >= _rows)
            return;

        if (column < 0 || column >= _columns)
            return;

        neighbors.Add(_grid[row, column]);
    }

    private int CalculateHeuristic(Cell current, Cell finish)
    {
        int rowDistance = Math.Abs(current.Row - finish.Row);
        int columnDistance = Math.Abs(current.Column - finish.Column);

        return (rowDistance + columnDistance) * DefaultStepCost;
    }

    private Cell GetCellWithLowestCost(List<Cell> cells)
    {
        Cell bestCell = cells[0];

        foreach (Cell cell in cells)
        {
            bool hasLowerFCost = cell.FCost < bestCell.FCost;

            bool hasEqualFCostButLowerHCost =
                cell.FCost == bestCell.FCost && cell.HCost < bestCell.HCost;

            if (hasLowerFCost || hasEqualFCostButLowerHCost)
            {
                bestCell = cell;
            }
        }

        return bestCell;
    }

    private List<Cell> BuildPath(Cell finish)
    {
        List<Cell> path = new();

        Cell? current = finish;

        while (current != null)
        {
            path.Add(current);
            current = current.Parent;
        }

        path.Reverse();

        return path;
    }
}