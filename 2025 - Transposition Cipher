namespace TranspositionCipher
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter a string to encrypt:");
            string strToEncrypt = Console.ReadLine();

            Console.WriteLine("Please enter the amount of columns to use:");
            int colsToUse = int.Parse(Console.ReadLine());

            string alphaToEncrypt = "";

            for (int i = 0; i < strToEncrypt.Length; i++)
            {
                if (Char.IsAsciiLetter(strToEncrypt[i]))
                {
                    alphaToEncrypt += strToEncrypt[i];
                }
            }

            float rowsToUse_dec = alphaToEncrypt.Length / colsToUse;

            int rowsToUse = Convert.ToInt32(Math.Floor(rowsToUse_dec) + 1);

            char[,] grid = new char[rowsToUse, colsToUse];

            for (int r = 0; r < rowsToUse; r++)
            {
                for (int c = 0; c < colsToUse; c++)
                {
                    if (((r*3) + c) > alphaToEncrypt.Length-1)
                    {
                        break;
                    } 
                    Console.WriteLine($"{r * 3 + c}");
                    grid[r, c] = alphaToEncrypt[(r * 3) + c];
                }
            }

            string encryptedString = "";

            for (int c = 0; c < colsToUse; c++)
            {
                for (int r = 0; r < rowsToUse; r++)
                {
                    encryptedString += grid[r, c];
                }
            }

            Console.WriteLine("Encrypted string: " + encryptedString);
        }
    }
}
