using Fiorella.Data;
using Fiorella.Services.İnterfaces;
using Microsoft.AspNetCore.Mvc;

namespace Fiorella.Controllers
{
    public class BlogController : Controller
    {
        private readonly IBlogService _blogService;
        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        public async Task<IActionResult> Index()
        {
            var blogs = await _blogService.GetAllAsync();
            return View(blogs);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var blog = await _blogService.GetById(id);
            return View(blog);
        }
    }
}
