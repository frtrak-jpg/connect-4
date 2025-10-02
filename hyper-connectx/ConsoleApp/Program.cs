
using Utils;

Console.WriteLine("Hello, World!");

Console.WriteLine("Fizz buzz is a group word game " +
                  "for children to teach them " +
                  "about division.[1] Players take turns to count incrementally," +
                  " replacing any number divisible by three " +
                  "with the word \"fizz\", and any number divisible by five " +
                  "with the word \"buzz\", and any number " +
                  "divisible by both three and five with the word \"fizzbuzz\".");

FizzBuzzLogic.OutputFizzBuzzInstructions();
var countTo = FizzBuzzLogic.GetFizzBuzzCount();
FizzBuzzLogic.OutputFizzBuzz(countTo);


    
 