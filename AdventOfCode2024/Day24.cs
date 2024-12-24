using AoCHelper;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdventOfCode2024
{
    public partial class Day24 : BaseDay
    {
        private readonly Dictionary<string, bool> initialWires;
        private readonly List<(string left, string operation, string right, string result)> initialGates;

        private static readonly Dictionary<string, Func<Dictionary<string, bool>, string, string, bool>> operations = new()
        {
            ["AND"] = new Func<Dictionary<string, bool>, string, string, bool>((solvedWires, left, right) => solvedWires[left] && solvedWires[right]),
            ["XOR"] = new Func<Dictionary<string, bool>, string, string, bool>((solvedWires, left, right) => solvedWires[left] ^ solvedWires[right]),
            ["OR"] = new Func<Dictionary<string, bool>, string, string, bool>((solvedWires, left, right) => solvedWires[left] || solvedWires[right]),
        };

        public Day24()
        {
            var file = File.ReadAllText(InputFilePath);

            var split = file.Split("\r\n\r\n");

            initialWires = split[0].Split("\r\n").ToDictionary(iKey => iKey.Split(": ")[0], iValue => iValue.Split(": ")[1] == "1");
            initialGates = split[1].Split("\r\n").Select(gate =>
            {
                var match = GateRegex().Match(gate);
                var left = match.Groups[1].Value;
                var operation = match.Groups[2].Value;
                var right = match.Groups[3].Value;
                var result = match.Groups[4].Value;

                return (left, operation, right, result);
            }).ToList();
        }

        public override ValueTask<string> Solve_1()
        {
            var solvedWires = SolveWires(initialWires, initialGates);

            var total = CalculateWireValue(solvedWires, 'z');

            return ValueTask.FromResult(total.ToString());
        }

        private static Dictionary<string, bool> SolveWires(Dictionary<string, bool> initialWires, List<(string left, string operation, string right, string result)> initialGates)
        {
            var solvedWires = initialWires.ToDictionary();
            var unsolvedGates = initialGates.ToList();

            while (unsolvedGates.Count > 0)
            {
                var tempGates = unsolvedGates.ToList();

                for (var i = 0; i < unsolvedGates.Count; i++)
                {
                    var (left, operation, right, result) = unsolvedGates[i];

                    if (solvedWires.ContainsKey(left) && solvedWires.ContainsKey(right))
                    {
                        solvedWires.Add(result, operations[operation](solvedWires, left, right));
                        unsolvedGates.RemoveAt(i);
                        i--;
                    }
                }

                if (unsolvedGates.Count == tempGates.Count)
                {
                    throw new Exception("Unsolvable");
                }
            }

            return solvedWires;
        }

        private static long CalculateWireValue(Dictionary<string, bool> solvedWires, char startingChar)
        {
            var wires = solvedWires.Keys.Where(k => k.StartsWith(startingChar)).Order().ToList();

            var value = 0L;

            for (var i = 0; i < wires.Count; i++)
            {
                var zWire = wires[i];

                if (solvedWires[zWire])
                {
                    value += 1L << i;
                }
            }

            return value;
        }

        public override ValueTask<string> Solve_2()
        {
            var wrongGates = new List<(string left, string operation, string right, string result)>();

            foreach (var (left, operation, right, result) in initialGates)
            {
                if (result.StartsWith('z') && result != "z45")
                {
                    if (operation != "XOR")
                    {
                        wrongGates.Add((left, operation, right, result));
                    }
                }
                else if (!result.StartsWith('z') && !left.StartsWith('x') && !left.StartsWith('y') && !right.StartsWith('x') && !right.StartsWith('y'))
                {
                    if (operation == "XOR")
                    {
                        wrongGates.Add((left, operation, right, result));
                    }
                }
                else if ((left.StartsWith('x') || left.StartsWith('y')) && !left.EndsWith("00") && (right.StartsWith('x') || right.StartsWith('y')) && !right.EndsWith("00"))
                {
                    var expectedNextType = operation == "XOR" ? "XOR" : "OR";

                    var feedsIntoExpectedGate = initialGates.Any(other =>
                        other != (left, operation, right, result) &&
                        (other.left == result || other.right == result) &&
                        other.operation == expectedNextType);

                    if (!feedsIntoExpectedGate)
                    {
                        wrongGates.Add((left, operation, right, result));
                    }
                }
            }

            return ValueTask.FromResult(string.Join(",", wrongGates.Select(g => g.result).Order()));
        }

        [GeneratedRegex(@"(\w{3}) (AND|XOR|OR) (\w{3}) -> (\w{3})")]
        private static partial Regex GateRegex();
    }
}
