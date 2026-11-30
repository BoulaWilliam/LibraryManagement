using AutoMapper;
using LibraryManagement.API.DTOs;
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.APS.Controllers
{
    public class BookController : BaseController
    {
        private readonly IBookService _bookService;
        private readonly IMapper _mapper;

        public BookController(IBookService bookService,IMapper mapper)
        {
            _bookService = bookService;
            _mapper = mapper;
        }

        //GET :api/books
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var books = await _bookService.GetAllAsync();
            var mappedBooks = _mapper.Map<IEnumerable<BookDto>>(books);
            return Ok(mappedBooks);
        }

        // GET: api/books/id
        [HttpGet("{id}")]
        public async Task<ActionResult> GetBookById(int id)
        {
            var book = await _bookService.GetByIdAsync(id);

            // Check if the Book exists.
            if (book == null)
            {
                return NotFound();
            }
            // Map Book Entity into BookDto.
            var mappedBook = _mapper.Map<BookDto>(book);
            return Ok(mappedBook);
        }

        // POST: api/books
        [HttpPut]
        public async Task<IActionResult> AddBook([FromBody] BookDto bookDto)
        {
            var book = _mapper.Map<Book>(bookDto);
            await _bookService.AddBookAsync(book);

            // Convert Book Entity into BookDto (Response).
            var mappedBook = _mapper.Map<Book,BookDto>(book);
            return Ok(mappedBook);
        }

        // PUT: api/books/id
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, BookDto bookDto)
        {
            await _bookService.UpdateBookAsync(id,
           bookDto.Title,bookDto.ISBN,bookDto.PublishedYear,
           bookDto.AuthorId,bookDto.CategoryId);

            var book = await _bookService.GetByIdAsync(id);
            if(book == null)
            {
                return NotFound();
            }
            var mappedBook = _mapper.Map<BookDto>(book);
            return Ok(mappedBook);
        }


        // DELETE: api/books/id
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            await _bookService.DeleteBookAsync(id);
            return NoContent();
        }

        // GET: api/Book/search?
        [HttpGet("search")]
        public async Task<IActionResult> SearchBook(string title)
        {
            var books = await _bookService.SearchByTitleAsync(title);
            // Map Book Entities into BookDto .
            var mappedBooks = _mapper.Map<IEnumerable<BookDto>>(books);
            return Ok(mappedBooks);
        }

        // GET: api/Book/author/id
        [HttpGet("author/{id}")]
        public async Task<IActionResult> GetBooksByAuthor(int id)
        {
            var books = await _bookService.GetByAuthorIdAsync(id);
            // Map Book Entities into BookDto .
            var mappedBooks = _mapper.Map<IEnumerable<BookDto>>(books);
            return Ok(mappedBooks);
        }

        // GET: api/Book/category/id
        [HttpGet("category/{id}")]
        public async Task<IActionResult> GetBooksByCategory(int id)
        {
            var books = await _bookService.GetByCategoryIdAsync(id);
            // Map Book Entities into BookDto.
            var mappedBooks = _mapper.Map<IEnumerable<BookDto>>(books);
            return Ok(mappedBooks);
        }   
    }
}
