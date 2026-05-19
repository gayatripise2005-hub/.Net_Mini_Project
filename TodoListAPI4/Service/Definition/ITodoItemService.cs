using TodoListAPI4.Entity;

namespace TodoListAPI4.Service.Definition
{
    public interface ITodoItemService
    {
        Task<List<TodoItem>> GetAll( int page = 1,
            int pageSize = 10);

        Task<TodoItem> GetById(int id);

        Task<TodoItem> Add(TodoItem todo);

        Task<TodoItem> Update(TodoItem todo);

        Task<bool> Delete(TodoItem todoItem);
    }
}
