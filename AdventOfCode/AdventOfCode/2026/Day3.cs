namespace AdventOfCode._2026
{
    public class Day3
    {
        public int Run(string input)
        {
            var rows = input.Split("\r\n");
            var rowCount = rows.Length;
            var colCount = rows[0].Length;
            var squareCount = 0;

            // no point checking the last row as the top of the square
            for (var y0 = 0; y0 < rows.Length - 1; y0++)
            {
                var top = rows[y0].ToCharArray();

                // need at least two trees on a row
                if (top.Count(column => (char)(column) == '#') < 2)
                {
                    continue;
                }

                // no point checking the last column as the left of the square
                for (var x0 = 0; x0 < colCount - 1; x0++)
                {
                    // get first tree
                    if (top[x0] != '#')
                    {
                        continue;
                    }

                    for (var x1 = x0 + 1; x1 < colCount; x1++)
                    {
                        // get second tree
                        if (top[x1] != '#')
                        {
                            continue;
                        }

                        // now have a pair (x0,y0) and (x1,y0) // (0,0) (5,0)

                        var y1 = y0 + (x1 - x0);
                        if (y1 > y0 && y1 < rowCount)
                        {
                            var bottom = rows[y1];

                            // try to find a tree at (x0,y1), if there's none, move on // (0,5)
                            if (bottom[x0] != '#')
                            {
                                continue;
                            }

                            // try to find a tree at (x1,y1), if there's none, move on // (0,5)
                            if (bottom[x1] != '#')
                            {
                                continue;
                            }

                            // found a square
                            squareCount++;
                        }
                    }
                }
            }

            return squareCount;
        }
    }
}
