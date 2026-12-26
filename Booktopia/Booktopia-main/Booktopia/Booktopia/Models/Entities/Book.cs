using System.ComponentModel.DataAnnotations;

namespace Booktopia.Models.Entities
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required.")]
        public string Author { get; set; }  // Change from AuthorId to a string

        [Required(ErrorMessage = "Genre is required.")]
        public string Genre { get; set; }

        public ReadingStatus Status { get; set; } = ReadingStatus.WantToRead;

        [Required]
        public string UserId { get; set; } = string.Empty;

        public Users User { get; set; } = null!;

        public ICollection<BookReadingList> BookReadingLists { get; set; } = new List<BookReadingList>();
    }
}