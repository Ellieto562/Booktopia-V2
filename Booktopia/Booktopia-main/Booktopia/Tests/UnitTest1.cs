using Booktopia.Controllers;
using Booktopia.Data;
using Booktopia.Models.Entities;
using Booktopia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Tests
{
    public class UnitTest1
    {
        public class BookControllerTests
        {
            private static ApplicationDbContext GetDbContext()
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                    .Options;

                return new ApplicationDbContext(options);
            }

            private static BookController CreateController(ApplicationDbContext context, string userId)
            {
                var identity = new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, userId) },
                    authenticationType: "Test");

                return new BookController(context)
                {
                    ControllerContext = new ControllerContext
                    {
                        HttpContext = new DefaultHttpContext
                        {
                            User = new ClaimsPrincipal(identity)
                        }
                    }
                };
            }

            [Fact]
            public void Add_ValidBook_AssignsCurrentUserAndRedirectsToIndex()
            {
                using var context = GetDbContext();
                context.Users.Add(new Users { Id = "user-1", UserName = "user1" });
                context.SaveChanges();
                var controller = CreateController(context, "user-1");
                var book = new BookFormModel { Title = "Test Book", Author = "Author", Genre = "Fiction" };

                var result = controller.Add(book) as RedirectToActionResult;

                Assert.NotNull(result);
                Assert.Equal("Index", result.ActionName);
                var savedBook = Assert.Single(context.Books);
                Assert.Equal("user-1", savedBook.UserId);
                Assert.Equal("Test Book", savedBook.Title);
                Assert.Equal(ReadingStatus.WantToRead, savedBook.Status);
            }

            [Fact]
            public void Index_ReturnsOnlyCurrentUsersBooks()
            {
                using var context = GetDbContext();
                context.Users.AddRange(
                    new Users { Id = "user-1", UserName = "user1" },
                    new Users { Id = "user-2", UserName = "user2" });
                context.Books.AddRange(
                    new Book { Title = "My Book", Author = "Author", Genre = "Fiction", UserId = "user-1" },
                    new Book { Title = "Other Book", Author = "Author", Genre = "Fiction", UserId = "user-2" });
                context.SaveChanges();
                var controller = CreateController(context, "user-1");

                var result = Assert.IsType<ViewResult>(controller.Index(null, null));
                var books = Assert.IsAssignableFrom<IEnumerable<Book>>(result.Model);

                Assert.Single(books);
                Assert.Equal("My Book", Assert.Single(books).Title);
            }

            [Fact]
            public void Index_StatusFilterReturnsOnlyMatchingBooks()
            {
                using var context = GetDbContext();
                context.Users.Add(new Users { Id = "user-1", UserName = "user1" });
                context.Books.AddRange(
                    new Book
                    {
                        Title = "Wishlist Book",
                        Author = "Author",
                        Genre = "Fiction",
                        UserId = "user-1",
                        Status = ReadingStatus.WantToRead
                    },
                    new Book
                    {
                        Title = "Finished Book",
                        Author = "Author",
                        Genre = "Fiction",
                        UserId = "user-1",
                        Status = ReadingStatus.Read
                    });
                context.SaveChanges();
                var controller = CreateController(context, "user-1");

                var result = Assert.IsType<ViewResult>(
                    controller.Index(searchQuery: null, status: ReadingStatus.WantToRead));
                var books = Assert.IsAssignableFrom<IEnumerable<Book>>(result.Model);

                var book = Assert.Single(books);
                Assert.Equal("Wishlist Book", book.Title);
                Assert.Equal(ReadingStatus.WantToRead, book.Status);
            }

            [Fact]
            public void Delete_OtherUsersBook_ReturnsNotFoundAndKeepsBook()
            {
                using var context = GetDbContext();
                context.Users.AddRange(
                    new Users { Id = "user-1", UserName = "user1" },
                    new Users { Id = "user-2", UserName = "user2" });
                var book = new Book
                {
                    Title = "Other Book",
                    Author = "Author",
                    Genre = "Fiction",
                    UserId = "user-2"
                };
                context.Books.Add(book);
                context.SaveChanges();
                var controller = CreateController(context, "user-1");

                var result = controller.Delete(book.Id);

                Assert.IsType<NotFoundResult>(result);
                Assert.Single(context.Books);
            }

            [Fact]
            public void Update_ChangesReadingStatus()
            {
                using var context = GetDbContext();
                context.Users.Add(new Users { Id = "user-1", UserName = "user1" });
                var book = new Book
                {
                    Title = "Test Book",
                    Author = "Author",
                    Genre = "Fiction",
                    UserId = "user-1",
                    Status = ReadingStatus.WantToRead
                };
                context.Books.Add(book);
                context.SaveChanges();
                var controller = CreateController(context, "user-1");

                var result = controller.Update(new BookFormModel
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    Genre = book.Genre,
                    Status = ReadingStatus.Read
                });

                Assert.IsType<RedirectToActionResult>(result);
                Assert.Equal(ReadingStatus.Read, context.Books.Single().Status);
            }
        }

        public class ReadingListControllerTests
        {
            private static ApplicationDbContext GetDbContext()
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                    .Options;

                return new ApplicationDbContext(options);
            }

            private static ReadingListController CreateController(ApplicationDbContext context, string userId)
            {
                var identity = new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, userId) },
                    authenticationType: "Test");

                return new ReadingListController(context)
                {
                    ControllerContext = new ControllerContext
                    {
                        HttpContext = new DefaultHttpContext
                        {
                            User = new ClaimsPrincipal(identity)
                        }
                    }
                };
            }

            [Fact]
            public void Create_ValidReadingList_ShouldRedirectToIndex()
            {
                using var context = GetDbContext();
                context.Users.Add(new Users { Id = "user-1", UserName = "user1" });
                context.SaveChanges();
                var controller = CreateController(context, "user-1");

                var result = controller.Create("My List") as RedirectToActionResult;

                Assert.NotNull(result);
                Assert.Equal("Index", result.ActionName);
                var list = Assert.Single(context.ReadingLists);
                Assert.Equal("My List", list.Name);
                Assert.Equal("user-1", list.UserId);
            }

            [Fact]
            public void Delete_NonExistingReadingList_ShouldReturnNotFound()
            {
                using var context = GetDbContext();
                context.Users.Add(new Users { Id = "user-1", UserName = "user1" });
                context.SaveChanges();
                var controller = CreateController(context, "user-1");

                var result = controller.Delete(999);

                Assert.IsType<NotFoundObjectResult>(result);
            }

            [Fact]
            public void RemoveBook_OwnList_RemovesBookFromList()
            {
                using var context = GetDbContext();
                context.Users.Add(new Users { Id = "user-1", UserName = "user1" });
                var book = new Book
                {
                    Title = "Test Book",
                    Author = "Author",
                    Genre = "Fiction",
                    UserId = "user-1"
                };
                var list = new ReadingList { Name = "My List", UserId = "user-1" };
                context.Books.Add(book);
                context.ReadingLists.Add(list);
                context.SaveChanges();
                context.BookReadingLists.Add(new BookReadingList
                {
                    BookId = book.Id,
                    ReadingListId = list.Id
                });
                context.SaveChanges();
                var controller = CreateController(context, "user-1");

                var result = controller.RemoveBook(list.Id, book.Id);

                Assert.IsType<RedirectToActionResult>(result);
                Assert.Empty(context.BookReadingLists);
            }

            [Fact]
            public void RemoveBook_OtherUsersList_ReturnsNotFoundAndKeepsBook()
            {
                using var context = GetDbContext();
                context.Users.AddRange(
                    new Users { Id = "user-1", UserName = "user1" },
                    new Users { Id = "user-2", UserName = "user2" });
                var book = new Book
                {
                    Title = "Other Book",
                    Author = "Author",
                    Genre = "Fiction",
                    UserId = "user-2"
                };
                var list = new ReadingList { Name = "Other List", UserId = "user-2" };
                context.Books.Add(book);
                context.ReadingLists.Add(list);
                context.SaveChanges();
                context.BookReadingLists.Add(new BookReadingList
                {
                    BookId = book.Id,
                    ReadingListId = list.Id
                });
                context.SaveChanges();
                var controller = CreateController(context, "user-1");

                var result = controller.RemoveBook(list.Id, book.Id);

                Assert.IsType<NotFoundObjectResult>(result);
                Assert.Single(context.BookReadingLists);
            }
        }
    }
}