using Microsoft.AspNetCore.Mvc;

namespace Fiorella.ViewComponents
{
    public class ExpertsViewComponent:ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
