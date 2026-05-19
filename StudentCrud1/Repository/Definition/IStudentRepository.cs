using StudentCrud1.Entity;

namespace StudentCrud1.Repository.Definition
{
    public interface IStudentRepository
    {

        Task<List<Student>> GetAll();
        Task<Student> GetById(int id);
        Task<Student> Add(Student student);
        Task<Student> Update(Student student);
        Task<bool> Delete(int id);
        Task<bool> SaveAndChangesAsync();
    }
}
