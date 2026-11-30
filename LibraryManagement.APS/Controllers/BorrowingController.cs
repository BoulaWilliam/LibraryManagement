using AutoMapper;
using LibraryManagement.API.DTOs;
using LibraryManagement.Business.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.APS.Controllers
{
   
    public class BorrowingController : BaseController
    {
        private readonly IBorrowingService _borrowingService;
        private readonly IMapper _mapper;

        public BorrowingController(
            IBorrowingService borrowingService,
            IMapper mapper)
        {
            _borrowingService = borrowingService;
            _mapper = mapper;
        }
        // GET: api/Borrowing
        [HttpGet]
        public async Task<IActionResult> GetAllBorrowings()
        {
            var borrowings = await _borrowingService.GetAllBorrowedBooksAsync();

            // Map Borrowing Entities into BorrowingDto.
            var mappedBorrowings = _mapper.Map<IEnumerable<BorrowingDto>>(borrowings);


            return Ok(mappedBorrowings);
        }

        // GET: api/Borrowing/overdue
        [HttpGet("overdue")]
        public async Task<IActionResult> GetOverdueBooks()
        {
            var borrowings = await _borrowingService.GetOverdueBooksAsync();

            // Map Borrowing Entities into BorrowingDto .
            var mappedBorrowings = _mapper.Map<IEnumerable<BorrowingDto>>(borrowings);

            return Ok(mappedBorrowings);
        }


        // POST: api/Borrowing/borrow
        [HttpPost("borrow")]
        public async Task<IActionResult> BorrowBook(BorrowingDto borrowingDto)
        {
            // Borrow the Book through the Service.
            await _borrowingService.BorrowBookAsync(
                borrowingDto.BookId,
                borrowingDto.DueDate
            );

            // Return HTTP 200 OK.
            return Ok("Book borrowed successfully.");
        }

        // PUT: api/Borrowing/return/{id}
        [HttpPut("return/{id}")]
        public async Task<IActionResult> ReturnBook(int id)
        {
            // Return the Book through the Service.
            await _borrowingService.ReturnBookAsync(id);

            // Return HTTP 200 OK.
            return Ok("Book returned successfully.");
        }

    }
}
