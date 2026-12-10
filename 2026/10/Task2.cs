using CommonLib.Solvers;

public class Task2(string[] input) : BaseTask()
{
    protected override object Solve()
    {
        var regions = createRegions();

        long result = 1;
        foreach (var region in regions)
        {
            result *= findStepsToShelter(region);
        }
        return result;

        int findStepsToShelter(char[][] region)
        {
            var subRegions = createSubRegions(region);
            var cache = new Dictionary<string, int>();
            var start = subRegions.Select(sr => (1, 1)).ToList();

            // goals
            var goals = subRegions.Select(sr =>
            {
                for (var y = 0; y < sr.Length; y++)
                {
                    for (var x = 0; x < sr[y].Length; x++)
                    {
                        if (sr[y][x] == 'S') return (x, y);
                    }
                }

                throw new InvalidOperationException("No shelter found");
            }).ToList();

            var queue = new PriorityQueue<
                (List<(int x, int y)> positions, int steps), int>();

            queue.Enqueue((start, 0), calculateDistance(start));
            cache[createCacheKey(start)] = 0;

            var directions = new List<(int x, int y)>()
            {
                (1, 0),  //right
                (0, 1),  //down
                (-1, 0), //left
                (0, -1)  //up
            };

            while (queue.TryDequeue(out var state, out _))
            {
                var (positions, steps) = state;
                // Deja vu - "Feels like I've been here before"
                if (cache[createCacheKey(positions)] < steps) continue;

                var allInGoal = positions.Select((pos, i) => subRegions[i][pos.y][pos.x] == 'S').All(res => res);
                if (allInGoal) return steps;

                foreach (var diff in directions)
                {
                    var newPositions = positions.ToList();
                    var somethingMoved = false;

                    for (var i = 0; i < positions.Count; i++)
                    {
                        var grid = subRegions[i];
                        var pos = positions[i];

                        (int x, int y) newPos = (pos.x + diff.x, pos.y + diff.y);

                        if (newPos.x < 0 || newPos.x >= grid[0].Length ||
                            newPos.y < 0 || newPos.y >= grid.Length) continue;

                        var newPosVal = grid[newPos.y][newPos.x];
                        if (newPosVal == '#') continue;

                        newPositions[i] = newPos;
                        somethingMoved = true;
                    }

                    if (!somethingMoved) continue;

                    var cacheKey = createCacheKey(newPositions);
                    var newSteps = steps + 1;

                    if (cache.TryGetValue(cacheKey, out var cachedSteps) && cachedSteps <= newSteps) continue;

                    cache[cacheKey] = newSteps;

                    var priority = newSteps + calculateDistance(newPositions);
                    queue.Enqueue((newPositions, newSteps), priority);
                }
            }

            throw new Exception("Oh noes. Me stupid 🙃");

            int calculateDistance(List<(int x, int y)> positions)
            {
                return positions.Select((pos, i) =>
                    Math.Abs(pos.x - goals[i].x) +
                    Math.Abs(pos.y - goals[i].y)
                ).Max();
            }

            string createCacheKey(List<(int x, int y)> positions)
            {
                return string.Join("#", positions.Select(p => $"{p.x},{p.y}"));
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