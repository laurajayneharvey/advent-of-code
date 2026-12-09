namespace AdventOfCode._2026
{
    public class Day4
    {
        public int Run(string input, bool removeLineBreaks = false)
        {
            string[] barcodes = [];
            if (removeLineBreaks)
            {
                var barcode = input.Replace("\r\n", "");
                barcodes = [barcode];
            }
            else
            {
                barcodes = input.Split("\r\n");
            }

            var totalCount = 0;
            for (var rowIndex = 0; rowIndex < barcodes.Length; rowIndex++)
            {
                var barcode = barcodes[rowIndex].Trim('?').ToCharArray().Select((c, indexOfC) => (c, indexOfC));
                if (!barcode.Any()) // all ?s
                {
                    totalCount++;
                }
                for (var patternSize = 1; patternSize <= barcode.Count(); patternSize++)
                {
                    var found = false;
                    for (var groupIndex = 0; groupIndex < patternSize; groupIndex++)
                    {
                        var coloursInGroup = barcode.Where(i => i.indexOfC % patternSize == groupIndex && i.c != '?').DistinctBy(i => i.c);
                        if (coloursInGroup.Count() > 1)
                        {
                            // found a failing group
                            break;
                        }
                        if (groupIndex == patternSize - 1)
                        {
                            // all groups passed
                            found = true;
                        }
                    }
                    if (found)
                    {
                        totalCount += patternSize;
                        break;
                    }
                }
            }

            return totalCount;
        }
    }
}