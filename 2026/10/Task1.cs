using CommonLib.Solvers;

public class Task1(string[] input) : BaseTask()
{
    protected override object Solve()
    {
        var regions = createRegions();

        long result = 1;
        foreach (var region in regions)
        {
            var subRegions = createSubRegions(region);
            result *= subRegions.Sum(findStepsToShelter);
        }
        return result;

        int findStepsToShelter(char[][] subregion)
        {
            var cache = new Dictionary<(int x, int y), int>();
            var start = (1, 1);
            return runToTheShelterDfs(start, 0)!.Value;

            int? runToTheShelterDfs((int x, int y) pos, int steps)
            {
                if (cache.TryGetValue(pos, out var cachedSteps) && cachedSteps <= steps)
                {
                    return null;
                }
                if (pos.x < 0 || pos.x > subregion[0].Length - 1 || pos.y < 0 || pos.y > subregion.Length - 1) return null; //replace with IsInGrid
                var posVal = subregion[pos.y][pos.x];
                if (posVal == '#') return null;
                if (posVal == 'S') return steps;
                cache[pos] = steps;

                var directions = new List<(int x, int y)>()
        {
            (pos.x + 1, pos.y), //right
            (pos.x, pos.y + 1), //down
            (pos.x - 1, pos.y), //left
            (pos.x, pos.y - 1) //up
        };
                return directions.Select(dir => runToTheShelterDfs(dir, steps + 1)).Where(res => res.HasValue).OrderBy(res => res).FirstOrDefault();
            }
        }

        List<char[][]> createRegions()
        {
            List<char[][]> regions = [];
            var i = 0;
            while (i < input.Length)
            {
                var region = input[i..].TakeWhile(line => !string.IsNullOrEmpty(line)).Select(l => l.Select(c => c).ToArray()).ToArray();
                regions.Add(region);
                i += region.Length + 1;
            }
            return regions;
        }
        List<char[][]> createSubRegions(char[][] region)
        {
            var delimiters = Enumerable.Range(0, region[1].Length).Where(x => region[1][x] == '@').Select(x => x - 1).Append(region[0].Length - 1).ToArray();

            var subregions = new List<char[][]>();

            for (int i = 0; i < delimiters.Length - 1; i++)
            {
                int start = delimiters[i];
                int end = delimiters[i + 1];

                subregions.Add([.. region.Select(row => row[start..(end + 1)])]);
            }

            return subregions;
        }
    }
}