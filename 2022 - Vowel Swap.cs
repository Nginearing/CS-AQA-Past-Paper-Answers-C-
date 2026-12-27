namespace VowelSwap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a string to swap the vowels of:");
            string input = Console.ReadLine();

            string vowels = "aeiou";
            List<char> vowelsInStr = new List<char>();

            foreach (char c in input)
            {
                if (vowels.Contains(c.ToString().ToLower()))
                {
                    vowelsInStr.Add(c);
                }
            }

            int vowelPos = 0;
            string output = "";

            for (int i = 0; i < input.Length; i++)
            {
                if (vowels.Contains(input[i].ToString().ToLower()))
                {
                    vowelPos++;
                    output += vowelsInStr[vowelsInStr.Count() - vowelPos];
                } else
                {
                    output += input[i];
                }
            }

            Console.WriteLine($"Output: {output}");
        }
    }
}
