using _0078_ThanHuynhChucAnh_KT.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace _0078_ThanHuynhChucAnh_KT.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Đã sửa thành AddAsync khớp với Interface
        public async Task AddAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
        }

        // Đã sửa thành DeleteAsync khớp với Interface
        public async Task DeleteAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _context.Courses.Include(c => c.Category).ToListAsync();
        }

        public async Task<IEnumerable<Course>> GetPagedCoursesAsync(int page, int pageSize)
        {
            return await _context.Courses.Include(c => c.Category)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.Courses.Include(c => c.Category).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Courses.CountAsync();
        }

        // Đã sửa thành UpdateAsync khớp với Interface
        public async Task UpdateAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }
    }
}