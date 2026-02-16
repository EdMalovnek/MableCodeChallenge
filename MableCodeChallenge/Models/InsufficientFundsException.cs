namespace MableCodeChallenge.Models;

public class InsufficientFundsException(string message) : Exception(message)
{
}
