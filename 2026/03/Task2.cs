using CommonLib.Solvers;
//  .#...
//  ....#
//  .....
//  #....
//  ...#.

// 1,0
// 4,1
// 0,3
// 3,4

// 1-4 = 3
// 1 - 0 = 1
// diff = 3,1

// req1 = x-dy, y+dx
// req2 = rx+dx, ry+dy
public class Task2(string[] input) : BaseTask()
{
    protected override object Solve()
    {
        var trees = input.SelectMany((line, y) => line.Select((c, x) => (c, x, y))).Where(t => t.c == '#').Select(t => (t.x, t.y)).ToHashSet();

        var squares = new List<(int, int)[]>();
        foreach (var tree in trees)
        {
            foreach (var otherTree in trees)
            {
                if (otherTree == tree) continue;
                (int xDiff, int yDiff) = (otherTree.x - tree.x, otherTree.y - tree.y);

                (int x, int y) req1 = (tree.x - yDiff, tree.y + xDiff);
                (int x, int y) req2 = (req1.x + xDiff, req1.y + yDiff);

                (int, int)[] nodesInSquare = [tree, otherTree, req1, req2];

                if (nodesInSquare.All(n => trees.Contains(n)) && !squares.Any(square => nodesInSquare.All(n => square.Contains(n))))
                {
                    squares.Add(nodesInSquare);
                }
            }
        }
        return squares?.Count ?? 0;
    }
}