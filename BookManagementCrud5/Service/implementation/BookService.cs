using BookManagementCrud5.Entity;
using BookManagementCrud5.Repository.Definition;
using BookManagementCrud5.Service.Defintion;

namespace BookManagementAPI.Service.Implementation
{
    public class BookService : IBookService
    {
        private readonly IRepository<Book>_repository;

        public BookService(IRepository<Book> repository)
        {
            _repository = repository;
        }


        public async Task<List<Book>>GetAll 
            (int page = 1, int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
            {
                throw new ArgumentException ("Invalid page data");
            }

            return await _repository.GetAllAsync(page, pageSize);
        }


        public async Task<List<Book>> GetBooksSortedByPrice()
        {
            var books = await _repository .GetAllAsync();

            return books.OrderBy(x => x.Price).ToList();
        }


        public async Task<Book> GetById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException ("Invalid Id");
            }

            return await _repository.GetById(id);
        }

        public async Task<Book>Add(Book book)
        {
            if (book == null)
            {
                throw new ArgumentNullException(nameof(book));
            }

            if (string.IsNullOrWhiteSpace (book.Title))
            {
                throw new ArgumentException ("Title is required");
            }

            if (book.Price <= 0)
            {
                throw new ArgumentException("Price must be greater than 0");
            }

            return await _repository.Add(book);
        }


        public async Task<Book> Update(Book book)
        {
            if (book == null || book.Id <= 0)
            {
                throw new ArgumentException ("Invalid Book");
            }

            if (string.IsNullOrWhiteSpace (book.Title))
            {
                throw new ArgumentException ("Title is required");
            }

            if (book.Price <= 0)
            {
                throw new ArgumentException("Price must be greater than 0");
            }

            return await _repository.Update(book);
        }


        public async Task<bool> Delete(Book book)
        {
            if (book == null)
            {
                throw new ArgumentNullException (nameof(book));
            }

            return await _repository.Delete(book);
        }
    }
}
