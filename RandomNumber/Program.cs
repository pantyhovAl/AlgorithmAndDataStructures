namespace randomchis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int min = 0;
            int max = 0;
            int count = 0;
            int countGame = 0;
            Random rnd = new Random();
            char answer = 'y';
            do
            {
                int counter = PlayGame(rnd);

                if (min == 0 || min > counter) min = counter;
                max = max < counter ? counter : max;
                countGame++;
                count += counter;


                Console.WriteLine("Do you want play again?");
                answer = Convert.ToChar(Console.Read());
            } while (answer == 'y');
            Console.WriteLine($"min = {min} max= {max} avg = {count * 1.0 / countGame}");


            static int PlayGame(Random rnd)
            {
                int counter = 0;
                int number = rnd.Next(1, 101);

                while (true)
                {
                    counter++;
                    int userNumber = GetUserNumber();
                    if (userNumber > number)
                        Console.WriteLine("Your number is greater");
                    else if (userNumber < number)
                        Console.WriteLine("Your number is less");
                    else
                    {
                        Console.WriteLine("Your are win");
                        return counter;
                    }
                }
            }



            static int GetUserNumber()
            {
                int userNumber = 0;
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("input number from [1,100]");
                    if (!int.TryParse(Console.ReadLine(), out userNumber) || userNumber > 100 || userNumber < 1)
                        Console.WriteLine("input number from [1,100]");
                    else
                        return userNumber;
                    if (i == 2)
                    {
                        Console.WriteLine("You are stupid");
                        return 0;

                    }

                }
                return 0;
            }

        }
    }
}

