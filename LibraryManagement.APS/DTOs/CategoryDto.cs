using LibraryManagement.API.DTOs;
using LibraryManagement.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.APS.DTOs
{
    public class CategoryDto
    {
        public int Id { get;  set; }

        [Required]
        [StringLength(100)]
        public string Name { get;  set; } = string.Empty;

        public string Description { get;  set; } = string.Empty;

        public ICollection<BookDto> Books { get;  set; } = new HashSet<BookDto>();

    }
}
