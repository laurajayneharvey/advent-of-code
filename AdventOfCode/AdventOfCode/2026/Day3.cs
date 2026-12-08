using System.Drawing;

namespace AdventOfCode._2026
{
    public class Day3
    {
        public int Run(string input, bool rotated = false)
        {
            var rows = input.Split("\r\n");
            var rowCount = rows.Length;
            var colCount = rows[0].Length;

            if (rotated)
            {
                return GetRotatedSquares(rows, rowCount, colCount);
            }

            return GetSquares(rows, rowCount, colCount);
        }

        private static int GetSquares(string[] rows, int rowCount, int colCount)
        {
            var squareCount = 0;

            // no point checking the last row as the top of the square
            for (var y0 = 0; y0 < rowCount - 1; y0++)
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

        private static List<Point> GetTrees(string[] rows, int rowCount, int colCount)
        {
            var trees = new List<Point>();

            for (var y = 0; y < rowCount; y++)
            {
                var columns = rows[y].ToCharArray();
                for (var x = 0; x < colCount; x++)
                {
                    if (columns[x] == '#')
                    {
                        trees.Add(new Point(x, y));
                    }
                }
            }

            return trees;
        }

        private static int GetRotatedSquares(string[] rows, int rowCount, int colCount)
        {
            var trees = GetTrees(rows, rowCount, colCount);

            var squares = new List<(Point, Point, Point, Point)>();
            for (var tree1Index = 0; tree1Index < trees.Count - 1; tree1Index++)
            {
                var tree1 = trees[tree1Index];
                for (var tree2index = tree1Index + 1; tree2index < trees.Count; tree2index++)
                {
                    var tree2 = trees[tree2index];

                    // a->b +x+y
                    var xShift = tree2.X - tree1.X;
                    var yShift = tree2.Y - tree1.Y;

                    // b->c -y,+x
                    var tree3X = tree2.X - yShift;
                    var tree3Y = tree2.Y + xShift;
                    var tree3s = trees.Where(t => t.X == tree3X && t.Y == tree3Y);
                    if (!tree3s.Any())
                    {
                        continue;
                    }
                    var tree3 = tree3s.First();

                    // c->d -x,-y
                    var tree4X = tree3.X - xShift;
                    var tree4Y = tree3.Y - yShift;
                    var tree4s = trees.Where(t => t.X == tree4X && t.Y == tree4Y);
                    if (!tree4s.Any())
                    {
                        continue;
                    }
                    var tree4 = tree4s.First();

                    // d->a +y,-x to get back to starting corner tree

                    var corners = new List<Point> { tree1, tree2, tree3, tree4 }.OrderBy(p => p.X).OrderBy(p => p.Y).ToArray();
                    squares.Add((corners[0], corners[1], corners[2], corners[3]));
                }
            }

            return squares.Distinct().Count();
            // would be nice to not need the ordering of the corners and the distinct -
            // would be more performant and could just increase a square count rather than storing squares
        }
    }
}
