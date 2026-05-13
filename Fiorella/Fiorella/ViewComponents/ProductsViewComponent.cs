using Fiorella.Services.İnterfaces;
using Microsoft.AspNetCore.Mvc;

namespace Fiorella.ViewComponents
{
    public class ProductsViewComponent:ViewComponent
    {

        private readonly ICategoryService _categoryService;

        public ProductsViewComponent(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _categoryService.GetAllAsync();

            return View(categories);
        }
    }
}
