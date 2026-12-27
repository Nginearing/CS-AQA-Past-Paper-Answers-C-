namespace Most_Freq_Digit
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How many numeric digits would you like to enter? ");
            int amtNum = int.Parse(Console.ReadLine());

            List<int> digitDict = new List<int>();
            Dictionary<int, int> highestFreqDict = new Dictionary<int, int>();

            int highestFreq = 0;

            bool multimodal = false;

            for (int i = 0; i < amtNum; i++)
            {
                Console.Write"Enter a number: ");
                int num = int.Parse(Console.ReadLine());

                digitDict.Add(num);

                int currentFreq = digitDict.Count(c => c == num);

                if (highestFreq < currentFreq)
                {
                    highestFreqDict.Clear();
                    highestFreqDict.Add(num, currentFreq);
                    highestFreq = currentFreq;
                    multimodal = false;
                }
                else if (highestFreq == currentFreq)
                {
                    highestFreqDict.Add(num, highestFreq);
                    multimodal = true;
                }
            }

            if (multimodal)
            {
                Console.WriteLine("Data was multimodal");
            } else
            {
                Console.WriteLine(highestFreqDict.ElementAt(0).Key + " was the most frequently entered digit and was entered " + highestFreqDict.ElementAt(0).Value + " times.");
            }
        }
    }
}
