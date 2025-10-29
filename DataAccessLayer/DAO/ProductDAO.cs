using BusinessObjects.Models;
using DataAccessLayer.Utilities;

namespace DataAccessLayer.DAO;

public sealed class ProductDAO
{
    private static readonly Lazy<ProductDAO> _instance = new(() => new ProductDAO());
    public static ProductDAO Instance => _instance.Value;

    private readonly List<Product> _products = new();
    private JsonRoot _data = new();

    private ProductDAO()
    {
        // Load from JSON storage
        _data = DataLoader.LoadFromJson();
        if (_data.Products != null)
        {
            _products.AddRange(_data.Products);
        }
    }

    public List<Product> GetAll() => _products
        .Select(p => new Product
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Price = p.Price,
            UnitsInStock = p.UnitsInStock,
            CategoryId = p.CategoryId,
            Category = _data.Categories?.FirstOrDefault(c => c.CategoryId == p.CategoryId)
        })
        .OrderBy(p => p.ProductName)
        .ToList();

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.ProductId == id);

    public void Add(Product product)
    {
        if (_products.Any(p => p.ProductId == product.ProductId))
            throw new InvalidOperationException($"Product with ID {product.ProductId} already exists.");
        _products.Add(product);
        Persist();
    }

    public void Update(Product product)
    {
        var idx = _products.FindIndex(p => p.ProductId == product.ProductId);
        if (idx < 0) throw new KeyNotFoundException("Product not found");
        _products[idx] = product;
        Persist();
    }

    public void Delete(int id)
    {
        var p = _products.FirstOrDefault(p => p.ProductId == id) ?? throw new KeyNotFoundException("Product not found");
        _products.Remove(p);
        Persist();
    }

    public List<Product> Search(string? keyword)
    {
        keyword = (keyword ?? string.Empty).Trim();
        if (keyword.Length == 0) return GetAll();
        return _products
            .Where(p => p.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .OrderBy(p => p.ProductName)
            .ToList();
    }

    private void Persist()
    {
        _data.Products = _products;
        DataLoader.SaveToJson(_data);
    }
}
