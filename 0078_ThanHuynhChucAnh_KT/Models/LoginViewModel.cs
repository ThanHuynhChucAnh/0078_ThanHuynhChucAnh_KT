using System.ComponentModel.DataAnnotations;

namespace _0078_ThanHuynhChucAnh_KT.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vui lòng điền tên tài khoản")]
        [Display(Name = "Tên tài khoản")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }

        [Display(Name = "Ghi nhớ đăng nhập")]
        public bool RememberMe { get; set; }
    }
}
