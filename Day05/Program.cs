// See https://aka.ms/new-console-template for more information
using System.Data;

DayClass day = new DayClass();

var watch = new System.Diagnostics.Stopwatch();
watch.Start();

day.Part1();
day.Part2();

watch.Stop();
Console.WriteLine("Execution Time: {0} ms", watch.ElapsedMilliseconds);

Console.Write("Press Enter to continue...");
Console.ReadLine();

internal enum OpType
{
    Digit,
    Multiply,
    Divide,
    Octal,
    Bksp,
    Replace
}

internal class Operator
{
    internal Operator (int digit)
    {
        Digit1 = digit;
        Op = OpType.Digit;
    }
    internal Operator(int fromDigit, int toDigit)
    {
        Digit1 = fromDigit;
        Digit2 = toDigit;
        Op = OpType.Replace;
    }
    internal Operator(int digit, OpType op)
    {
        Digit1 = digit;
        Op = op;
    }
    internal Operator(OpType op)
    {
        Op = op;
    }
    public int Digit1 { get; set; }
    public int Digit2 { get; set; }
    public OpType Op { get; set; }
    public override string ToString()
    {
        return $"Op: {Op}, Digit1: {Digit1}, Digit2: {Digit2}";
    }
}

internal class DayClass
{
    List<Operator> _operators = new();

    public DayClass()
    {
        LoadData();
    }

    public void Part1()
    {
        HashSet<int> uniqueResults = new();

        for (int i = 0; i < _operators.Count; i++)
        {
            int rslt;
            rslt = Evaluate(0, _operators[i]);
            uniqueResults.Add(rslt);
            for (int j = 0; j < _operators.Count; j++)
            {
                rslt = Evaluate(0, _operators[i]);
                rslt = Evaluate(rslt, _operators[j]);
                uniqueResults.Add(rslt);
                for (int k = 0; k < _operators.Count; k++)
                {
                    rslt = Evaluate(0, _operators[i]);
                    rslt = Evaluate(rslt, _operators[j]);
                    rslt = Evaluate(rslt, _operators[k]);
                    uniqueResults.Add(rslt);
                }
            }
        }

        long sum = uniqueResults.Sum();

        Console.WriteLine("Part1: {0}", sum);
    }


    public void Part2()
    {
        HashSet<int> all = new();
        HashSet<int> thisIteration = new();

        // seed the all set
        for (int i = 0; i < _operators.Count; i++)
        {
            all.Add(0);
        }
        int allCountBefore = all.Count;
        int allCountAfter = 0;
        bool finished = false;
        int trymore = 15;
        while (!finished)
        {
            for (int i = 0; i < _operators.Count; i++)
            {
                thisIteration.Clear();
                foreach (int display in all)
                {
                    int rslt = Evaluate(display, _operators[i]);
                    if (rslt > 9999)
                    {
                        rslt = display;
                    }
                    thisIteration.Add(rslt);
                }
                all.UnionWith(thisIteration);
                allCountAfter = all.Count;
                if (allCountAfter == allCountBefore)
                {
                    // a few more iterations are needed to get final answer
                    if (trymore-- == 0)
                    {
                        finished = true;
                        break;
                    }
                }
                allCountBefore = allCountAfter;
            }
        }

        long sum = all.Sum();

        Console.WriteLine("Part2: {0}", sum);
    }

    internal int Evaluate(int display, Operator op)
    {
        int result = display;
        switch (op.Op)
        {
            case OpType.Digit:
                result = result * 10 + op.Digit1;
                break;
            case OpType.Multiply:
                result = display * op.Digit1;
                break;
            case OpType.Divide:
                result = display / op.Digit1;
                break;
            case OpType.Octal:
                result = Convert.ToInt32(Convert.ToString(display, 8));
                break;
            case OpType.Bksp:
                result = display / 10;
                break;
            case OpType.Replace:
                string strDisplay = display.ToString();
                strDisplay = strDisplay.Replace(op.Digit1.ToString(), op.Digit2.ToString());
                result = int.Parse(strDisplay);
                break;
        }
        return result;
    }
    private void LoadData()
    {
        string inputFile = AppDomain.CurrentDomain.BaseDirectory + @"..\..\..\input.txt";

        if (File.Exists(inputFile))
        {
            string? line;
            StreamReader file = new StreamReader(inputFile);
            line = file.ReadLine();
            string[] parts = line.Split(" ");
            foreach (string part in parts)
            {
                string str = part.Replace("[", "").Replace("]", "");
                if (str.Length == 1 )
                {
                    _operators.Add(new Operator(int.Parse(str)));
                }
                else
                {
                    switch (str[0])
                    {
                        case '*':
                            _operators.Add(new Operator(int.Parse(str.Substring(1)), OpType.Multiply));
                            break;
                        case '/':
                            _operators.Add(new Operator(int.Parse(str.Substring(1)), OpType.Divide));
                            break;
                        case 'o':
                            _operators.Add(new Operator(OpType.Octal));
                            break;
                        case 'b':
                            _operators.Add(new Operator(OpType.Bksp));
                            break;
                        default:
                            string str2 = str.Replace("-", "").Replace(">", "");
                            _operators.Add(new Operator(int.Parse(str2.Substring(0,1)), int.Parse(str2.Substring(1))));
                            break;
                    }
                }
            }

            file.Close();
        }
    }

}
