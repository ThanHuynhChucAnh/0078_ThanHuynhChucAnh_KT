using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _0078_ThanHuynhChucAnh_KT.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên học phần không được để trống")]
        [StringLength(250, ErrorMessage = "Tên học phần không quá 250 ký tự")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Vui lòng lòng cung cấp đường dẫn ảnh minh họa")]
        public string Image { get; set; }

        [Required(ErrorMessage = "Số tín chỉ không được để trống")]
        [Range(1, 10, ErrorMessage = "Số tín chỉ phải từ 1 đến 10")]
        public int Credits { get; set; }

        [Required(ErrorMessage = "Tên giảng viên không được để trống")]
        [StringLength(100, ErrorMessage = "Tên giảng viên không quá 100 ký tự")]
        public string Lecturer { get; set; }

        // Khóa ngoại liên kết tới bảng Category
        [Required]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
    }
}