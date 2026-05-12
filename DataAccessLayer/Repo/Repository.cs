using DataAccessLayer.IRepo;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repo
{
    public class Repository : IRepository
    {
        public readonly BookDbContext _db;
        public Repository(BookDbContext db)
        {
            _db = db;
        }
        public async Task<bool> AddBook(BookDetail book)
        {
            try
            {
                await _db.BookDetail.AddAsync(book);
                await _db.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }
        public async Task<List<BookDetail>> ViewAllBooks()
        {
            var res = await (from b in _db.BookDetail select b).ToListAsync();
            return res;
        }

        public async Task<bool> RemoveBook(int BookId)
        {
            try
            {
                //var res = await _db.BookDetail.FindAsync(BookId);
                var res = await (from b in _db.BookDetail select b).FirstOrDefaultAsync(x => x.Id == BookId);

                _db.BookDetail.Remove(res);
                await _db.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<BookDetail> ViewBookById(int id)
        {
            //var res = await (from b in _db.BookDetail select b).Where(x => x.Id == id).AsNoTracking().FirstOrDefaultAsync();
            var res = await (from b in _db.BookDetail select b).FirstOrDefaultAsync(x => x.Id == id);
            return res;
        }
    }
}
