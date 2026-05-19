//namespace TodoListAPI4.Service.Implementation
//{
//    public class TodoItemService
//    {
//    }
//}



using TodoListAPI4.Entity;
using TodoListAPI4.Repository.Definition;
using TodoListAPI4.Service.Definition;

namespace TodoListAPI4.Service.Implementation
{
    public class TodoItemService : ITodoItemService
    {
        private readonly IRepository<TodoItem> _repository;

        public TodoItemService(IRepository<TodoItem> repository)
        {
            _repository = repository;
        }

     
        public async Task<List<TodoItem>> GetAll
            (int page = 1,int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
            {
                throw new ArgumentException("Invalid page data");
            }

            return await _repository.GetAllAsync(page, pageSize);
        }


        public async Task<TodoItem> GetById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid Id");
            }

            return await _repository.GetById(id);
        }

  
        public async Task<TodoItem> Add(TodoItem todo)
        {
            if (todo == null)
            {
                throw new ArgumentNullException(nameof(todo));
            }

            if (string.IsNullOrWhiteSpace(todo.Title))
            {
                throw new ArgumentException ("Title is required");
            }

            return await _repository.Add(todo);
        }


        public async Task<TodoItem> Update(TodoItem todo)
        {
            if (todo == null || todo.Id <= 0)
            {
                throw new ArgumentException("Invalid Todo");
            }

            return await _repository.Update(todo);
        }


        public async Task<bool> Delete(TodoItem todoItem)
        {
            if (todoItem == null)
            {
                throw new ArgumentNullException(nameof(todoItem));
            }

            return await _repository.Delete(todoItem);
        }
    }
}