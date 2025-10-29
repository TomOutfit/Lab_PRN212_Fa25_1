using BusinessObjects.Models;

namespace Services.Interfaces;

public interface ICategoryService
{
    List<Category> GetAll();
    Category? GetById(int id);
}
