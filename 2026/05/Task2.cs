using CommonLib.Solvers;

public class Task2(string[] input) : BaseTask()
{
    protected override object Solve()
    {
        var availableButtons = input[0].Replace("[", "").Replace("]", "").Split(" ");

        var results = new HashSet<int>();
        void monkeyPress(int currentValue)
        {
            if (!results.Add(currentValue))
            {
                return;
            }

            foreach (var button in availableButtons)
            {
                var nextValue = calculateSum(currentValue, button);

                if (nextValue <= 9999)
                {
                    monkeyPress(nextValue);
                }
            }
        }

        monkeyPress(0);

        return results.Sum();

        int calculateSum(int num, string button)
        {
            if (button.Length == 1) //[A]
            {
                return num * 10 + int.Parse(button);
            }
            if (button[0] == '*') //[*A]
            {
                return num * int.Parse(button[1..]);
            }
            if (button[0] == '/') //[/A]
            {
                return num / int.Parse(button[1..]);
            }
            if (button[2] == '>') //[A->B]
            {
                return int.Parse(num.ToString().Replace(button[0], button[3]));
            }
            if (button == "oct") //[oct]
            {
                return int.Parse(Convert.ToString(num, 8));
            }
            if (button == "bksp") //[bksp]
            {
                var str = num.ToString();
                return str.Length == 1 ? 0 : int.Parse(str[..(str.Length - 1)]);
            }
            throw new Exception("Invalid button");
        }
    }
}