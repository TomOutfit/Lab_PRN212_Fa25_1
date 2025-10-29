using BusinessObjects.Models;
using Repositories;
using Repositories.Interfaces;
using Services.Interfaces;

namespace Services;

public class AccountMemberService : IAccountMemberService
{
    private readonly IAccountMemberRepository _repo;
    public AccountMemberService() : this(new AccountMemberRepository()) {}
    public AccountMemberService(IAccountMemberRepository repo) => _repo = repo;

    public AccountMember? GetById(string accountId) => _repo.GetById(accountId);

    public AccountMember? GetAccountByCredentials(string username, string password)
    {
        var acc = _repo.GetById(username);
        if (acc == null) return null;
        return acc.MemberPassword == password ? acc : null;
    }
}
