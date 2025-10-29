using BusinessObjects.Models;
using DataAccessLayer.DAO;
using Repositories.Interfaces;

namespace Repositories;

public class AccountMemberRepository : IAccountMemberRepository
{
    public AccountMember? GetById(string accountId) => AccountMemberDAO.GetById(accountId);
}


