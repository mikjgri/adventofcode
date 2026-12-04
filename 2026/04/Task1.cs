using CommonLib.Solvers;

public class Task1(string[] input) : BaseTask()
{
    char[] possibleLetters = ['r', 'o', 'y', 'g', 'b', 'v'];
    protected override object Solve()
    {
        var barcodes = input.Select(l => l.Select(c => c).ToArray()).ToArray();

        return barcodes.Sum(barcode =>
        {
            //DFS
            var possiblePattern = findPattern();

            return possiblePattern!.Length;

            string? findPattern(string p = "")
            {
                if (!string.IsNullOrEmpty(p) && testPattern(p)) return p;
                if (p.Length >= barcode.Length) return null;

                char[] nextLetters = barcode[p.Length] == '?' ? possibleLetters : [barcode[p.Length]];

                var nextPatterns = nextLetters.Select(nextLetter => findPattern(string.Concat(p, nextLetter)));
                return nextPatterns.Where(nextPattern => !string.IsNullOrEmpty(nextPattern)).OrderBy(nextPattern => nextPattern!.Length).FirstOrDefault();
            }
            bool testPattern(string pattern)
            {
                for (var i = 0; i < barcode.Length; i++)
                {
                    var p = pattern[i % pattern.Length];
                    if (barcode[i] != '?' && p != barcode[i]) return false;
                }
                return true;
            }
        });
    }
}