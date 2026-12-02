using CommonLib.Solvers;

public class Task2(string[] input) : BaseTask()
{
    char[] pattern = ['r', 'o', 'y', 'g', 'b', 'v'];
    protected override object Solve()
    {
        var program = input[0].Select(x => x).ToArray();

        var posIndex = 0;
        return program.OrderByDescending(x => x == 'r' ? int.MaxValue : pattern.IndexOf(x)).Sum(color =>
        {
            var nextPos = pattern.IndexOf(color);
            var movement = nextPos > posIndex ? nextPos - posIndex : pattern.Length - posIndex + nextPos;
            posIndex = nextPos;
            return movement;
        });
    }
}