using BusinessObjects.Models;
using Repositories;
using Repositories.Interfaces;
using Services.Interfaces;

namespace Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;
    public CategoryService() : this(new CategoryRepository()) {}
    public CategoryService(ICategoryRepository repo) => _repo = repo;

    public List<Category> GetAll() => _repo.GetAll();
    public Category? GetById(int id) => _repo.GetById(id);
}
