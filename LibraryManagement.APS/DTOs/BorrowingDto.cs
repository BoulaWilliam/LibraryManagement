
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.API.DTOs
{
    public class BorrowingDto
    {
        public int Id { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int BookId { get; set; }

        public string? BookTitle { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public DateTime? BorrowDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public string? AuthorName { get; set; }
    }
}
