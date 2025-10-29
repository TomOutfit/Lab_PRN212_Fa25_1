using System.Collections.Generic;

namespace BusinessObjects.Models;

public class JsonRoot
{
    public List<AccountMember>? Accounts { get; set; }
    public List<Category>? Categories { get; set; }
    public List<Product>? Products { get; set; }

    public JsonRoot()
    {
        Accounts = new List<AccountMember>();
        Categories = new List<Category>();
        Products = new List<Product>();
    }
}


