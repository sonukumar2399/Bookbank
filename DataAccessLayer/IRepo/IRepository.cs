using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.IRepo
{
    public interface IRepository
    {
        Task<bool> AddBook(BookDetail book);
        Task<List<BookDetail>> ViewAllBooks();
        Task<bool> RemoveBook(int BookId);
        Task<BookDetail> ViewBookById(int id);
    }
}
