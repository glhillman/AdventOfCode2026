// See https://aka.ms/new-console-template for more information
DayClass day = new DayClass();

var watch = new System.Diagnostics.Stopwatch();
watch.Start();

day.Part1();
day.Part2();

watch.Stop();
Console.WriteLine("Execution Time: {0} ms", watch.ElapsedMilliseconds);

Console.Write("Press Enter to continue...");
Console.ReadLine();

internal class DayClass
{
    HashSet<(int row, int col)> _map = new();
    int _maxRow = int.MinValue;
    int _maxCol = int.MinValue;
    int _minRow = int.MaxValue;
    int _minCol = int.MaxValue;
    public DayClass()
    {
        LoadData();
    }

    public void Part1()
    {

        int rslt = CountSquares();

        Console.WriteLine("Part1: {0}", rslt);
    }

    public void Part2()
    {

        int rslt = CountRotatedSquares();

        Console.WriteLine("Part2: {0}", rslt);
    }

    public int CountSquares()
    {
        int count = 0;
        for (int col = _minCol; col < _maxCol; col++)
        {
            for (int anchorRow = _minRow; anchorRow < _maxRow; anchorRow++)
            {
                if (_map.Contains((anchorRow, col)))
                {
                    int row = anchorRow;
                    int offset = 1;
                    while (row+offset <= _maxRow)
                    {
                        if (_map.Contains((row+offset, col)))
                        {
                            count += (_map.Contains((row, col + offset)) &&
                                      _map.Contains((row + offset, col + offset))) ? 1 : 0;
                        }
                        offset++;
                    }
                }
            }
        }
        return count;
    }

    public int CountRotatedSquares()
    {
        int count = 0;
        for (int row = _minRow; row < _maxRow; row++)
        {
            for (int col = _minCol; col < _maxCol; col++)
            {
                if (_map.Contains((row, col)))
                {
                    int col2 = col + 1;
                    // find second points and check if the other two points exist
                    for (int row2 = row; row2 < _maxRow; row2++, col2 = 0)
                    {
                        for (; col2 <= _maxCol; col2++)
                        { 
                            if (_map.Contains((row2, col2)))
                            {
                                int deltaRow = row2 - row;
                                int deltaCol = col2 - col;
                                int row3 = row2 + deltaCol;
                                int col3 = col2 - deltaRow;
                                if (_map.Contains((row3, col3)))
                                {
                                    int row4 = row3 - deltaRow;
                                    int col4 = col3 - deltaCol;
                                    if (row4 <= row && col3 < col)
                                    {
                                        continue;
                                    }
                                    if (_map.Contains((row4, col4)))
                                    {
                                        count++;
                                        //Console.WriteLine("Found square {0} at A: {1}:{2} B: {3}:{4} C: {5}:{6} D: {7}:{8}", count, row, col, row2, col2, row3, col3, row4, col4);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        return count;
    }

    private void LoadData()
    {
        string inputFile = AppDomain.CurrentDomain.BaseDirectory + @"..\..\..\input.txt";

        if (File.Exists(inputFile))
        {
            string? line;
            int row = -1;
            StreamReader file = new StreamReader(inputFile);
            while ((line = file.ReadLine()) != null)
            {
                row++;
                int col = 0;
                foreach (char c in line)
                {
                    if (c == '#')
                    {
                        _map.Add((row, col));
                        _maxCol = Math.Max(_maxCol, col);
                        _maxRow = Math.Max(_maxRow, row);
                        _minRow = Math.Min(_minRow, row);
                        _minCol = Math.Min(_minCol, col);
                    }
                    col++;
                }
            }

            file.Close();
        }
    }

}
