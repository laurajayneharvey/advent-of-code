using System.Drawing;

namespace AdventOfCode._2026
{
    public class Day7
    {
        private List<string> Rows { get; set; } = [];

        public string Run(string input)
        {
            Rows = [.. input.Split("\r\n")];
            var key = "SHOVEL";
            var coordinate = GetCoordinate(key, "");

            return $"{coordinate.X},{coordinate.Y}";
        }

        private Point GetCoordinate(string key, string already)
        {
            already += key;
            var instruction = Rows.First(r => r.StartsWith(key + " "));

            var parts = instruction.Split(' ');

            if (parts.Length == 4)
            {
                //	it's an instruction like "X is at 123,456"
                var coordParts = parts[3].Split(',').Select(int.Parse).ToArray(); // 123,456
                return new Point(coordParts[0], coordParts[1]);
            }

            else if (parts.Length == 5)
            {
                //	it's an instruction like "Y is -2,+8 from X"
                var from = parts[4];
                var first = parts[2].Split(',').Select(x => int.Parse(x.Replace("+", ""))).ToArray(); // -2,+8
                var firstPoint = new Point(first[0], first[1]);
                Point? secondPoint;
                if (from.Contains(','))
                {
                    var second = parts[4].Split(',').Select(int.Parse).ToArray(); // 123,456
                    secondPoint = new Point(second[0], second[1]);
                }
                else
                {
                    secondPoint = GetCoordinate(from, already);
                }

                return new Point(firstPoint.X + secondPoint.Value.X, firstPoint.Y + secondPoint.Value.Y);
            }

            else
            {
                // if (parts.Length == 6)
                //	it's an instruction like "Z is between X and Y"
                var first = parts[3];
                Point? firstPoint;
                if (first.Contains(','))
                {
                    var coordParts = first.Split(',').Select(int.Parse).ToArray(); // 123,456
                    firstPoint = new Point(coordParts[0], coordParts[1]);
                }
                else
                {
                    firstPoint = GetCoordinate(first, already);
                }

                var second = parts[5];
                Point? secondPoint;
                if (second.Contains(','))
                {
                    var coordParts = second.Split(',').Select(int.Parse).ToArray(); // 123,456
                    secondPoint = new Point(coordParts[0], coordParts[1]);
                }
                else
                {
                    secondPoint = GetCoordinate(second, already);
                }

                //	if both are coords, calculate
                // So, if X were at 123,456 and Y were at 121,464, then Z would be at 122,460.
                // 123 + 121 = 244 / 2 = 122
                return new Point((firstPoint.Value.X + secondPoint.Value.X) / 2, (firstPoint.Value.Y + secondPoint.Value.Y) / 2);
            }
        }
    }
}