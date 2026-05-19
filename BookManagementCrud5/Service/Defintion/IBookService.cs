using BookManagementCrud5.Entity;

namespace BookManagementCrud5.Service.Defintion
{
    public interface IBookService
    {
        Task<List<Book>> GetAll( int page = 1, int pageSize = 10);

        Task<List<Book>> GetBooksSortedByPrice();

        Task<Book> GetById(int id);

        Task<Book> Add(Book book);

        Task<Book> Update(Book book);

        Task<bool> Delete(Book book);
    }
}
