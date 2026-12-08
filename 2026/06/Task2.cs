using CommonLib;
using CommonLib.Solvers;

public class Task2(string[] input) : BaseTask()
{
    protected override object Solve() //WIP
    {
        var relations = new HashSet<(int, int)>();
        foreach (var line in input)
        {
            var split = line.Split("-");
            var sourceLight = int.Parse(split[0]);
            var otherLights = split[1].Split(",");
            foreach (var oL in otherLights)
            {
                var otherLight = int.Parse(oL);
                var relation = sourceLight < otherLight ? (sourceLight, otherLight) : (otherLight, sourceLight);
                relations.Add(relation);
            }
        }
        var maxId = relations.Max(r => int.Max(r.Item1, r.Item2));

        Dictionary<int, HashSet<int>> nodes = Enumerable.Range(1, maxId).Select(id => (id, relations.Where(r => id == r.Item1 || id == r.Item2).Select(r => id != r.Item1 ? r.Item1 : r.Item2).ToHashSet())).Where(r => r.Item2.Count > 0).ToDictionary();

        //lets build a grid!
        var buildingBlocks = nodes.ToDictionary<int, HashSet<int>>();
        var prevNode = nodes.First(n => n.Value.Count == 2);
        List<List<int>> grid = [[prevNode.Key]];
        buildingBlocks.Remove(prevNode.Key);
        while (true) //top wall
        {
            var relatedWallOrCorner = prevNode.Value.First(relNode => buildingBlocks.ContainsKey(relNode) && buildingBlocks[relNode].Count < 4);
            grid[0].Add(relatedWallOrCorner);
            buildingBlocks.Remove(relatedWallOrCorner);
            if (nodes[relatedWallOrCorner].Count == 2) break; //found corner. Top wall done
            prevNode = nodes.First(n => n.Key == relatedWallOrCorner);
        }
        for (var y = 1; buildingBlocks.Count != 0; y++)
        {
            for (var x = 0; x < grid[0].Count; x++)
            {
                if (x == 0) grid.Add([]);
                var aboveNode = grid[y - 1][x];
                var next = buildingBlocks.First(bb => bb.Value.Contains(aboveNode));
                grid[y].Add(next.Key);
                buildingBlocks.Remove(next.Key);
            }
        }

        for (var i = 0; i <= 1; i++)
        {
            for (var y = 0; y < 4; y++)
            {
                grid = Rotate90(grid);
                var posId2026 = FindId2026(grid);
                if (posId2026 != default)
                {
                    return $"{posId2026.x},{posId2026.y}";
                }
            }
            grid = Flip(grid);
        }
        return "Boo hoo :(";

        List<List<int>> Rotate90(List<List<int>> grid)
        {
            var rows = grid.Count;
            var cols = grid[0].Count;

            var result = new List<List<int>>();

            for (int x = 0; x < cols; x++)
            {
                var row = new List<int>();

                for (int y = rows - 1; y >= 0; y--)
                    row.Add(grid[y][x]);

                result.Add(row);
            }

            return result;
        }
        List<List<int>> Flip(List<List<int>> grid)
        {
            return [.. grid.Select(row => row.AsEnumerable().Reverse().ToList())];
        }
        (int x, int y) FindId2026(List<List<int>> grid)
        {
            (int x, int y) id1Pos = (47, 30);
            (int x, int y) id2Pos = (29, 59);
            (int x, int y) id3Pos = (56, 35);

            var gridId1Pos = FindPosInGrid(1, grid);
            var diffId1 = (gridId1Pos.x - id1Pos.x, gridId1Pos.y - id1Pos.y);

            var gridId2Pos = FindPosInGrid(2, grid);
            var diffId2 = (gridId2Pos.x - id2Pos.x, gridId2Pos.y - id2Pos.y);

            var gridId3Pos = FindPosInGrid(3, grid);
            var diffId3 = (gridId3Pos.x - id3Pos.x, gridId3Pos.y - id3Pos.y);

            var gridId2026Pos = FindPosInGrid(2026, grid);

            return (diffId1 == diffId2 && diffId1 == diffId3 ? (gridId2026Pos.x - diffId1.Item1, gridId2026Pos.y - diffId1.Item2) : default);
        }
        (int x, int y) FindPosInGrid(int id, List<List<int>> grid)
        {
            for (int y = 0; y < grid.Count; y++)
            {
                int x = grid[y].IndexOf(id);

                if (x != -1)
                    return (x, y);
            }

            return (-1, -1);
        }

    }
}