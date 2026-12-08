using CommonLib.Solvers;
using System.Reflection.Metadata.Ecma335;

public class Task1(string[] input) : BaseTask()
{
    protected override object Solve()
    {
        var pwSeed = input[0].Split(":", StringSplitOptions.TrimEntries)[1];
        var pwStart = int.Parse(input[1].Split(":")[1]);
        var pwLength = int.Parse(input[2].Split(":")[1]);

        for (var i = 0; pwSeed.Length <= pwStart + pwLength; i++)
        {
            var copySlice = string.Join("", pwSeed[i..(i * 2 + 1)].Reverse().ToArray());
            pwSeed += copySlice;
        }

        return pwSeed[(pwStart - 1)..(pwStart + pwLength - 1)];
    }
}