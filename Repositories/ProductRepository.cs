using BusinessObjects.Models;
using DataAccessLayer.DAO;
using Repositories.Interfaces;

namespace Repositories;

public class ProductRepository : IProductRepository
{
    public List<Product> GetAll() => ProductDAO.Instance.GetAll();
    public Product? GetById(int id) => ProductDAO.Instance.GetById(id);
    public void Add(Product product) => ProductDAO.Instance.Add(product);
    public void Update(Product product) => ProductDAO.Instance.Update(product);
    public void Delete(int id) => ProductDAO.Instance.Delete(id);
    public List<Product> Search(string? keyword) => ProductDAO.Instance.Search(keyword);
}
