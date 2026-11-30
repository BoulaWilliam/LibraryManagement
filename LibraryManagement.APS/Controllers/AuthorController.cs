
using AutoMapper;
using LibraryManagement.APS.DTOs;
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.APS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _authorService;
        private readonly IMapper _mapper;

        public AuthorController(
            IAuthorService authorService,
            IMapper mapper)
        {
            _authorService = authorService;
            _mapper = mapper;
        }

        // POST: api/Author
        [HttpPost]
        public async Task<IActionResult> AddAuthor(AuthorDto authorDto)
        {
            // Convert AuthorDto (Request) into Author Entity.
            var author = _mapper.Map<AuthorDto, Author>(authorDto);

            await _authorService.AddAuthorAsync(author);

            // Convert Author Entity into AuthorDto (Response).
            var result = _mapper.Map<Author, AuthorDto>(author);

            return Ok(result);
        }

        // PUT /api/Author/{id
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, AuthorDto authorDto)
        {
            await _authorService.UpdateAuthorAsync(id, authorDto.Name,authorDto.Biography);

            var author = await _authorService.GetByIdAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            var result = _mapper.Map<Author, AuthorDto>(author);
            return Ok(result);
        }

        // DELETE /api/Author/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _authorService.GetByIdAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            await _authorService.DeleteAuthorAsync(id);
            return NoContent();
        }

        // GET: api/Author
        [HttpGet]
        public async Task<IActionResult> GetAllAuthors()
        {
            var authors = await _authorService.GetAllAsync();
            // Map the Author Entity into AuthorDto.

            var mappedAuthors = _mapper.Map<IEnumerable<AuthorDto>>(authors);

            return Ok(mappedAuthors);
        }
        // GET: api/Author/id

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthorWithBooks(int id)
        {
            var author = await _authorService.GetAuthorWithBooksAsync(id);
            if(author == null)
            {
                return NotFound();
            }
            // Map the Author Entity into AuthorDto.
            var mappedAuthor = _mapper.Map<AuthorDto>(author);
            return Ok(mappedAuthor);
        }
    }

}

       