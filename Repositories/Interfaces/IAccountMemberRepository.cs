using BusinessObjects.Models;

namespace Repositories.Interfaces;

public interface IAccountMemberRepository
{
    AccountMember? GetById(string accountId);
}


