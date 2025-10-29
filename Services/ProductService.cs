using BusinessObjects.Models;
using Repositories;
using Repositories.Interfaces;
using Services.Interfaces;

namespace Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    private readonly ICategoryRepository _categoryRepo;

    public ProductService() : this(new ProductRepository(), new CategoryRepository()) {}
    public ProductService(IProductRepository repo, ICategoryRepository categoryRepo)
    {
        _repo = repo;
        _categoryRepo = categoryRepo;
    }

    public List<Product> GetAll()
    {
        var products = _repo.GetAll();
        // attach category for convenience in UI binding
        foreach (var p in products)
            p.Category = _categoryRepo.GetById(p.CategoryId);
        return products;
    }

    public Product? GetById(int id)
    {
        var p = _repo.GetById(id);
        if (p != null) p.Category = _categoryRepo.GetById(p.CategoryId);
        return p;
    }

    public void Create(Product product)
    {
        Validate(product, isCreate:true);
        _repo.Add(product);
    }

    public void Update(Product product)
    {
        Validate(product, isCreate:false);
        _repo.Update(product);
    }

    public void Delete(int id) => _repo.Delete(id);

    public List<Product> Search(string? keyword)
    {
        var results = _repo.Search(keyword);
        foreach (var p in results)
            p.Category = _categoryRepo.GetById(p.CategoryId);
        return results;
    }

    private void Validate(Product p, bool isCreate)
    {
        if (p.ProductId <= 0) throw new ArgumentException("ProductId must be > 0");
        if (string.IsNullOrWhiteSpace(p.ProductName)) throw new ArgumentException("ProductName is required");
        if (p.Price < 0) throw new ArgumentException("Price must be >= 0");
        if (p.UnitsInStock < 0) throw new ArgumentException("UnitsInStock must be >= 0");
        if (_categoryRepo.GetById(p.CategoryId) is null) throw new ArgumentException("Category does not exist");
        if (isCreate && _repo.GetById(p.ProductId) is not null)
            throw new ArgumentException("ProductId already exists");
    }
}
