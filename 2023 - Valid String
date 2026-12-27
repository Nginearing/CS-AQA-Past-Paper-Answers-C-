using System.Globalization;

namespace Valid_String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int validAmt = 0;

            string str = " ";

            while (validAmt != 4)
            {
                validAmt = 0;

                Console.Write("Enter a string: ");
                str = Console.ReadLine();

                if (str.Length >= 5 && str.Length <= 7)
                {
                    validAmt++;
                    Console.WriteLine($"Length {str.Length}");
                }

                int upperAmt = 0;
                int uniqueAmt = 0;
                int asciiSum = 0;

                foreach (char c in str)
                {
                    if (char.IsUpper(c))
                    {
                        upperAmt++;
                    }

                    if (str.Count(ch => ch == c) == 1)
                    {
                        uniqueAmt++;
                    }

                    asciiSum += c;
                }

                Console.WriteLine($"ASCII SUM: {asciiSum}");
                Console.WriteLine($"Unique amt: {uniqueAmt}");
                Console.WriteLine($"Upper Amt: {upperAmt}");

                if (upperAmt == str.Length)
                {
                    validAmt++;
                }

                if (uniqueAmt == str.Length)
                {
                    validAmt++;
                }

                if (asciiSum >= 420 && asciiSum <= 600)
                {
                    validAmt++;
                }

                if (validAmt == 4)
                {
                    Console.WriteLine("VALID.");
                } else
                {
                    Console.WriteLine("INVALID.");
                }
            }
        }
    }
}
