using Microsoft.EntityFrameworkCore;
using StudentCrud1.Data;
using StudentCrud1.Entity;
using StudentCrud1.Repository.Definition;

namespace StudentCrud1.Repository.Implementation
{
    public class StudentRepository : IStudentRepository

    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Student> Add(Student student)
        {
            var entity = await _context.Students.AddAsync(student);
            await SaveAndChangesAsync();
            return entity.Entity;
        }

        public async Task<bool> Delete(int id)
        {
            var obj = await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
            _context.Students.Remove(obj);
            return await SaveAndChangesAsync();
        }

        public async Task<List<Student>> GetAll()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student> GetById(int id)
        {
            return await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> SaveAndChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Student> Update(Student student)
        {
            var existing = await _context.Students.FirstOrDefaultAsync(x => x.Id == student.Id);

            if (existing != null)
                return null;

            existing.Name = student.Name;
            existing.Age = student.Age;
            existing.Course = student.Course;

            await SaveAndChangesAsync();
            return existing;
        }
    }
}
