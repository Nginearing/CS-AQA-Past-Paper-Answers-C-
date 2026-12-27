namespace RLE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string to compress using RLE: ");
            string toCompress = Console.ReadLine();

            string curCompress = "";
            char lastChar = ' ';
            int curAmt = 0;

            string compressedStr = "";

            for (int i = 0; i < toCompress.Length; i++)
            {
                if (lastChar == toCompress[i] && i != 0)
                {
                    curAmt++;
                    curCompress = $"{lastChar} {curAmt} ";
                } else
                {
                    compressedStr += curCompress;
                    curCompress = $"{toCompress[i]} 1 ";
                    curAmt = 1;
                }

                if (i == toCompress.Length-1)
                {
                    compressedStr += curCompress;
                }

                lastChar = toCompress[i];
            }

            Console.WriteLine(compressedStr);
        }
    }
}
