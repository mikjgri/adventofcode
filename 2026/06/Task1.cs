using CommonLib.Solvers;

public class Task1(string[] input) : BaseTask()
{
    protected override object Solve()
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

        #region Grid solution
        ////lets build a grid!
        //var buildingBlocks = nodes.ToDictionary<int, HashSet<int>>();
        //var prevNode = nodes.First(n => n.Value.Count == 2);
        //List<List<int>> grid = [[prevNode.Key]];
        //buildingBlocks.Remove(prevNode.Key);
        //while (true) //top wall
        //{
        //    var relatedWallOrCorner = prevNode.Value.First(relNode => buildingBlocks.ContainsKey(relNode) && buildingBlocks[relNode].Count < 4);
        //    grid[0].Add(relatedWallOrCorner);
        //    buildingBlocks.Remove(relatedWallOrCorner);
        //    if (nodes[relatedWallOrCorner].Count == 2) break; //found corner. Top wall done
        //    prevNode = nodes.First(n => n.Key == relatedWallOrCorner);
        //}
        //for (var y = 1; buildingBlocks.Count != 0; y++)
        //{
        //    for (var x=0; x < grid[0].Count; x++)
        //    {
        //        if (x == 0) grid.Add([]);
        //        var aboveNode = grid[y-1][x];
        //        var next = buildingBlocks.First(bb => bb.Value.Contains(aboveNode));
        //        grid[y].Add(next.Key);
        //        buildingBlocks.Remove(next.Key);
        //    }
        //}
        //var middle = grid[0].Count() / 2;
        //return grid[middle][middle];
        #endregion

        #region Diagonal solution
        //lets build a diagonal
        var diagonal = new List<int>
        {
            nodes.First(n => n.Value.Count == 2).Key
        };
        var deadNodes = new List<int>();
        while (true)
        {
            var prevConnected = nodes[diagonal.Last()];
            var unusedConnected = prevConnected.Where(pc => !diagonal.Contains(pc) && !deadNodes.Contains(pc)).ToArray();
            if (unusedConnected.Length == 0) break;
            var unionNode = nodes[unusedConnected[0]].Intersect(nodes[unusedConnected[1]]).FirstOrDefault(un => !diagonal.Contains(un));
            deadNodes.AddRange(unusedConnected);

            diagonal.Add(unionNode);
        }

        return diagonal[diagonal.Count / 2];
        #endregion
    }
}