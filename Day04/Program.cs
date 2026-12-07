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

internal class DayClass
{
    List<string> _rawCodes = new();
    public DayClass()
    {
        LoadData();
    }

    public void Part1()
    {
        int fullCount = 0;
        int count = 0;
        bool found;
        foreach (string raw in _rawCodes)
        {
            found = false;
            for (int i = 1; !found && i <= raw.Length; i++)
            {
                count = 0;
                if (TestSubLen(raw, i))
                {
                    count = i;
                    found = true;
                }
            }
            fullCount += count;
        }

        Console.WriteLine("Part1: {0}", fullCount);
    }

    public void Part2()
    {
        StringBuilder sb = new StringBuilder();
        foreach (string raw in _rawCodes)
        {
            sb.Append(raw);
        };
        int count = 0;
        bool found = false;
        string bigString = sb.ToString();
        for (int i = 1; !found && i <= bigString.Length; i++)
        {
            count = 0;
            if (TestSubLen(bigString, i))
            {
                count = i;
                found = true;
            }
        }

        Console.WriteLine("Part2: {0}", count);
    }

    public bool TestSubLen(string raw, int subLen)
    {
        for (int i = 0; i < subLen; i++)
        {
            int pos = i;
            char baseChar = raw[pos];
            while (pos < raw.Length)
            {
                char testChar = raw[pos];
                if (baseChar == '?')
                {
                    baseChar = testChar;
                }
                else if (testChar != '?' && testChar != baseChar)
                {
                    return false;
                }
                pos += subLen;
            }
        }
        return true;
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
                _rawCodes.Add(line);
            }

            file.Close();
        }
    }

}
