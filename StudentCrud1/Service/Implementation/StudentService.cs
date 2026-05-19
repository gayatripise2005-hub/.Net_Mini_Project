using StudentCrud1.Entity;
using StudentCrud1.Repository.Definition;
using StudentCrud1.Service.Definition;

namespace StudentCrud1.Service.Implementation
{
    public class StudentService: IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<Student> Add(Student student)
        {
            return await _repository.Add(student);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }

        public async Task<List<Student>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<Student> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<Student> Update(Student student)
        {
            return await _repository.Update(student);
        }
    }

}
