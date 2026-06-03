using System.ComponentModel.DataAnnotations;

namespace _0078_ThanHuynhChucAnh_KT.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(50, ErrorMessage = "Tên danh mục không quá 50 ký tự")]
        public string Name { get; set; }

        // Quan hệ 1-nhiều: Một danh mục có nhiều khóa học
        public List<Course>? Courses { get; set; }
    }
}