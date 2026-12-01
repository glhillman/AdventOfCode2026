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
    Dictionary<int, int> _ids = new();

    public DayClass()
    {
        LoadData();
    }

    public void Part1()
    {
        long rslt = 1;
        var list = _ids.OrderByDescending(x => x.Value).ToList();
        for (int i = 0; i < 3; i++)
        {
            rslt *= list[i].Key;
        }
        Console.WriteLine("Part1: {0}", rslt);
    }

    public void Part2()
    {
        long rslt = 1;
        var list = _ids.OrderBy(x => x.Value).ToList();
        for (int i = 0; i < 3; i++)
        {
            rslt *= list[i].Key;
        }
        Console.WriteLine("Part2: {0}", rslt);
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
                int id = int.Parse(line);
                if (!_ids.ContainsKey(id))
                {
                    _ids.Add(id, 1);
                }
                else
                {
                    _ids[id]++;
                }
            }

            file.Close();
        }
    }

}
