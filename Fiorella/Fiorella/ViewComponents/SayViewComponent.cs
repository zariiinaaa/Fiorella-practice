using Microsoft.AspNetCore.Mvc;

namespace Fiorella.ViewComponents
{
    public class SayViewComponent:ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
