using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace findingTheShortestPastV2;

public static class TerrainInfo
{
    public static bool IsWalkable(TerrainType terrain)
    {
        return terrain != TerrainType.Mountain
            && terrain != TerrainType.Lake;
    }

    public static int GetMovementCost(TerrainType terrain)
    {
        return terrain switch
        {
            TerrainType.Road => 5,
            TerrainType.Plain => 10,
            TerrainType.Hill => 20,
            TerrainType.Forest => 30,
            TerrainType.Swamp => 45,
            TerrainType.Mountain => int.MaxValue / 4,
            TerrainType.Lake => int.MaxValue / 4,
            _ => 10
        };
    }

    public static string GetName(TerrainType terrain)
    {
        return terrain switch
        {
            TerrainType.Plain => "Равнина",
            TerrainType.Road => "Дорога",
            TerrainType.Hill => "Холмы",
            TerrainType.Forest => "Лес",
            TerrainType.Swamp => "Болото",
            TerrainType.Mountain => "Горы",
            TerrainType.Lake => "Озеро",
            _ => "Неизвестно"
        };
    }

    public static string GetDescription(TerrainType terrain)
    {
        return terrain switch
        {
            TerrainType.Road => "Дорога: самая быстрая проходимая клетка. Условная стоимость перемещения — 5.",
            TerrainType.Plain => "Равнина: обычная проходимая клетка. Условная стоимость перемещения — 10.",
            TerrainType.Hill => "Холмы: проходимая клетка, но движение замедлено. Условная стоимость — 20.",
            TerrainType.Forest => "Лес: проходимая клетка с заметным замедлением. Условная стоимость — 30.",
            TerrainType.Swamp => "Болото: самая медленная проходимая клетка. Условная стоимость — 45.",
            TerrainType.Mountain => "Горы: непроходимая клетка. Алгоритм не может строить путь через неё.",
            TerrainType.Lake => "Озеро: непроходимая клетка. Алгоритм не может строить путь через неё.",
            _ => "Описание отсутствует."
        };
    }
}