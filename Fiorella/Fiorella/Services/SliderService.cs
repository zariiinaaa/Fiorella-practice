using Fiorella.Data;
using Fiorella.Models;
using Fiorella.Services.İnterfaces;
using Microsoft.EntityFrameworkCore;

namespace Fiorella.Services
{
    public class SliderService : ISliderService
    {
        private readonly AppDbContext _context;
        public SliderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Slider>> GetAllAsync()
        {
            return await _context.Sliders.ToListAsync();
        }
    }
}
