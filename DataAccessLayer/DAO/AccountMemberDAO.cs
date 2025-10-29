using System;
using System.Linq;
using BusinessObjects.Models;
using DataAccessLayer.Utilities;

namespace DataAccessLayer.DAO;

public static class AccountMemberDAO
{
    public static AccountMember? GetById(string accountId)
    {
        if (string.IsNullOrWhiteSpace(accountId)) return null;
        try
        {
            var data = DataLoader.LoadFromJson();
            return data.Accounts?.FirstOrDefault(a => a.MemberID.Equals(accountId, StringComparison.OrdinalIgnoreCase));
        }
        catch (Exception ex)
        {
            throw new Exception($"Error fetching account by id: {ex.Message}", ex);
        }
    }
}


