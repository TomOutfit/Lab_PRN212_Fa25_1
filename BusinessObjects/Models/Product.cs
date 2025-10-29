using System.Text.Json.Serialization;

namespace BusinessObjects.Models;

public class Product
{
    public Product() { }

    public Product(int id, string name, int catID, short unitInStock, decimal price)
    {
        ProductId = id;
        ProductName = name;
        CategoryId = catID;
        UnitsInStock = unitInStock;
        Price = price;
    }

    [JsonPropertyName("ProductID")]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int UnitsInStock { get; set; }
    [JsonPropertyName("UnitPrice")]
    public decimal Price { get; set; }

    public Category? Category { get; set; }
}
