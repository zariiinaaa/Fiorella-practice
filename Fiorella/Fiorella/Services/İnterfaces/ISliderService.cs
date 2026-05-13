using Fiorella.Models;

namespace Fiorella.Services.İnterfaces
{
    public interface ISliderService
    {
        public Task<IEnumerable<Slider>>GetAllAsync();
    }
}
