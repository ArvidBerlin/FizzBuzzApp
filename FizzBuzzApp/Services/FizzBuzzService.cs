using FizzBuzzApp.Interfaces;

namespace FizzBuzzApp.Services;

public class FizzBuzzService : IFizzBuzzService
{
    public List<string> GetResult()
    {
        var result = new List<string>();

        var number = 1;

        while (number <= 100)
        {
            if (IsNumberDivisibleByTree(number) && IsNumberDivisibleByFive(number))
                result.Add("FizzBuzz");
            else if (IsNumberDivisibleByTree(number))
                result.Add("Fizz");
            else if (IsNumberDivisibleByFive(number))
                result.Add("Buzz");
            else
                result.Add(number.ToString());

            number++;
        }

        return result;
    }

    public bool IsNumberDivisibleByTree(int number)
    {
        if (number % 3 == 0)
            return true;

        return false;
    }

    public bool IsNumberDivisibleByFive(int number)
    {
        if (number % 5 == 0)
            return true;

        return false;
    }
}
