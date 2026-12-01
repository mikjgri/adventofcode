using CommonLib.Solvers;

public class Task2(string[] input) : BaseTask()
{
    protected override object Solve()
    {
        return input.GroupBy(x => x).OrderBy(x => x.Count()).Take(3).Select(x => int.Parse(x.Key)).Aggregate((x, y) => x * y);
    }
}