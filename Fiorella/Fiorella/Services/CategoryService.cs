using Fiorella.Data;
using Fiorella.Models;
using Fiorella.Services.İnterfaces;
using Fiorella.ViewModels.Category;
using Microsoft.EntityFrameworkCore;

namespace Fiorella.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CategoryCreateVM category)
        {
            await _context.Categories.AddAsync(new Category
            {
                Name = category.Name
            });
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
            _context.Remove(data);
            _context.SaveChangesAsync();
        }

        public Task<IEnumerable<CategoryVM>> GetAllAdminAsync()
        {
            var categories = await _context.Categories.Include(p => p.Products).Select(c => new CategoryVM
            {
                Id = c.Id,
                Name = c.Name
            }).ToListAsync();

            return categories;
        }

        public async Task<IEnumerable<CategoryUIVM>> GetAllAsync()
        {
            var categories = await _context.Categories.Include(p => p.Products).Select(c => new CategoryUIVM
            {
                Id = c.Id,
                Name = c.Name
            }).ToListAsync();

            return categories;
        }

        public Task<CategoryDetailVM> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(int id, CategoryUpdateVM model)
        {
            throw new NotImplementedException();
        }
    }
}
