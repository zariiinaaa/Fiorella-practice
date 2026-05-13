using Microsoft.AspNetCore.Mvc;

namespace Fiorella.ViewComponents
{
    public class InstagramViewComponent:ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
