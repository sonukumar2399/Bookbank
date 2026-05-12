using DataAccessLayer.IRepo;
using Microsoft.AspNetCore.Mvc;

namespace Bookbank.Controllers
{
    public class BookController : Controller
    {
        public readonly IRepository _repo;
        public BookController(IRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> ViewAllBooks()
        {
            var res = await _repo.ViewAllBooks();
            return View(res);
        }
        [HttpGet]
        public async Task<IActionResult> AddBook()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddBook(DataAccessLayer.Models.BookDetail book)
        {
            var res = new DataAccessLayer.Models.BookDetail
            {
                BookName = book.BookName,
                Genre = book.Genre,
                AvailabilityStatus = book.AvailabilityStatus
            };
            var result = await _repo.AddBook(res);
            if (result)
            {
                return RedirectToAction("ViewAllBooks");
            }
            return View(book);
        }
        [HttpGet]
        public async Task<IActionResult> RemoveBook(int BookId)
        {
            var res = await _repo.ViewBookById(BookId);
            return View(res);
        }
        [HttpPost, ActionName("RemoveBook")]
        public async Task<IActionResult> RemoveBookConfirm(int Id)
        {
            await _repo.RemoveBook(Id);
            return RedirectToAction("ViewAllBooks");
        }
    }
}
