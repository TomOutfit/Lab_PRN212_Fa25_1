using BusinessObjects.Models;

namespace Services.Interfaces;

public interface IProductService
{
    List<Product> GetAll();
    Product? GetById(int id);
    void Create(Product product);
    void Update(Product product);
    void Delete(int id);
    List<Product> Search(string? keyword);
}
