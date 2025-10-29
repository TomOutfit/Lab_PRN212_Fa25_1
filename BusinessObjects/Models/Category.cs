using System.Text.Json.Serialization;

namespace BusinessObjects.Models;

public class Category
{
    public Category()
    {
        Products = new HashSet<Product>();
    }

    public Category(int catID, string catName)
    {
        CategoryId = catID;
        CategoryName = catName ?? string.Empty;
    }

    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = new HashSet<Product>();

    public override string ToString() => CategoryName;
}
