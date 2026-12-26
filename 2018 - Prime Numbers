namespace PrimeNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool repeat = true;

            while (repeat)
            {
                Console.Write("Please enter a number: ");
                int num = int.Parse(Console.ReadLine());

                bool noZeroRem = true;

                if (num <= 1)
                {
                    Console.WriteLine("Not greater than 1");
                }
                else
                {
                    for (int i = 2; i < Math.Sqrt(num); i++)
                    {
                        if (num % i == 0)
                        {
                            noZeroRem = false;
                            Console.WriteLine("Is not prime");
                            break;
                        }
                    }

                    if (noZeroRem == true)
                    {
                        Console.WriteLine("Is prime");
                    }
                }

                Console.Write("Would you like to enter another number? (y/n): ");
                if (Console.ReadLine() == "n")
                {
                    repeat = false;
                }
            }
            
        }
    }
}
