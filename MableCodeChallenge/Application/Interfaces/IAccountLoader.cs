using MableCodeChallenge.Models;

namespace MableCodeChallenge.Application.Interfaces;

public interface IAccountLoader
{
    Dictionary<string, Account> LoadFromCsv(string filePath);
}
