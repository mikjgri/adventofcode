using CommonLib.Solvers;

public class Task1(string[] input) : BaseTask()
{
    protected override object Solve()
    {
        return input.GroupBy(x => x).OrderByDescending(x => x.Count()).Take(3).Select(x => int.Parse(x.Key)).Aggregate((x, y) => x * y);
    }
}