using CommonLib.Solvers;

public class Task1(string[] input) : BaseTask()
{
    protected override object Solve()
    {
        var trees = input.SelectMany((line, y) => line.Select((c, x) => (c, x, y))).Where(t => t.c == '#').Select(t => (t.x, t.y)).ToHashSet();
        return trees.Sum(tree => Enumerable.Range(1, input.Length - int.Max(tree.x, tree.y)).Count(diff => new List<(int, int)>([
            (tree.x + diff, tree.y), //right
            (tree.x + diff, tree.y + diff), //diagonal
            (tree.x, tree.y + diff)] //down
            ).All(trees.Contains)
        ));
    }
}