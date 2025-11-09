using Castle.Core.Logging;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly List<CategoryDTO> _categories = new()
    {
        new CategoryDTO { Name = "Electronics", NameFa = "الکترونیک", Description = "Devices and gadgets", ParentCategoryId = null, CreateAt = DateTime.Now, UpdateAt = DateTime.Now },
        new CategoryDTO { Name = "Clothing", NameFa = "پوشاک", Description = "Men and women apparel", ParentCategoryId = null, CreateAt = DateTime.Now, UpdateAt = DateTime.Now },
        new CategoryDTO { Name = "Mobile Phones", NameFa = "تلفن همراه", Description = "Smartphones and accessories", ParentCategoryId = "1", CreateAt = DateTime.Now, UpdateAt = DateTime.Now },
        new CategoryDTO { Name = "Home Appliances", NameFa = "لوازم خانگی", Description = "Appliances and kitchen equipment", ParentCategoryId = null, CreateAt = DateTime.Now, UpdateAt = DateTime.Now }
    };
    public Task AddAsync(CreateNewCategoryInput input, CancellationToken ct)
    {
     if (input == null) throw new EmptyOrNullException(nameof(input));

        var newCategory = new CategoryDTO
        {
            Name = input.Name,
            NameFa = input.NameFa,
            Description = input.Description,
            ParentCategoryId = input.ParentCategoryId,
            CreateAt = input.CreateAt,
            UpdateAt = input.UpdateAt,
        };
        _categories.Add(newCategory);

        return Task.CompletedTask;
    }

    public Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        if (id <= 0) throw new EmptyOrNullException(nameof(id));

        var category  = _categories.FirstOrDefault(c=> c.Id == id);
        if (category == null) throw new DeleteConflictException(nameof(category),id);

        _categories.Remove(category);

        return Task.FromResult(1);
    }

    public IQueryable<CategoryDTO> GetAll()
    {
        return _categories.AsQueryable();
    }

    public IQueryable<CategoryDTO> GetById(int id)
    {
        if (id <= 0)
            throw new EmptyOrNullException(nameof(id));

        var category = _categories
            .Where(c => c.Id == id)
            .AsQueryable();

        return category;
    }

    public Task<int> UpdateAsync(UpdateCategoryInput input, CancellationToken ct)
    {
        if (input == null)
            throw new ArgumentNullException(nameof(input));

        var category = _categories.FirstOrDefault(c=> c.Id == input.CategoryId);
        if (category == null) throw new DeleteConflictException(nameof(category),  input.CategoryId);

        category.Name = input.Name;
        category.NameFa = input.NameFa;
        category.Description = input.Description;
        category.ParentCategoryId = input.ParentCategoryId;
        category.UpdateAt = DateTime.Now;

        return Task.FromResult(category.Id);
    }
}
