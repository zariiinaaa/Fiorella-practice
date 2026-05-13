using Fiorella.Models;
using Fiorella.Services.İnterfaces;
using Microsoft.AspNetCore.Mvc;

namespace Fiorella.ViewComponents
{
    public class SliderViewComponent:ViewComponent
    {
        private readonly ISliderService _sliderService;
        private readonly ISliderİnfoService _sliderInfoService;

        public SliderViewComponent(ISliderService sliderService, ISliderİnfoService sliderİnfoService)
        {
            _sliderInfoService = sliderİnfoService;
            _sliderService = sliderService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sliderInfo = await _sliderInfoService.GetAllAsync();
            var sliders = await _sliderService.GetAllAsync();

            SliderVMVC model = new()
            {
                SliderInfo = sliderInfo,
                Sliders=sliders
            };

            return View(model);
        }
    }

    public class SliderVMVC
    {
        public SliderInfo SliderInfo { get; set; }
        public IEnumerable<Slider> Sliders { get; set; }
    }
}
