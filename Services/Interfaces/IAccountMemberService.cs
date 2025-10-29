using BusinessObjects.Models;

namespace Services.Interfaces;

public interface IAccountMemberService
{
    AccountMember? GetById(string accountId);
    AccountMember? GetAccountByCredentials(string username, string password);
}


