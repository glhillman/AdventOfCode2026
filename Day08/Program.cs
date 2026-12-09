// See https://aka.ms/new-console-template for more information
using System.ComponentModel;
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
    string pwSeed;
    int pwStart;
    int pwLength;

    public DayClass()
    {
        LoadData();
    }

    public void Part1()
    {
        StringBuilder sb = new(pwSeed);

        int offset = 0;

        while (sb.Length < pwStart + pwLength)
        {
            string sub = sb.ToString().Substring(offset, offset + 1);
            for (int i = sub.Length - 1; i >= 0; i--)
            {
                sb.Append(sub[i]);
            }
            offset++;
        }

        string pwd = sb.ToString().Substring(pwStart - 1, pwLength);

        Console.WriteLine("Part1: {0}", pwd);
    }

    public void Part2()
    {
        // shamelessly copied from internet
        string pwd = GetPassword(pwSeed, pwStart + 100_000_000_000_000L - 1, pwLength);

        Console.WriteLine("Part2: {0}", pwd);
    }

    public string GetPassword(string seed, long start, int length)
    {
        // Note: Verify whether your puzzle input uses 0-based or 1-based indexing for 'start'
        char[] result = new char[length];
        for (int offset = 0; offset < length; offset++)
        {
            result[offset] = GetCharAt(seed, start + offset);
        }
        return new string(result);
    }

    public char GetCharAt(string seed, long index)
    {
        long seedLen = seed.Length;

        while (index >= seedLen)
        {
            long d = index - seedLen;
            // Solve k*(k+1)/2 <= d for 0-based step index k0
            long k0 = (long)((Math.Sqrt(8.0 * d + 1.0) - 1.0) / 2.0);

            // Guard against floating-point precision drift near 10^14
            while ((k0 + 1) * (k0 + 2) / 2 <= d) k0++;
            while (k0 * (k0 + 1) / 2 > d) k0--;

            long k = k0 + 1; // 1-based step number
            long stepStart = seedLen + (k0 * (k0 + 1)) / 2;
            long posInStep = index - stepStart;

            // Step k reverses k characters taken from [k - 1 .. 2k - 2]
            index = (k - 1) + (k - 1 - posInStep);
        }

        return seed[(int)index];
    }

    private void LoadData()
    {
        string inputFile = AppDomain.CurrentDomain.BaseDirectory + @"..\..\..\input.txt";

        if (File.Exists(inputFile))
        {
            string? line;
            StreamReader file = new StreamReader(inputFile);
            string[] parts = file.ReadLine().Split(' ');
            pwSeed = parts[1];
            parts = file.ReadLine().Split(' ');
            pwStart = int.Parse(parts[2]);
            parts = file.ReadLine().Split(' ');
            pwLength = int.Parse(parts[2]);

            file.Close();
        }
    }

}
