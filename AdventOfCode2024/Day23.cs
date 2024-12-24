using AoCHelper;
using System.Collections;

namespace AdventOfCode2024
{
    public class Day23 : BaseDay
    {
        public override ValueTask<string> Solve_1()
        {
            List<(string left, string right)> connections = File.ReadAllLines(InputFilePath).Select(l =>
            {
                var split = l.Split('-');
                return (split[0], split[1]);
            }).ToList();

            var allTriples = new List<List<string>>();

            for (var i = 0; i < connections.Count; i++)
            {
                var connection = connections[i];

                for (var j = i + 1; j < connections.Count; j++)
                {
                    var otherConnection = connections[j];

                    if (connection.right == otherConnection.left)
                    {
                        allTriples.Add([connection.left, connection.right, otherConnection.right]);
                    }

                    if (connection.right == otherConnection.right)
                    {
                        allTriples.Add([connection.left, connection.right, otherConnection.left]);
                    }
                }
            }

            var connectedTriples = new Hashtable();

            for (var i = 0; i < allTriples.Count; i++)
            {
                var item = allTriples[i];

                var firstConnected = item.First();
                var lastConnected = item.Last();

                for (var j = 0; j < connections.Count; j++)
                {
                    var (left, right) = connections[j];

                    if (firstConnected == left && lastConnected == right
                        || firstConnected == right && lastConnected == left)
                    {
                        var hash = item[0].GetHashCode() + item[1].GetHashCode() + item[2].GetHashCode();
                        if (!connectedTriples.Contains(hash))
                        {
                            connectedTriples.Add(hash, item);
                        }
                    }
                }
            }

            var total = connectedTriples.Values.Cast<List<string>>().Where(l => l.Any(i => i.StartsWith('t'))).Count();

            return ValueTask.FromResult(total.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            List<(string left, string right)> connections = File.ReadAllLines(InputFilePath).Select(l =>
            {
                var split = l.Split('-');
                return (split[0], split[1]);
            }).ToList();

            // find each left where it has 13 pairs
            // see if every right is connected to all the same elements
            var dict = new Dictionary<string, List<string>>();

            foreach (var (left, right) in connections)
            {
                dict.TryAdd(left, []);
                dict[left].Add(right);
                dict.TryAdd(right, []);
                dict[right].Add(left);
            }

            var good = new Dictionary<string, List<string>>();

            foreach (var d in dict)
            {
                var dHits = 0;
                foreach (var i in d.Value)
                {
                    var iHits = 0;

                    foreach (var (left, right) in connections)
                    {
                        if (i == left && (d.Value.Contains(right) || d.Key == right))
                        {
                            iHits++;
                        }
                        if (i == right && (d.Value.Contains(left) || d.Key == left))
                        {
                            iHits++;
                        }
                    }

                    if (iHits == 12)
                    {
                        dHits++;
                    }
                }
                if (dHits == 12)
                {
                    good.Add(d.Key, d.Value);
                }
            }

            var key = string.Join(',', good.Keys.Order());
            
            return ValueTask.FromResult(key);
        }
    }
}
