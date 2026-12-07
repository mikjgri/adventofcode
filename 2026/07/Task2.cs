using CommonLib.Solvers;

public class Task2(string[] input) : BaseTask()
{
    protected override object Solve() //WIP - doesnt work 🙃
    {
        List<(string pos, string instruction)> instructions = [.. input.Select(line =>
        {
            var s = line.Split(" is ");
            return (s[0], s[1]);
        })];

        //add inverted "from"-instructions
        var invertedFromInstructions = instructions.Where(i => i.instruction.Contains("from")).Select(instruction =>
        {
            var endPos = instruction.instruction.Split("from ")[1];
            var newInstr = instruction.instruction.Replace(endPos, instruction.pos);
            return (endPos, newInstr);
        }).ToList();
        instructions.AddRange(invertedFromInstructions);

        var cache = new Dictionary<string, (int, int)>();
        (int x, int y) findCoordinates(string position)
        {
            Console.WriteLine(position);
            if (cache.TryGetValue(position, out var ret))
            {
                return ret;
            }
            var allPosInstructions = instructions.Where(i => i.pos == position).Select(i => i.instruction);

            var atInstruction = findInstructionMatching("at ");
            if (atInstruction != null) //Example: A is at 10606,13707
            {
                var coordinates = atInstruction.Split("at")[1].Split(",", StringSplitOptions.TrimEntries);
                ret = (int.Parse(coordinates[0]), int.Parse(coordinates[1]));
                cache.Add(position, ret);
                return ret;
            }

            var betweenInstruction = findInstructionMatching("between");
            if (betweenInstruction != null) //Example: D is between E and B
            {
                var positions = betweenInstruction.Split("between")[1].Split("and", StringSplitOptions.TrimEntries);
                var pos1 = findCoordinates(positions[0]);
                var pos2 = findCoordinates(positions[1]);
                ret = ((pos1.x + pos2.x) / 2, (pos1.y + pos2.y) / 2);
                cache.Add(position, ret);
                return ret;
            }

            var fromInstruction = findInstructionMatching("from");
            if (fromInstruction != null) //Example: B is +17,-161 from A
            {
                var split = fromInstruction.Split("from", StringSplitOptions.TrimEntries);
                var relatedPosition = findCoordinates(split[1]);

                var coordinateDiffs = split[0].Split(",", StringSplitOptions.TrimEntries).Select(s => int.Parse(s)).ToArray();
                ret = (relatedPosition.x + coordinateDiffs[0], relatedPosition.y + coordinateDiffs[1]);
                cache.Add(position, ret);
                return ret;
            }
            else
            {
                throw new Exception("Oh noes. Me stupid?");
            }

            string? findInstructionMatching(string pattern)
            {
                return allPosInstructions.FirstOrDefault(pi => pi.Contains(pattern));
            }
        }
        var shovelPos = findCoordinates("X");
        return $"{shovelPos.x},{shovelPos.y}";
    }
}