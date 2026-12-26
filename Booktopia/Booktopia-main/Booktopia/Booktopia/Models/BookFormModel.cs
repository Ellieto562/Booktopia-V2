using System.ComponentModel.DataAnnotations;
using Booktopia.Models.Entities;

namespace Booktopia.Models
{
    public class BookFormModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required.")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "Genre is required.")]
        public string Genre { get; set; } = string.Empty;

        [EnumDataType(typeof(ReadingStatus))]
        public ReadingStatus Status { get; set; } = ReadingStatus.WantToRead;
    }
}
