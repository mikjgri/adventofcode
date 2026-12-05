using CommonLib.Solvers;

public class Task1(string[] input) : BaseTask()
{
    protected override object Solve()
    {
        var availableButtons = input[0].Replace("[", "").Replace("]", "").Split(" ");

        var results = new HashSet<int>();
        void monkeyPress(List<string> chain, string node = "")
        {
            if (chain.Count >= 3)
            {
                return;
            }
            if (!string.IsNullOrEmpty(node))
            {
                chain.Add(node);
            }
            if (chain.Count != 0)
            {
                results.Add(calculateSum(chain));
            }
            foreach (var button in availableButtons)
            {
                monkeyPress(chain, button);
            }
            if (chain.Count > 0)
            {
                chain.RemoveAt(chain.Count - 1);
            }
        }
        monkeyPress([]);

        return results.Sum();

        int calculateSum(List<string> buttonArray)
        {
            var num = 0;
            foreach (var bVal in buttonArray)
            {
                if (bVal.Length == 1) //[A]
                {
                    num = int.Parse($"{(num != 0 ? num : "")}{bVal}");
                }
                else if (bVal[0] == '*') //[*A]
                {
                    num = num * int.Parse(bVal[1..]);
                }
                else if(bVal[0] == '/') //[/A]
                {
                    num = (int)(num / int.Parse(bVal[1..]));
                }
                else if(bVal[2] == '>') //[A->B]
                {
                    num = int.Parse(num.ToString().Replace(bVal[0], bVal[3]));
                }
                else if(bVal == "oct") //[oct]
                {
                    num = int.Parse(Convert.ToString(num, 8));
                }
                else if(bVal == "bksp") //[bksp]
                {

                    var str = num.ToString();
                    num = str.Length == 1 ? 0 : int.Parse(str[..(str.Length - 1)]);
                }
            }
            return num;
        }
    }
}