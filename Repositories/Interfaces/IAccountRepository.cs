using BusinessObjects.Models;

namespace Repositories.Interfaces;

public interface IAccountRepository
{
    bool Validate(string username, string password, out Account? account);
}


