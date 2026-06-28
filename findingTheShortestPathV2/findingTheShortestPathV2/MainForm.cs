using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing.Drawing2D;

namespace findingTheShortestPastV2;

public class MainForm : Form
{
    private const int Rows = 18;
    private const int Columns = 28;
    private const int CellSize = 32;

    private const int GridLeft = 10;
    private const int GridTop = 150;

    private readonly Cell[,] _grid = new Cell[Rows, Columns];

    private readonly Dictionary<TerrainType, Bitmap> _terrainImages = new();
    private readonly List<PaletteItem> _paletteItems = new();

    private Bitmap _startImage = null!;
    private Bitmap _finishImage = null!;

    private Cell? _startCell;
    private Cell? _finishCell;

    private PaletteItem? _selectedItem;

    private Point _mousePosition;

    private PathResult? _shortestPathResult;
    private PathResult? _fastestPathResult;

    private Button _standardMapButton = null!;
    private Button _customMapButton = null!;
    private Button _shortestPathButton = null!;
    private Button _fastestPathButton = null!;
    private Button _comparePathsButton = null!;
    private Button _clearPathButton = null!;
    private Button _helpButton = null!;

    private Label _infoLabel = null!;

    public MainForm()
    {
        Text = "Визуализация алгоритма поиска кратчайшего и быстрейшего пути";

        ClientSize = new Size(
            1080,
            GridTop + Rows * CellSize + 20
        );

        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        DoubleBuffered = true;
        KeyPreview = true;

        CreateGrid();
        CreateImages();
        CreateControls();
        CreatePalette();

        LoadStandardMap();

        MouseMove += MainForm_MouseMove;
        KeyDown += MainForm_KeyDown;
    }

    private void CreateGrid()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                _grid[row, column] = new Cell(row, column);
            }
        }
    }

    private void CreateControls()
    {
        _standardMapButton = new Button
        {
            Text = "Стандартное поле",
            Left = 10,
            Top = 10,
            Width = 140,
            Height = 32
        };
        _standardMapButton.Click += (_, _) => LoadStandardMap();

        _customMapButton = new Button
        {
            Text = "Кастомное поле",
            Left = 160,
            Top = 10,
            Width = 130,
            Height = 32
        };
        _customMapButton.Click += (_, _) => LoadCustomMap();

        _shortestPathButton = new Button
        {
            Text = "Кратчайший путь",
            Left = 300,
            Top = 10,
            Width = 130,
            Height = 32
        };
        _shortestPathButton.Click += (_, _) => FindShortestPath();

        _fastestPathButton = new Button
        {
            Text = "Быстрый путь",
            Left = 440,
            Top = 10,
            Width = 120,
            Height = 32
        };
        _fastestPathButton.Click += (_, _) => FindFastestPath();

        _comparePathsButton = new Button
        {
            Text = "Сравнить",
            Left = 570,
            Top = 10,
            Width = 100,
            Height = 32
        };
        _comparePathsButton.Click += (_, _) => ComparePaths();

        _clearPathButton = new Button
        {
            Text = "Очистить путь",
            Left = 680,
            Top = 10,
            Width = 120,
            Height = 32
        };
        _clearPathButton.Click += (_, _) => ClearPath();

        _helpButton = new Button
        {
            Text = "Справка",
            Left = 810,
            Top = 10,
            Width = 90,
            Height = 32
        };
        _helpButton.Click += (_, _) => ShowHelp();

        _infoLabel = new Label
        {
            Text = "Выберите объект сверху и разместите его на поле.",
            Left = 10,
            Top = 50,
            Width = 1050,
            Height = 30,
            BorderStyle = BorderStyle.FixedSingle,
            TextAlign = ContentAlignment.MiddleLeft
        };

        Controls.Add(_standardMapButton);
        Controls.Add(_customMapButton);
        Controls.Add(_shortestPathButton);
        Controls.Add(_fastestPathButton);
        Controls.Add(_comparePathsButton);
        Controls.Add(_clearPathButton);
        Controls.Add(_helpButton);
        Controls.Add(_infoLabel);
    }

    private void ShowHelp()
    {
        string helpText =
            "Справка по работе программы\n\n" +

            "Программа демонстрирует работу алгоритма A* на карте с разными типами местности.\n\n" +

            "Режимы построения пути:\n\n" +

            "1. Кратчайший путь\n" +
            "Ищет маршрут с минимальным количеством клеток.\n" +
            "В этом режиме равнина, дорога, холмы, лес и болото считаются одинаково проходимыми.\n" +
            "Горы и озёра остаются непроходимыми.\n\n" +

            "2. Быстрый путь\n" +
            "Ищет маршрут с минимальным условным временем движения.\n" +
            "В этом режиме учитывается стоимость перемещения по разным типам местности.\n\n" +

            "Стоимость перемещения:\n" +
            $"- {TerrainInfo.GetName(TerrainType.Road)}: {TerrainInfo.GetMovementCost(TerrainType.Road)}\n" +
            $"- {TerrainInfo.GetName(TerrainType.Plain)}: {TerrainInfo.GetMovementCost(TerrainType.Plain)}\n" +
            $"- {TerrainInfo.GetName(TerrainType.Hill)}: {TerrainInfo.GetMovementCost(TerrainType.Hill)}\n" +
            $"- {TerrainInfo.GetName(TerrainType.Forest)}: {TerrainInfo.GetMovementCost(TerrainType.Forest)}\n" +
            $"- {TerrainInfo.GetName(TerrainType.Swamp)}: {TerrainInfo.GetMovementCost(TerrainType.Swamp)}\n" +
            "- Горы: непроходимо\n" +
            "- Озеро: непроходимо\n\n" +

            "Управление:\n\n" +
            "- Выберите объект на верхней панели.\n" +
            "- Кликните по клетке поля, чтобы разместить выбранный объект.\n" +
            "- Зажмите левую кнопку мыши, чтобы быстро рисовать местность.\n" +
            "- ПКМ или Esc отменяют выбранный объект.\n\n" +

            "Сравнение маршрутов:\n\n" +
            "Кнопка «Сравнить» строит сразу два маршрута:\n" +
            "- красный маршрут — кратчайший по количеству клеток;\n" +
            "- тёмно-красный маршрут — быстрый с учётом стоимости местности.\n\n" +

            "После сравнения программа показывает статистику: количество пройденных клеток и условное время движения.";

        MessageBox.Show(helpText, "Справка");
    }

    private void CreatePalette()
    {
        int x = 10;
        int y = 90;
        int size = 38;
        int gap = 14;

        AddTerrainPaletteItem(TerrainType.Plain, x, y, size);
        x += size + gap;

        AddTerrainPaletteItem(TerrainType.Road, x, y, size);
        x += size + gap;

        AddTerrainPaletteItem(TerrainType.Hill, x, y, size);
        x += size + gap;

        AddTerrainPaletteItem(TerrainType.Forest, x, y, size);
        x += size + gap;

        AddTerrainPaletteItem(TerrainType.Swamp, x, y, size);
        x += size + gap;

        AddTerrainPaletteItem(TerrainType.Mountain, x, y, size);
        x += size + gap;

        AddTerrainPaletteItem(TerrainType.Lake, x, y, size);
        x += size + gap + 20;

        _paletteItems.Add(new PaletteItem(
            "Старт",
            new Rectangle(x, y, size, size),
            PaletteItemKind.Start,
            TerrainType.Plain,
            _startImage
        ));

        x += size + gap;

        _paletteItems.Add(new PaletteItem(
            "Финиш",
            new Rectangle(x, y, size, size),
            PaletteItemKind.Finish,
            TerrainType.Plain,
            _finishImage
        ));
    }

    private void AddTerrainPaletteItem(TerrainType terrain, int x, int y, int size)
    {
        _paletteItems.Add(new PaletteItem(
            TerrainInfo.GetName(terrain),
            new Rectangle(x, y, size, size),
            PaletteItemKind.Terrain,
            terrain,
            _terrainImages[terrain]
        ));
    }

    private void LoadStandardMap()
    {
        ClearMap();

        SetStart(_grid[2, 2]);
        SetFinish(_grid[15, 25]);

        AddRectangle(TerrainType.Mountain, 4, 7, 10, 1);
        AddRectangle(TerrainType.Mountain, 4, 7, 1, 8);
        AddRectangle(TerrainType.Mountain, 12, 7, 6, 1);

        AddRectangle(TerrainType.Lake, 2, 16, 4, 5);
        AddRectangle(TerrainType.Lake, 3, 20, 2, 2);

        AddRectangle(TerrainType.Forest, 8, 13, 5, 5);
        AddRectangle(TerrainType.Swamp, 10, 20, 5, 4);
        AddRectangle(TerrainType.Hill, 1, 10, 3, 4);
        AddRectangle(TerrainType.Hill, 14, 4, 3, 6);

        AddRectangle(TerrainType.Road, 2, 3, 1, 10);
        AddRectangle(TerrainType.Road, 3, 12, 8, 1);
        AddRectangle(TerrainType.Road, 10, 12, 1, 10);
        AddRectangle(TerrainType.Road, 10, 21, 6, 1);
        AddRectangle(TerrainType.Road, 15, 21, 1, 5);

        _infoLabel.Text = "Загружено стандартное поле.";
        Invalidate();
    }

    private void LoadCustomMap()
    {
        ClearMap();

        SetStart(_grid[2, 2]);
        SetFinish(_grid[Rows - 3, Columns - 3]);

        _infoLabel.Text = "Кастомное поле: выберите объект сверху.";
        Invalidate();
    }

    private void ClearMap()
    {
        _startCell = null;
        _finishCell = null;
        _shortestPathResult = null;
        _fastestPathResult = null;

        foreach (Cell cell in _grid)
        {
            cell.Terrain = TerrainType.Plain;
            cell.ResetPathData();
        }
    }

    private void AddRectangle(
        TerrainType terrain,
        int startRow,
        int startColumn,
        int height,
        int width)
    {
        for (int row = startRow; row < startRow + height; row++)
        {
            for (int column = startColumn; column < startColumn + width; column++)
            {
                if (row < 0 || row >= Rows)
                    continue;

                if (column < 0 || column >= Columns)
                    continue;

                Cell cell = _grid[row, column];

                if (cell == _startCell || cell == _finishCell)
                    continue;

                cell.Terrain = terrain;
            }
        }
    }

    private void FindShortestPath()
    {
        if (!CanSearchPath())
            return;

        ClearPathDataOnly();

        AStarPathfinder pathfinder = new AStarPathfinder(_grid);

        _shortestPathResult = pathfinder.FindPath(
            _startCell!,
            _finishCell!,
            PathSearchMode.ShortestDistance
        );

        if (!_shortestPathResult.IsFound)
        {
            _infoLabel.Text = "Кратчайший путь не найден.";
            MessageBox.Show("Кратчайший путь не найден.");
        }
        else
        {
            _infoLabel.Text =
                $"Кратчайший путь: {_shortestPathResult.Steps} клеток, " +
                $"время: {_shortestPathResult.ConditionalTime:0.#}.";
        }

        Invalidate();
    }

    private void FindFastestPath()
    {
        if (!CanSearchPath())
            return;

        ClearPathDataOnly();

        AStarPathfinder pathfinder = new AStarPathfinder(_grid);

        _fastestPathResult = pathfinder.FindPath(
            _startCell!,
            _finishCell!,
            PathSearchMode.FastestTime
        );

        if (!_fastestPathResult.IsFound)
        {
            _infoLabel.Text = "Быстрый путь не найден.";
            MessageBox.Show("Быстрый путь не найден.");
        }
        else
        {
            _infoLabel.Text =
                $"Быстрый путь: {_fastestPathResult.Steps} клеток, " +
                $"время: {_fastestPathResult.ConditionalTime:0.#}.";
        }

        Invalidate();
    }

    private void ComparePaths()
    {
        if (!CanSearchPath())
            return;

        ClearPathDataOnly();

        AStarPathfinder pathfinder = new AStarPathfinder(_grid);

        _shortestPathResult = pathfinder.FindPath(
            _startCell!,
            _finishCell!,
            PathSearchMode.ShortestDistance
        );

        _fastestPathResult = pathfinder.FindPath(
            _startCell!,
            _finishCell!,
            PathSearchMode.FastestTime
        );

        if (!_shortestPathResult.IsFound && !_fastestPathResult.IsFound)
        {
            _infoLabel.Text = "Пути не найдены.";
            MessageBox.Show("Пути не найдены.");
            Invalidate();
            return;
        }

        string comparisonText = BuildComparisonText(
            _shortestPathResult,
            _fastestPathResult
        );

        _infoLabel.Text = "Пути построены. Открыто сравнение.";
        MessageBox.Show(comparisonText, "Сравнение маршрутов");

        Invalidate();
    }

    private bool CanSearchPath()
    {
        if (_startCell == null || _finishCell == null)
        {
            MessageBox.Show("Нужно выбрать старт и финиш.");
            return false;
        }

        if (!TerrainInfo.IsWalkable(_startCell.Terrain))
            _startCell.Terrain = TerrainType.Plain;

        if (!TerrainInfo.IsWalkable(_finishCell.Terrain))
            _finishCell.Terrain = TerrainType.Plain;

        return true;
    }

    private string BuildComparisonText(PathResult shortest, PathResult fastest)
    {
        if (!shortest.IsFound && !fastest.IsFound)
            return "Оба маршрута не найдены.";

        if (!shortest.IsFound)
            return "Кратчайший путь не найден.\nБыстрый путь найден.";

        if (!fastest.IsFound)
            return "Быстрый путь не найден.\nКратчайший путь найден.";

        int stepDifference = fastest.Steps - shortest.Steps;
        double timeDifference = shortest.ConditionalTime - fastest.ConditionalTime;

        string text =
            "Кратчайший путь по расстоянию:\n" +
            $"Клеток пройдено: {shortest.Steps}\n" +
            $"Условное время движения: {shortest.ConditionalTime:0.#}\n\n" +

            "Быстрый путь с учётом местности:\n" +
            $"Клеток пройдено: {fastest.Steps}\n" +
            $"Условное время движения: {fastest.ConditionalTime:0.#}\n\n";

        if (stepDifference > 0)
        {
            text += $"Быстрый путь длиннее на {stepDifference} клеток.\n";
        }
        else if (stepDifference < 0)
        {
            text += $"Быстрый путь короче на {Math.Abs(stepDifference)} клеток.\n";
        }
        else
        {
            text += "Оба пути имеют одинаковую длину в клетках.\n";
        }

        if (timeDifference > 0)
        {
            text += $"Быстрый путь экономит {timeDifference:0.#} условного времени.";
        }
        else if (timeDifference < 0)
        {
            text += $"Кратчайший путь быстрее на {Math.Abs(timeDifference):0.#} условного времени.";
        }
        else
        {
            text += "Оба пути занимают одинаковое условное время.";
        }

        return text;
    }

    private void ClearPath()
    {
        ClearPathDataOnly();

        _infoLabel.Text = "Пути очищены.";
        Invalidate();
    }

    private void ClearPathDataOnly()
    {
        _shortestPathResult = null;
        _fastestPathResult = null;

        foreach (Cell cell in _grid)
        {
            cell.ResetPathData();
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);

        _mousePosition = e.Location;

        if (e.Button == MouseButtons.Right)
        {
            CancelSelectedItem();
            return;
        }

        PaletteItem? clickedPaletteItem = GetPaletteItemAt(e.Location);

        if (clickedPaletteItem != null)
        {
            _selectedItem = clickedPaletteItem;
            _infoLabel.Text = $"Выбрано: {clickedPaletteItem.Name}. ПКМ или Esc — отмена.";
            Invalidate();
            return;
        }

        Cell? clickedCell = GetCellAt(e.Location);

        if (clickedCell == null || _selectedItem == null)
            return;

        PlaceSelectedItem(clickedCell);
        Invalidate();
    }

    private void MainForm_MouseMove(object? sender, MouseEventArgs e)
    {
        _mousePosition = e.Location;

        if (e.Button == MouseButtons.Left && _selectedItem != null)
        {
            Cell? cell = GetCellAt(e.Location);

            if (cell != null && _selectedItem.Kind == PaletteItemKind.Terrain)
            {
                PlaceSelectedItem(cell);
            }
        }

        if (_selectedItem != null)
            Invalidate();
    }

    private void PlaceSelectedItem(Cell cell)
    {
        ClearPathDataOnly();

        if (_selectedItem == null)
            return;

        if (_selectedItem.Kind == PaletteItemKind.Terrain)
        {
            PlaceTerrain(cell, _selectedItem.Terrain);
        }
        else if (_selectedItem.Kind == PaletteItemKind.Start)
        {
            SetStart(cell);
        }
        else if (_selectedItem.Kind == PaletteItemKind.Finish)
        {
            SetFinish(cell);
        }
    }

    private void PlaceTerrain(Cell cell, TerrainType terrain)
    {
        if (cell == _startCell || cell == _finishCell)
            return;

        cell.Terrain = terrain;
    }

    private void SetStart(Cell cell)
    {
        if (cell == _finishCell)
            return;

        if (!TerrainInfo.IsWalkable(cell.Terrain))
            cell.Terrain = TerrainType.Plain;

        _startCell = cell;
    }

    private void SetFinish(Cell cell)
    {
        if (cell == _startCell)
            return;

        if (!TerrainInfo.IsWalkable(cell.Terrain))
            cell.Terrain = TerrainType.Plain;

        _finishCell = cell;
    }

    private PaletteItem? GetPaletteItemAt(Point point)
    {
        foreach (PaletteItem item in _paletteItems)
        {
            if (item.Rectangle.Contains(point))
                return item;
        }

        return null;
    }

    private Cell? GetCellAt(Point point)
    {
        int gridWidth = Columns * CellSize;
        int gridHeight = Rows * CellSize;

        if (point.X < GridLeft || point.X >= GridLeft + gridWidth)
            return null;

        if (point.Y < GridTop || point.Y >= GridTop + gridHeight)
            return null;

        int column = (point.X - GridLeft) / CellSize;
        int row = (point.Y - GridTop) / CellSize;

        if (row < 0 || row >= Rows)
            return null;

        if (column < 0 || column >= Columns)
            return null;

        return _grid[row, column];
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
            CancelSelectedItem();
    }

    private void CancelSelectedItem()
    {
        _selectedItem = null;
        _infoLabel.Text = "Выбор отменён.";
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        DrawPalette(e.Graphics);
        DrawGrid(e.Graphics);
        DrawAllPathArrows(e.Graphics);
        DrawSelectedPreview(e.Graphics);
    }

    private void DrawPalette(Graphics graphics)
    {
        using Font font = new Font("Arial", 8);

        foreach (PaletteItem item in _paletteItems)
        {
            graphics.FillRectangle(Brushes.White, item.Rectangle);
            graphics.DrawRectangle(Pens.Gray, item.Rectangle);

            if (_selectedItem == item)
            {
                using Pen selectedPen = new Pen(Color.Red, 3);
                graphics.DrawRectangle(selectedPen, item.Rectangle);
            }

            graphics.DrawImage(item.Image, item.Rectangle);

            Rectangle textRect = new Rectangle(
                item.Rectangle.Left - 10,
                item.Rectangle.Bottom + 1,
                item.Rectangle.Width + 20,
                16
            );

            using StringFormat format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            graphics.DrawString(item.Name, font, Brushes.Black, textRect, format);
        }
    }

    private void DrawGrid(Graphics graphics)
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                Cell cell = _grid[row, column];

                Rectangle rect = new Rectangle(
                    GridLeft + column * CellSize,
                    GridTop + row * CellSize,
                    CellSize,
                    CellSize
                );

                using Brush background = new SolidBrush(GetTerrainBackground(cell.Terrain));
                graphics.FillRectangle(background, rect);

                graphics.DrawImage(_terrainImages[cell.Terrain], rect);

                if (IsCellInPath(_shortestPathResult, cell))
                {
                    using Brush shortestBrush = new SolidBrush(Color.FromArgb(45, Color.Red));
                    graphics.FillRectangle(shortestBrush, rect);
                }

                if (IsCellInPath(_fastestPathResult, cell))
                {
                    using Brush fastestBrush = new SolidBrush(Color.FromArgb(55, Color.DarkRed));
                    graphics.FillRectangle(fastestBrush, rect);
                }

                if (cell == _startCell)
                    graphics.DrawImage(_startImage, rect);

                if (cell == _finishCell)
                    graphics.DrawImage(_finishImage, rect);

                graphics.DrawRectangle(Pens.DarkGray, rect);
            }
        }
    }

    private bool IsCellInPath(PathResult? result, Cell cell)
    {
        if (result == null || !result.IsFound)
            return false;

        return result.Cells.Contains(cell);
    }

    private Color GetTerrainBackground(TerrainType terrain)
    {
        return terrain switch
        {
            TerrainType.Plain => Color.FromArgb(225, 245, 210),
            TerrainType.Road => Color.FromArgb(190, 190, 190),
            TerrainType.Hill => Color.FromArgb(205, 185, 130),
            TerrainType.Forest => Color.FromArgb(165, 215, 150),
            TerrainType.Swamp => Color.FromArgb(150, 180, 140),
            TerrainType.Mountain => Color.FromArgb(190, 190, 190),
            TerrainType.Lake => Color.FromArgb(150, 200, 240),
            _ => Color.White
        };
    }

    private void DrawAllPathArrows(Graphics graphics)
    {
        if (_shortestPathResult != null && _shortestPathResult.IsFound)
        {
            DrawPathArrows(
                graphics,
                _shortestPathResult.Cells,
                Color.Red,
                -4
            );
        }

        if (_fastestPathResult != null && _fastestPathResult.IsFound)
        {
            DrawPathArrows(
                graphics,
                _fastestPathResult.Cells,
                Color.DarkRed,
                4
            );
        }
    }

    private void DrawPathArrows(
        Graphics graphics,
        List<Cell> path,
        Color color,
        int offset)
    {
        if (path.Count < 2)
            return;

        using Pen arrowPen = new Pen(color, 3);
        arrowPen.CustomEndCap = new AdjustableArrowCap(5, 5);

        for (int i = 1; i < path.Count; i++)
        {
            Point from = GetCellCenter(path[i - 1]);
            Point to = GetCellCenter(path[i]);

            Point offsetFrom = GetOffsetPoint(from, from, to, offset);
            Point offsetTo = GetOffsetPoint(to, from, to, offset);

            graphics.DrawLine(arrowPen, offsetFrom, offsetTo);
        }
    }

    private Point GetOffsetPoint(Point point, Point from, Point to, int offset)
    {
        int dx = to.X - from.X;
        int dy = to.Y - from.Y;

        double length = Math.Sqrt(dx * dx + dy * dy);

        if (length == 0)
            return point;

        double normalX = -dy / length;
        double normalY = dx / length;

        int x = point.X + (int)(normalX * offset);
        int y = point.Y + (int)(normalY * offset);

        return new Point(x, y);
    }

    private Point GetCellCenter(Cell cell)
    {
        int x = GridLeft + cell.Column * CellSize + CellSize / 2;
        int y = GridTop + cell.Row * CellSize + CellSize / 2;

        return new Point(x, y);
    }

    private void DrawSelectedPreview(Graphics graphics)
    {
        if (_selectedItem == null)
            return;

        Rectangle previewRect = new Rectangle(
            _mousePosition.X + 12,
            _mousePosition.Y + 12,
            34,
            34
        );

        graphics.DrawImage(_selectedItem.Image, previewRect);

        using Pen pen = new Pen(Color.Red, 2);
        graphics.DrawRectangle(pen, previewRect);
    }

    private void CreateImages()
    {
        _terrainImages[TerrainType.Plain] = CreatePlainImage();
        _terrainImages[TerrainType.Road] = CreateRoadImage();
        _terrainImages[TerrainType.Hill] = CreateHillImage();
        _terrainImages[TerrainType.Forest] = CreateForestImage();
        _terrainImages[TerrainType.Swamp] = CreateSwampImage();
        _terrainImages[TerrainType.Mountain] = CreateMountainImage();
        _terrainImages[TerrainType.Lake] = CreateLakeImage();


        _startImage = CreateStartImage();
        _finishImage = CreateFinishImage();
    }

    private Bitmap CreateRoadImage()
    {
        Bitmap bitmap = new Bitmap(CellSize, CellSize);

        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        using Brush roadBrush = new SolidBrush(Color.DimGray);
        using Pen borderPen = new Pen(Color.DarkSlateGray, 2);
        using Pen linePen = new Pen(Color.White, 2);

        Point[] road =
        {
        new Point(4, 32),
        new Point(12, 0),
        new Point(20, 0),
        new Point(28, 32)
    };

        g.FillPolygon(roadBrush, road);
        g.DrawPolygon(borderPen, road);

        g.DrawLine(linePen, 16, 4, 16, 12);
        g.DrawLine(linePen, 16, 18, 16, 26);

        return bitmap;
    }

    private Bitmap CreatePlainImage()
    {
        Bitmap bitmap = new Bitmap(CellSize, CellSize);

        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        using Pen pen = new Pen(Color.ForestGreen, 2);

        g.DrawLine(pen, 8, 24, 12, 16);
        g.DrawLine(pen, 14, 24, 18, 17);
        g.DrawLine(pen, 20, 24, 24, 15);

        return bitmap;
    }

    private Bitmap CreateHillImage()
    {
        Bitmap bitmap = new Bitmap(CellSize, CellSize);

        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        using Brush brush = new SolidBrush(Color.Peru);
        g.FillEllipse(brush, 3, 15, 26, 18);

        using Pen pen = new Pen(Color.SaddleBrown, 2);
        g.DrawArc(pen, 3, 15, 26, 18, 180, 180);

        return bitmap;
    }

    private Bitmap CreateForestImage()
    {
        Bitmap bitmap = new Bitmap(CellSize, CellSize);

        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        DrawTree(g, 8, 23);
        DrawTree(g, 16, 19);
        DrawTree(g, 24, 24);

        return bitmap;
    }

    private void DrawTree(Graphics g, int x, int y)
    {
        using Brush trunk = new SolidBrush(Color.SaddleBrown);
        using Brush crown = new SolidBrush(Color.DarkGreen);

        g.FillRectangle(trunk, x - 2, y - 7, 4, 7);

        Point[] triangle =
        {
            new Point(x, y - 22),
            new Point(x - 8, y - 7),
            new Point(x + 8, y - 7)
        };

        g.FillPolygon(crown, triangle);
    }

    private Bitmap CreateSwampImage()
    {
        Bitmap bitmap = new Bitmap(CellSize, CellSize);

        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        using Pen pen = new Pen(Color.DarkOliveGreen, 2);

        g.DrawArc(pen, 4, 10, 10, 8, 0, 180);
        g.DrawArc(pen, 12, 16, 10, 8, 0, 180);
        g.DrawArc(pen, 20, 10, 10, 8, 0, 180);

        using Brush brush = new SolidBrush(Color.OliveDrab);

        g.FillEllipse(brush, 9, 22, 5, 5);
        g.FillEllipse(brush, 20, 21, 5, 5);

        return bitmap;
    }

    private Bitmap CreateMountainImage()
    {
        Bitmap bitmap = new Bitmap(CellSize, CellSize);

        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        Point[] mountain1 =
        {
            new Point(3, 27),
            new Point(13, 6),
            new Point(23, 27)
        };

        Point[] mountain2 =
        {
            new Point(12, 27),
            new Point(22, 10),
            new Point(31, 27)
        };

        using Brush brush = new SolidBrush(Color.DimGray);

        g.FillPolygon(brush, mountain1);
        g.FillPolygon(brush, mountain2);

        using Brush snow = new SolidBrush(Color.White);

        Point[] snowTriangle =
        {
            new Point(13, 6),
            new Point(9, 15),
            new Point(17, 15)
        };

        g.FillPolygon(snow, snowTriangle);

        return bitmap;
    }

    private Bitmap CreateLakeImage()
    {
        Bitmap bitmap = new Bitmap(CellSize, CellSize);

        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        using Brush brush = new SolidBrush(Color.DeepSkyBlue);
        g.FillEllipse(brush, 4, 8, 24, 17);

        using Pen pen = new Pen(Color.White, 2);

        g.DrawArc(pen, 8, 14, 8, 5, 0, 180);
        g.DrawArc(pen, 17, 14, 8, 5, 0, 180);

        return bitmap;
    }

    private Bitmap CreateStartImage()
    {
        Bitmap bitmap = new Bitmap(CellSize, CellSize);

        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        using Pen pole = new Pen(Color.Black, 2);
        g.DrawLine(pole, 10, 26, 10, 5);

        using Brush flag = new SolidBrush(Color.LimeGreen);

        Point[] triangle =
        {
            new Point(11, 6),
            new Point(25, 11),
            new Point(11, 16)
        };

        g.FillPolygon(flag, triangle);

        return bitmap;
    }

    private Bitmap CreateFinishImage()
    {
        Bitmap bitmap = new Bitmap(CellSize, CellSize);

        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        using Pen pole = new Pen(Color.Black, 2);
        g.DrawLine(pole, 10, 26, 10, 5);

        using Brush blue = new SolidBrush(Color.DodgerBlue);
        using Brush white = new SolidBrush(Color.White);

        g.FillRectangle(blue, 11, 6, 14, 10);
        g.FillRectangle(white, 11, 6, 7, 5);
        g.FillRectangle(white, 18, 11, 7, 5);

        return bitmap;
    }

    private enum PaletteItemKind
    {
        Terrain,
        Start,
        Finish
    }

    private sealed class PaletteItem
    {
        public string Name { get; }
        public Rectangle Rectangle { get; }
        public PaletteItemKind Kind { get; }
        public TerrainType Terrain { get; }
        public Bitmap Image { get; }

        public PaletteItem(
            string name,
            Rectangle rectangle,
            PaletteItemKind kind,
            TerrainType terrain,
            Bitmap image)
        {
            Name = name;
            Rectangle = rectangle;
            Kind = kind;
            Terrain = terrain;
            Image = image;
        }
    }
}
