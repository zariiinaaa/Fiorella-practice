using Fiorella.Data;
using Fiorella.Models;
using Fiorella.Services.İnterfaces;
using Microsoft.EntityFrameworkCore;

namespace Fiorella.Services
{
    public class SliderİnfoService : ISliderİnfoService
    {
        private readonly AppDbContext _context;

        public SliderİnfoService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<SliderInfo> GetAllAsync()
        {
            return await _context.SliderInfos.FirstOrDefaultAsync();
        }
    }
}
