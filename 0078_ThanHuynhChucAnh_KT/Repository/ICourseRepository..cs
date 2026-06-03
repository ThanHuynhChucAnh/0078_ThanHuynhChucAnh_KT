using _0078_ThanHuynhChucAnh_KT.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace _0078_ThanHuynhChucAnh_KT.Repositories
{
    public interface ICourseRepository
    {
        Task AddAsync(Course course);
        Task UpdateAsync(Course course);
        Task DeleteAsync(int id);
        Task<IEnumerable<Course>> GetAllAsync();
        Task<IEnumerable<Course>> GetPagedCoursesAsync(int page, int pageSize);
        Task<Course?> GetByIdAsync(int id);
        Task<int> GetTotalCountAsync();
    }
}