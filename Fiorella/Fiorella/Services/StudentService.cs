using Fiorella.Data;
using Fiorella.Models;
using Fiorella.Services.İnterfaces;
using Fiorella.ViewModels.Student;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Fiorella.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateAsync(StudentCreateVM model)
        {
            await _context.AddAsync(new Student
            {
                Name = model.Name,
                Surname = model.Surname,
                Adress = model.Adress,
                Age = model.Age,
                Email = model.Email,
                Phone = model.Phone,
                Grade = model.Grade,
                Group = model.Group,
                Faculty = model.Faculty
            });
            await _context.SaveChangesAsync();
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<StudentVM>> GetAllAdminAsync()
        {
            var students = await _context.Students.Select(s => new StudentVM
            {
                Id = s.Id,
                Name = s.Name,
                Surname = s.Surname,
                Age = s.Age,
                Email = s.Email


            }).ToListAsync();

            return students;
        }

        public Task<IEnumerable<StudentUIVM>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<StudentDetailVM> GetById(int id)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            return new StudentDetailVM
            {
                Id = student.Id,
                Name = student.Name,
                Surname = student.Surname,
                Age = student.Age,
                Email = student.Email,
                Adress = student.Adress,
                Grade = student.Grade,
                Group = student.Group,
                Faculty = student.Faculty,
                Phone = student.Phone
            };
        }

        public Task UpdateAsync(int id, StudentUpdateVM model)
        {
            throw new NotImplementedException();
        }
    }
}
