using Fiorella.Models;
using Fiorella.ViewModels.Category;

namespace Fiorella.Services.İnterfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryUIVM>> GetAllAsync();
        Task<IEnumerable<CategoryVM>> GetAllAdminAsync();
        Task CreateAsync(CategoryCreateVM category);

        Task DeleteAsync(int id);

        Task UpdateAsync(int id, CategoryUpdateVM model);

        Task<CategoryDetailVM> GetByIdAsync(int id);


    }
}
