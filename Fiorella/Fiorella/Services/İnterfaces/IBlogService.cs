using Fiorella.Models;

namespace Fiorella.Services.İnterfaces
{
    public interface IBlogService
    {
        public Task<IEnumerable<Blog>> GetAllAsync();
        Task<Blog> GetById(int id);
    }
}
