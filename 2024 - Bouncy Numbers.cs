namespace Bouncy_Numbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string num = "0";

            while (int.Parse(num) <= 0)
            {
                Console.Write("Enter an integer larger than zero: ");
                num = Console.ReadLine();
            }

            int increases = 1;
            int decreases = 1;
            
            bool increasing = true;
            bool decreasing = true;

            int lastdig = num[0];

            for (int i = 0; i < num.Length; i++)
            {
                if (num[i] > lastdig)
                {
                    increases++;
                    decreasing = false;
                } else if (num[i] < lastdig)
                {
                    decreases++;
                    increasing = false;
                }

                lastdig = num[i];
            }

            if (!decreasing && !increasing)
            {
                if (increases == decreases)
                {
                    Console.WriteLine($"{num} is a perfectly bouncy number");
                }
                else
                {
                    Console.WriteLine($"{num} is a bouncy number");
                }
            }
            else
            {
                Console.WriteLine($"{num} is a number that is not bouncy");
            }
        }
    }
}
