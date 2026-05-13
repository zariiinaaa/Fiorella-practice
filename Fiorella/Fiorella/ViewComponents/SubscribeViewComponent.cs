using Microsoft.AspNetCore.Mvc;

namespace Fiorella.ViewComponents
{
    public class SubscribeViewComponent:ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
