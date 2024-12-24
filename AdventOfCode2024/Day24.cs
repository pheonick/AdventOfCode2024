using AoCHelper;
using System.Text.RegularExpressions;

namespace AdventOfCode2024
{
    public partial class Day24 : BaseDay
    {
        private static Dictionary<string, bool> solvedWires = [];

        private static readonly Dictionary<string, Func<string, string, bool>> operations = new()
        {
            ["AND"] = new Func<string, string, bool>((left, right) => solvedWires[left] && solvedWires[right]),
            ["XOR"] = new Func<string, string, bool>((left, right) => solvedWires[left] ^ solvedWires[right]),
            ["OR"] = new Func<string, string, bool>((left, right) => solvedWires[left] || solvedWires[right]),
        };

        public override ValueTask<string> Solve_1()
        {
            var file = File.ReadAllText(InputFilePath);

            var split = file.Split("\r\n\r\n");

            var wires = split[0].Split("\r\n");
            var gates = split[1].Split("\r\n").Select(gate =>
            {
                var match = GateRegex().Match(gate);
                var left = match.Groups[1].Value;
                var operation = match.Groups[2].Value;
                var right = match.Groups[3].Value;
                var result = match.Groups[4].Value;

                return (left, operation, right, result);
            }).ToList();

            solvedWires = wires.ToDictionary(iKey => iKey.Split(": ")[0], iValue => iValue.Split(": ")[1] == "1");

            while (gates.Count > 0)
            {
                for (var i = 0; i < gates.Count; i++)
                {
                    var (left, operation, right, result) = gates[i];

                    if (solvedWires.ContainsKey(left) && solvedWires.ContainsKey(right))
                    {
                        solvedWires.Add(result, operations[operation](left, right));
                        gates.RemoveAt(i);
                        i--;
                    }
                }
            }

            var zWires = solvedWires.Keys.Where(k => k.StartsWith('z')).Order().ToList();

            var total = 0L;

            for (var i = 0; i < zWires.Count; i++)
            {
                var zWire = zWires[i];

                if (solvedWires[zWire])
                {
                    total += 1L << i;
                }
            }

            return ValueTask.FromResult(total.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var wrongWires = new List<string>();

            return ValueTask.FromResult(string.Join(",", wrongWires));
        }

        [GeneratedRegex(@"(\w{3}) (AND|XOR|OR) (\w{3}) -> (\w{3})")]
        private static partial Regex GateRegex();
    }
}
