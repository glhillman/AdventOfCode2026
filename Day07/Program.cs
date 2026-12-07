// See https://aka.ms/new-console-template for more information
using System.Text;

DayClass day = new DayClass();

var watch = new System.Diagnostics.Stopwatch();
watch.Start();

day.Part1();
day.Part2();

watch.Stop();
Console.WriteLine("Execution Time: {0} ms", watch.ElapsedMilliseconds);

Console.Write("Press Enter to continue...");
Console.ReadLine();

public enum LocState
{
    Offset,
    Between,
    Resolved,
    Unknown
}

internal class Location
{
    public Location(string id,int x, int y)
    {
        ID = id;
        State = LocState.Resolved;
        X = x;
        Y = y;
    }
    public Location(string id, string betweenX, string betweenY)
    {
        ID = id;
        State = LocState.Between;
        BetweenX = betweenX;
        BetweenY = betweenY;
    }
    public Location(string id, int xOffset, int yOffset, string from)
    {
        ID = id;
        State = LocState.Offset; // will always be offset
        XOffset = xOffset;
        YOffset = yOffset;
        XYOffsetFrom = from;
    }
    public Location(string id)
    {
        ID = id;
        State = LocState.Unknown;
    }

    public string ID { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int XOffset { get; set; }
    public int YOffset { get; set; }
    public string XYOffsetFrom { get; set; } = string.Empty;
    public string BetweenX { get; set; } = string.Empty;
    public string BetweenY { get; set; } = string.Empty;
    public LocState State { get; set; }
    public override string ToString()
    {
        string str = $"{ID} {State}: ";
        switch (State)
        {
            case LocState.Offset:
                str = str + string.Format($"{XOffset},{YOffset} from {XYOffsetFrom}");
                break;
            case LocState.Between:
                str = str + string.Format($"({BetweenX},{BetweenY})");
                break;
            case LocState.Resolved:
                str = str + string.Format($"({X},{Y})");
                break;
            case LocState.Unknown:
                str = str + string.Format($"Unknown");
                break;
        }
        return str;
    }
}
internal class DayClass
{
    Dictionary<string, Location> _locations = new();

    public DayClass()
    {
        LoadData();
    }

    public void Part1()
    {
        while (_locations["SHOVEL"].State != LocState.Resolved)
        {
            foreach (Location loc in _locations.Values)
            {
                switch (loc.State)
                {
                    case LocState.Offset:
                        if (_locations[loc.XYOffsetFrom].State == LocState.Resolved)
                        {
                            loc.X = _locations[loc.XYOffsetFrom].X + loc.XOffset;
                            loc.Y = _locations[loc.XYOffsetFrom].Y + loc.YOffset;
                            loc.State = LocState.Resolved;
                        }
                        break;
                    case LocState.Between:
                        if (_locations[loc.BetweenX].State == LocState.Resolved && _locations[loc.BetweenY].State == LocState.Resolved)
                        {
                            loc.X = (_locations[loc.BetweenX].X + _locations[loc.BetweenY].X) / 2;
                            loc.Y = (_locations[loc.BetweenX].Y + _locations[loc.BetweenY].Y) / 2;
                            loc.State = LocState.Resolved;
                        }
                        break;
                }
            }
        }

        Console.WriteLine("Part1: {0},{1}", _locations["SHOVEL"].X, _locations["SHOVEL"].Y);
    }

    public void Part2()
    {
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
                string[] parts = line.Split(' ');
                string[] subParts;

                switch (parts[2])
                {
                    case "at":
                        subParts = parts[3].Split(',');
                        _locations[parts[0]] = new Location(parts[0], int.Parse(subParts[0]), int.Parse(subParts[1]));
                        break;
                    case "between":
                        _locations[parts[0]] = new Location(parts[0], parts[3], parts[5]);
                        if (_locations.ContainsKey(parts[3]) == false)
                        {
                            _locations[parts[3]] = new Location(parts[3]);
                        }
                        if (_locations.ContainsKey(parts[5]) == false)
                        {
                            _locations[parts[5]] = new Location(parts[5]);
                        }
                        break;
                    default: // offset
                        subParts = parts[2].Split(',');
                        _locations[parts[0]] = new Location(parts[0], int.Parse(subParts[0]), int.Parse(subParts[1]), parts[4]);
                        if (_locations.ContainsKey(parts[4]) == false)
                        {
                            _locations[parts[4]] = new Location(parts[4]);
                        }
                        break;
                }
            }

            file.Close();
        }
    }

}
