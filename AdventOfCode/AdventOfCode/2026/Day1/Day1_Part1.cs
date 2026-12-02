namespace AdventOfCode._2026.Day1
{
    public class Day1_Part1
    {
        public int Run(string input)
        {
            var containerIds = input.Split("\r\n");
            var groups = containerIds.GroupBy(id => id).ToDictionary(x => x.Key, x => x.Count());
            var ordered = groups.OrderByDescending(g => g.Value).ToArray();

            return int.Parse(ordered[0].Key) * int.Parse(ordered[1].Key) * int.Parse(ordered[2].Key);
        }
    }
}
