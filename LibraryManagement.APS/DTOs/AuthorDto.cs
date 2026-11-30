
using LibraryManagement.API.DTOs;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.APS.DTOs
{
    public class AuthorDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string Biography { get; set; } = string.Empty;

        public ICollection<BookDto> Books { get; set; } = new List<BookDto>();
    }
}
