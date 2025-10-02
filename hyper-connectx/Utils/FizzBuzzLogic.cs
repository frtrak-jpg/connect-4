namespace Utils;

public static class FizzBuzzLogic
{

    public static void OutputFizzBuzzInstructions()
    {
        
    }

    public static int GetFizzBuzzCount()
    {
        var userInput = Console.ReadLine();

        var countTo = 100;

        if (userInput != null)
        {
            if (!int.TryParse(userInput, out countTo))
            {
                countTo = 100;
            }
        }
        else
        {
            Console.WriteLine("Invalid input");
        }
        
        return countTo;
    }
    public static void OutputFizzBuzz(int countTo)
    {
        for (var i = 1; i <= countTo; i++)
        {
            if (i % 3 == 0)
            {
                Console.Write($"fizz");

                if (i % 5 == 0)
                {
                    Console.Write($"buzz");
                }
        
                Console.Write(", ");
                continue;
            }

            if (i % 5 == 0)
            {
                Console.Write($"buzz, ");
                continue;
            }

            else
            {
                Console.Write(i + ", ");
            }
        }              
    }
}