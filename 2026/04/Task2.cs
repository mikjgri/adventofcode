using CommonLib.Solvers;

public class Task2(string[] input) : BaseTask()
{
    //big booi!
    //First trying to match patterns to pre-process and remove as many question marks as possible, then going BFS search after
    char[] possibleLetters = ['r', 'o', 'y', 'g', 'b', 'v'];
    protected override object Solve()
    {
        var barcode = input.SelectMany(line => line).ToArray();

        void preProcess(int sliceLength, int requiredExactMatches)
        {
            var mutationsCount = 0;
            var mutationDone = true;
            while (mutationDone)
            {
                mutationDone = false;
                for (int i = 0; i < barcode.Length - sliceLength; i++)
                {
                    if (barcode[i] != '?')
                    {
                        var sliced = barcode[i..(i + sliceLength)];

                        for (int j = 0; j < barcode.Length - sliceLength; j++)
                        {
                            if (i == j) continue;

                            if (sliceFits(j, sliced))
                            {
                                for (int k = 0; k < sliceLength; k++)
                                {
                                    if (barcode[j + k] == '?' && barcode[j + k] != sliced[k])
                                    {
                                        barcode[j + k] = sliced[k];
                                        mutationDone = true;
                                        mutationsCount++;
                                    }
                                }
                            }
                        }

                    }
                }
                
            }
            Console.WriteLine($"Pre-process sliceLength={sliceLength}, requiredExactMatches={requiredExactMatches} removed {mutationsCount} '?'. Remaining: {barcode.Count(bc => bc == '?')}");
            bool sliceFits(int barcodeIndex, char[] slice)
            {
                var exactMatches = 0;
                for (var i = 0; i < slice.Length; i++)
                {
                    if (slice[i] == '?') continue;
                    if (barcode[barcodeIndex + i] == '?') continue;
                    if (slice[i] == barcode[barcodeIndex + i]) exactMatches++;
                    else if (slice[i] != barcode[barcodeIndex + i]) return false;
                }
                return exactMatches >= requiredExactMatches;
            }
        }
        preProcess(30, 10);
        preProcess(5, 1);
        Console.WriteLine($"Pre-processing done. Press a button to chew!");
        Console.ReadKey();

        //BFS
        var paths = new List<string>();

        if (barcode[0] == '?') paths.AddRange(possibleLetters.Select(pL => pL.ToString()));
        else paths.Add(barcode[0].ToString());

        for (var i = 1; i < barcode.Length; i++)
        {
            Console.WriteLine("Depth: " + i);
            var barcodeChar = barcode[i];
            if (barcodeChar != '?')
            {
                addDefined();
            }
            else
            {
                addWildcard();
            }

            if (paths.Any(testPattern)) return i + 1;

            void addDefined()
            {
                for (var j = 0; j < paths.Count; j++)
                {
                    paths[j] += barcodeChar;
                }
            }
            void addWildcard()
            {
                var newPaths = new List<string>();
                for (var j = 0; j < paths.Count; j++)
                {
                    newPaths.AddRange(possibleLetters.Select(pL => paths[j] + pL));
                }
                paths = newPaths;
            }
        }

        return -1;
        bool testPattern(string pattern)
        {
            for (var i = 0; i < barcode.Length; i++)
            {
                var p = pattern[i % pattern.Length];
                if (barcode[i] != '?' && p != barcode[i]) return false;
            }
            return true;
        }
    }
}