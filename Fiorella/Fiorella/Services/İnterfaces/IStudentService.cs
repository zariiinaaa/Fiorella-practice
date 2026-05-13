using Fiorella.Models;
using Fiorella.ViewModels.Student;

namespace Fiorella.Services.İnterfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentUIVM>> GetAllAsync();
        Task<IEnumerable<StudentVM>> GetAllAdminAsync();

        Task<StudentDetailVM> GetById(int id);

        Task CreateAsync(StudentCreateVM model);

        Task UpdateAsync(int id, StudentUpdateVM model);

        Task DeleteAsync(int id);


    }
}
