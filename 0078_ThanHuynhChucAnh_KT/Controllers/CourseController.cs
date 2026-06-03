using Microsoft.AspNetCore.Mvc;
using _0078_ThanHuynhChucAnh_KT.Models;
using _0078_ThanHuynhChucAnh_KT.Repositories;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace _0078_ThanHuynhChucAnh_KT.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseRepository _repo;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CourseController(ICourseRepository repo, ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _repo = repo;
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index(string? searchString)
        {
            var courses = await _repo.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                // filter by course name, case-insensitive
                courses = courses.Where(c => !string.IsNullOrEmpty(c.Name) &&
                    c.Name.IndexOf(searchString, System.StringComparison.OrdinalIgnoreCase) >= 0);
                ViewBag.SearchString = searchString;
            }

            return View(courses);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.CategoryList = new SelectList(ViewBag.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course, IFormFile imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }
                course.Image = "/images/" + uniqueFileName;
            }
            else
            {
                course.Image = "/images/default.jpg";
            }

            ModelState.Remove("Image");

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories.ToList();
                ViewBag.CategoryList = new SelectList(ViewBag.Categories, "Id", "Name");
                return View(course);
            }

            await _repo.AddAsync(course);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var course = await _repo.GetByIdAsync(id);
            if (course == null) return NotFound();
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.CategoryList = new SelectList(ViewBag.Categories, "Id", "Name");
            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course, IFormFile imageFile)
        {
            if (id != course.Id) return BadRequest();

            if (imageFile != null && imageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }

                if (!string.IsNullOrEmpty(course.Image) && !course.Image.Contains("default.jpg"))
                {
                    string oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, course.Image.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                course.Image = "/images/" + uniqueFileName;
            }

            ModelState.Remove("Image");
            ModelState.Remove("Category");
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories.ToList();
                ViewBag.CategoryList = new SelectList(ViewBag.Categories, "Id", "Name", course.CategoryId);
                return View(course);
            }

            try
            {
                await _repo.UpdateAsync(course);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Không thể lưu thay đổi. Lỗi: " + ex.Message);
                ViewBag.Categories = _context.Categories.ToList();
                ViewBag.CategoryList = new SelectList(ViewBag.Categories, "Id", "Name", course.CategoryId);
                return View(course);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var course = await _repo.GetByIdAsync(id);
            if (course == null) return NotFound();
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.CategoryList = new SelectList(ViewBag.Categories, "Id", "Name");
            return View(course);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}