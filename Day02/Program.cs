// See https://aka.ms/new-console-template for more information
using System.Numerics;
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

internal class DayClass
{
    Dictionary<char, Dictionary<char, int>> _skip = new();
    string _programInput = "";

    public DayClass()
    {
        string colors = "roygbv";

        foreach (char c in colors)
        {
            _skip[c] = new Dictionary<char, int>();
            int index = (colors.IndexOf(c) + 1) % colors.Length;
            for (int i = 1; i < colors.Length; i++)
            {
                _skip[c][colors[index]] = i;
                index = (index + 1) % colors.Length;
            }
            _skip[c][c] = 6;
        }
        LoadData();
    }

    public void Part1()
    {
        long rslt = Traverse(_programInput);
        Console.WriteLine("Part1: {0}", rslt);
    }

    public void Part2()
    {
        string maximized = Reorder(_programInput);
        long rslt = Traverse(maximized);

        Console.WriteLine("Part2: {0}", rslt);
    }

    public long Traverse(string input)
    {
        long rslt = 0;
        char anchor = 'r';
        for (int i = 0; i < input.Length; i++)
        {
            char skipTo = input[i];
            rslt += _skip[anchor][skipTo];
            anchor = skipTo;
        }
        return rslt;
    }

    public string Reorder(string input)
    {
        StringBuilder sb = new();
        List<char> vect = input.ToList();
        char anchor = 'r';
        while (vect.Count() > 0)
        {
            char next = vect[0];
            int minSkip = _skip[anchor][next];
            foreach (char c in vect)
            {
                if (_skip[anchor][c] > minSkip)
                {
                    next = c;
                    minSkip = _skip[anchor][c];
                }
            }
            sb.Append(next);
            anchor = next;
            vect.Remove(next);
        }
        return sb.ToString();
    }

    private void LoadData()
    {
        string inputFile = AppDomain.CurrentDomain.BaseDirectory + @"..\..\..\input.txt";

        if (File.Exists(inputFile))
        {
            StreamReader file = new StreamReader(inputFile);
            _programInput = file.ReadLine();
            file.Close();
        }
    }

}
