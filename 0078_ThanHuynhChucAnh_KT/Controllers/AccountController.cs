using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using _0078_ThanHuynhChucAnh_KT.Models;

namespace _0078_ThanHuynhChucAnh_KT.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        // Tiêm (Inject) dịch vụ quản lý User và Đăng nhập của Identity vào hệ thống
        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // 1. Giao diện Đăng ký (GET)
        [HttpGet]
        public IActionResult Register()
        {
            // return an empty model so the strongly-typed view has a non-null model
            return View(new RegisterViewModel());
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ReturnUrl"] = returnUrl;
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            ModelState.AddModelError(string.Empty, "Đăng nhập thất bại. Kiểm tra tên tài khoản hoặc mật khẩu.");
            return View(model);
        }

        // 2. Xử lý logic khi người dùng nhấn nút Đăng ký (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Khởi tạo đối tượng từ ApplicationUser tùy biến của bạn
                var user = new IdentityUser
                {
                    UserName = model.Username,
                    Email = model.Email
                };

                // Lưu tài khoản mới và tự động mã hóa mật khẩu vào bảng AspNetUsers
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // YÊU CẦU ĐỀ BÀI: Tự động gán quyền mặc định "STUDENT" cho tài khoản vừa tạo
                    await _userManager.AddToRoleAsync(user, "STUDENT");

                    // Đăng nhập luôn vào hệ thống ngay sau khi đăng ký thành công
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    // Điều hướng chuyển người dùng về trang danh sách học phần chính
                    return RedirectToAction("Index", "Course");
                }

                // Nếu mật khẩu quá yếu hoặc trùng Username, add lỗi hiển thị ra màn hình công khai
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }
    }
}