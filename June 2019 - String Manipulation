namespace String_Manipulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = new string[2];

            for (int i = 0; i < 2; i++)
            {
                Console.Write("Please enter a word: ");
                words[i] = Console.ReadLine();
            }

            int sharedLetters = 0;

            for (int i = 0; i < words[0].Length;i++)
            {
                if (words[1].Count(c => c == words[0][i]) >= words[0].Count(c => c == words[0][i]))
                {
                    sharedLetters++;
                }
            }

            if (sharedLetters == words[0].Length)
            {
                Console.WriteLine("The first word can be formed using the letters from the second word");
            } else
            {
                Console.WriteLine("The first word cannot be formed using the letters from the second word");
            }
        }
    }
}
