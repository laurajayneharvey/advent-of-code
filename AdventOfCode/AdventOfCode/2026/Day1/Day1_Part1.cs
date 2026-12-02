namespace AdventOfCode._2026.Day1
{
    public class Day1
    {
        public int Run(string input, bool leastCommon = false)
        {
            var containerIds = input.Split("\r\n");
            var groups = containerIds.GroupBy(id => id).ToDictionary(x => x.Key, x => x.Count());
            var ordered = leastCommon ? [.. groups.OrderBy(g => g.Value)] : groups.OrderByDescending(g => g.Value).ToArray();

            return int.Parse(ordered[0].Key) * int.Parse(ordered[1].Key) * int.Parse(ordered[2].Key);
        }
    }
}
