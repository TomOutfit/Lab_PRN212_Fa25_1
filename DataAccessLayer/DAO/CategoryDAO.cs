using BusinessObjects.Models;
using DataAccessLayer.Utilities;

namespace DataAccessLayer.DAO;

public sealed class CategoryDAO
{
    private static readonly Lazy<CategoryDAO> _instance = new(() => new CategoryDAO());
    public static CategoryDAO Instance => _instance.Value;

    private readonly List<Category> _categories = new();
    private JsonRoot _data = new();

    private CategoryDAO()
    {
        _data = DataLoader.LoadFromJson();
        if (_data.Categories != null)
        {
            _categories.AddRange(_data.Categories);
        }
    }

    public List<Category> GetAll() => _categories
        .OrderBy(c => c.CategoryName)
        .ToList();

    public Category? GetById(int id) => _categories.FirstOrDefault(c => c.CategoryId == id);

    private void Persist()
    {
        _data.Categories = _categories;
        DataLoader.SaveToJson(_data);
    }
}
