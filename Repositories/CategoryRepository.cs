using BusinessObjects.Models;
using DataAccessLayer.DAO;
using Repositories.Interfaces;

namespace Repositories;

public class CategoryRepository : ICategoryRepository
{
    public List<Category> GetAll() => CategoryDAO.Instance.GetAll();
    public Category? GetById(int id) => CategoryDAO.Instance.GetById(id);
}
