using System.Collections.Generic;

namespace _0078_ThanHuynhChucAnh_KT.Models
{
    public class CoursesListViewModel
    {
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
