using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Booktopia.Data;
using Booktopia.Models;
using System.Linq;
using Booktopia.Models.Entities;

namespace Booktopia.Controllers
{
    [Authorize]
    [AutoValidateAntiforgeryToken]
    public class BookController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? searchQuery, ReadingStatus? status)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
            {
                return Unauthorized();
            }

            var books = _context.Books.Where(book => book.UserId == userId);

            if (!string.IsNullOrEmpty(searchQuery))
            {
                books = books.Where(b => b.Title.Contains(searchQuery) ||
                                         b.Author.Contains(searchQuery) ||
                                         b.Genre.Contains(searchQuery));
            }

            if (status.HasValue)
            {
                books = books.Where(book => book.Status == status.Value);
            }

            return View(books.ToList());
        }


        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(BookFormModel book)
        {
            if (!ModelState.IsValid)
            {
                return View(book);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
            {
                return Unauthorized();
            }

            _context.Books.Add(new Book
            {
                Title = book.Title,
                Author = book.Author,
                Genre = book.Genre,
                Status = book.Status,
                UserId = userId
            });
            _context.SaveChanges();
            return RedirectToAction("Index");
        }




        public IActionResult Update(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
            {
                return Unauthorized();
            }

            var book = _context.Books.FirstOrDefault(book => book.Id == id && book.UserId == userId);
            if (book == null)
            {
                return NotFound();
            }
            return View(new BookFormModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Genre = book.Genre,
                Status = book.Status
            });
        }

        [HttpPost]
        public IActionResult Update(BookFormModel book)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId is null)
                {
                    return Unauthorized();
                }

                var existingBook = _context.Books.FirstOrDefault(existingBook =>
                    existingBook.Id == book.Id && existingBook.UserId == userId);
                if (existingBook != null)
                {
                    existingBook.Title = book.Title;
                    existingBook.Author = book.Author;
                    existingBook.Genre = book.Genre;
                    existingBook.Status = book.Status;
                    _context.SaveChanges();
                }

                return existingBook is null ? NotFound() : RedirectToAction("Index");
            }
            return View(book);
        }



        [HttpPost]
        public IActionResult Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
            {
                return Unauthorized();
            }

            var book = _context.Books.FirstOrDefault(book => book.Id == id && book.UserId == userId);
            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}

