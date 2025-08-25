namespace FizzBuzzApp.Interfaces;

public interface IFizzBuzzService
{
    List<string> GetResult();
    bool IsNumberDivisibleByTree(int number);
    bool IsNumberDivisibleByFive(int number);
}
