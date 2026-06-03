using _0078_ThanHuynhChucAnh_KT.Models;
using _0078_ThanHuynhChucAnh_KT.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Threading.Tasks;

namespace _0078_ThanHuynhChucAnh_KT.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICourseRepository _repo;
        private const int PageSize = 5;

        public HomeController(ICourseRepository repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            if (page < 1) page = 1;

            var courses = await _repo.GetPagedCoursesAsync(page, PageSize);
            var total = await _repo.GetTotalCountAsync();
            var totalPages = (int)System.Math.Ceiling(total / (double)PageSize);

            var model = new CoursesListViewModel
            {
                Courses = courses,
                CurrentPage = page,
                TotalPages = totalPages
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
