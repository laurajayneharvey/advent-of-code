namespace AdventOfCode._2026
{
    public class Day6
    {
        public int Run(string input)
        {
            var connections = GetAllConnections(input);

            // 2 connections = corner, 3 connections = edge, 4 connections = inner
            var inner = connections.Where(c => c.Value.Count == 4);
            while (inner.Count() > 1)
            {
                // remove corners and edges
                var notInner = connections.Where(c => c.Value.Count != 4);
                foreach (var item in notInner)
                {
                    connections.Remove(item.Key);
                    connections = connections.ToDictionary(g => g.Key, g => g.Value.Where(v => v != item.Key).ToList());
                }

                inner = connections.Where(c => c.Value.Count == 4);
            }

            return inner.First().Key;
        }

        private Dictionary<int, List<int>> GetAllConnections(string input)
        {
            var rows = input.Split("\r\n");
            var connections = new Dictionary<int, List<int>>();
            foreach (var row in rows)
            {
                var parts = row.Split('-');

                var id = int.Parse(parts[0]);
                var wiredTo = parts[1].Split(',').Select(int.Parse).ToList();

                // add LHS to RHS
                if (!connections.ContainsKey(id))
                {
                    connections.Add(id, wiredTo);
                }
                else
                {
                    connections[id].AddRange(wiredTo);
                }

                // add RHS to LHS
                foreach (var item in wiredTo)
                {
                    if (!connections.ContainsKey(item))
                    {
                        connections.Add(item, [id]);
                    }
                    else
                    {
                        connections[item].Add(id);
                    }
                }
            }

            return connections.ToDictionary(g => g.Key, g => g.Value.Distinct().ToList());
        }
    }
}