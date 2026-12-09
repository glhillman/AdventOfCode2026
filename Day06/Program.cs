// See https://aka.ms/new-console-template for more information
using System.Data;
using System.Security.Cryptography;

DayClass day = new DayClass();

var watch = new System.Diagnostics.Stopwatch();
watch.Start();

day.Part1();
day.Part2();

watch.Stop();
Console.WriteLine("Execution Time: {0} ms", watch.ElapsedMilliseconds);

Console.Write("Press Enter to continue...");
Console.ReadLine();

public class Light
{
    public Light(int id)
    {
        ID = id;
    }
    public int ID { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public (int x, int y) Pos(int x, int y)
    {
        X = x;
        Y = y;
        return (X, Y);
    }       
    public HashSet<int> Connections = new();
    public override string ToString()
    {
        return string.Format("ID: {0}, Pos: {1},{2}, Connections: ({3}) {4}", ID, X, Y, Connections.Count, string.Join(",", Connections));
    }
}

class Point
{
    public Point(int id,int x, int y)
    {
        ID = id;
        X = x;
        Y = y;
    }
    public int ID { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public (int x, int y) Pos(int x, int y)
    {
        X = x;
        Y = y;
        return (X, Y);
    }
    public override string ToString()
    {
        return string.Format($"ID: {ID}, Pos: {X},{Y}");
    }
}
internal class DayClass
{
    Dictionary<string, Light> _lights = new();
    public DayClass()
    {
        LoadData();
        var corners = _lights.Values.Where(l => l.Connections.Count == 2);
    }

    public void Part1()
    {
        AssembleGrid();
        int nRows = (int)Math.Sqrt(_lights.Count);
        Light center = _lights.Where(l => l.Value.X == nRows / 2 && l.Value.Y == nRows / 2).FirstOrDefault().Value;

        Console.WriteLine("Part1: {0}", center.ID);
    }

    public void Part2()
    {
        int targetX1 = 47;
        int targetY1 = 30;
        int targetX2 = 29;
        int targetY2 = 59;
        int targetX3 = 56;
        int targetY3 = 35;

        List<Light> list = _lights.Values.Where(l => l.ID == 1 || l.ID == 2 || l.ID == 3 || l.ID == 2026).ToList();
        
        List<Point> points = new();
        foreach (Light light in list)
        {
            points.Add(new Point(light.ID, light.X, light.Y));
        }
        int indexOf1 = points.FindIndex(p => p.ID == 1);
        int nRows = (int)Math.Sqrt(_lights.Count);
        bool found = false;
        int xDelta = 0;
        int yDelta = 0;

        while (!found)
        {
            for (int i = 0; !found && i < 4; i++)
            {
                // try all 4 rotations
                xDelta = targetX1 - points[indexOf1].X;
                yDelta = targetY1 - points[indexOf1].Y;

                int foundCount = 0;
                for (int j = 0; j < 3; j++)
                {
                    switch (points[j].ID)
                    {
                        case 2:
                            foundCount += (points[j].X + xDelta == targetX2 &&
                                           points[j].Y + yDelta == targetY2) ? 1 : 0;
                            break;
                        case 3:
                            foundCount += (points[j].X + xDelta == targetX3 &&
                                           points[j].Y + yDelta == targetY3) ? 1 : 0;
                            break;
                        default:
                            break;
                    }
                }
                if (foundCount == 2)
                {
                    found = true;
                }
                else
                {
                    Rotate(points, nRows);
                }
            }
            if (!found)
            {
                Rotate(points, nRows);
                Flip(points, nRows);
            }
        }

        int targetIndex = points.FindIndex(p => p.ID == 2026);
        int x2026 = points[targetIndex].X + xDelta;
        int y2026 = points[targetIndex].Y + yDelta;

        Console.WriteLine("Part2: {0},{1}", x2026,y2026);
    }

    public void Rotate(List<Point> points, int nRows)
    {
        foreach (Point p in points)
        {
            int x = p.X;
            int y = p.Y;
            p.Pos(nRows - 1 - y, x);
        }
    }

    public void Flip(List<Point> points, int nRows)
    {
        foreach (Point p in points)
        {
            int x = p.X;
            int y = p.Y;
            p.Pos(nRows - 1 - x, y);
        }
    }

    public void AssembleGrid()
    {
        List<Light> corners = _lights.Values.Where(l => l.Connections.Count == 2).ToList();
        List<Light> sides = _lights.Values.Where(l => l.Connections.Count == 3).ToList();
        // start with a corner
        Light corner = corners.First();
        corner.Pos(-1, -1); // this x/y will never be referenced. Added complexity if set to 0,0
        int cornerID = corner.ID;
        Light? cornerRight = sides.Where(s => s.Connections.Contains(cornerID)).FirstOrDefault();
        Light? cornerDown = sides.Where(s => s.Connections.Contains(cornerID)).LastOrDefault();
        cornerRight.Pos(1, 0);
        cornerDown.Pos(0, 1);
        
        // build the top row
        Light? currLight = sides.Where(s => s.Connections.Contains(cornerRight.ID)).FirstOrDefault();
        Light? prevLight = cornerRight;
        while (currLight is not null)
        {
            currLight.Pos(prevLight.X + 1, currLight.Y);
            prevLight = currLight;
            currLight = sides.Where(s => s.Connections.Contains(currLight.ID) && s.X == 0).FirstOrDefault();
        }
        // put in the top right corner
        currLight = corners.Where(s => s.Connections.Contains(prevLight.ID)).FirstOrDefault();
        currLight.Pos(prevLight.X + 1, prevLight.Y);
        
        // build the left column
        currLight = sides.Where(s => s.Connections.Contains(cornerDown.ID)).FirstOrDefault();
        prevLight = cornerDown;
        while (currLight is not null)
        {
            currLight.Pos(currLight.X, prevLight.Y+1);
            prevLight = currLight;
            currLight = sides.Where(s => s.Connections.Contains(currLight.ID) && s.Y == 0).FirstOrDefault();
        }
        // put in the bottom left corner
        currLight = corners.Where(s => s.Connections.Contains(prevLight.ID)).FirstOrDefault();
        currLight.Pos(prevLight.X, prevLight.Y+1);

        // spin through the rows (X) to build the grid
        int nRows = (int)Math.Sqrt(_lights.Count);
        for (int y = 1; y < nRows; y++)
        {
            Light? above = null;
            Light? left = null;
            for (int x = 1; x < nRows; x++)
            {
                above = _lights.Where(l => l.Value.X == x && l.Value.Y == y - 1).FirstOrDefault().Value;
                left = _lights.Where(l => l.Value.X == x - 1 && l.Value.Y == y).FirstOrDefault().Value;
                currLight = _lights.Where(l => l.Value.X == 0 && l.Value.Y == 0 &&
                                          l.Value.Connections.Contains(above.ID) && 
                                          l.Value.Connections.Contains(left.ID)).FirstOrDefault().Value;
                if (currLight is not null)
                {
                    currLight.Pos(x, y);
                }
            }
        }
    }

    private void LoadData()
    {
        string inputFile = AppDomain.CurrentDomain.BaseDirectory + @"..\..\..\input.txt";

        if (File.Exists(inputFile))
        {
            string? line;
            StreamReader file = new StreamReader(inputFile);
            while ((line = file.ReadLine()) != null)
            {
                string[] parts = line.Split("-");
                string[] connections = parts[1].Split(",");
                if (!_lights.ContainsKey(parts[0]))
                {
                    _lights[parts[0]] = new Light(int.Parse(parts[0]));
                }

                foreach (string conn in connections)
                {
                    if (!_lights.ContainsKey(conn))
                    {
                        _lights[conn] = new Light(int.Parse(conn));
                    }
                    _lights[parts[0]].Connections.Add(int.Parse(conn));
                    _lights[conn].Connections.Add(int.Parse(parts[0]));
                }
            }

            file.Close();
        }
    }

}
