namespace Harshad_Numbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            string inputStr = Console.ReadLine();
            int inputInt = int.Parse(inputStr);

            int harshadCount = 0;
            int nthHarshadNum = 0;
            int num = 1;

            while (harshadCount < inputInt)
            {
                string numStr = num.ToString();

                int sum = 0;

                foreach (char dig in numStr)
                {
                    int digInt = int.Parse(dig.ToString());

                    sum += digInt;

                }

                if (num % sum == 0)
                {
                    harshadCount++;
                    nthHarshadNum = num;
                }

                num++;
            }

            Console.WriteLine(nthHarshadNum);
        }
    }
}
