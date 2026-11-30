
using AutoMapper;
using LibraryManagement.API.DTOs;
using LibraryManagement.APS.DTOs;
using LibraryManagement.Data.Entities;

namespace LibraryManagement.API.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Book Entity -> BookDto
            CreateMap<Book, BookDto>()
                .ForMember(
                    destination => destination.AuthorName,
                    options => options.MapFrom(source => source.Author.Name)
                )
                .ForMember(
                    destination => destination.CategoryName,
                    options => options.MapFrom(source => source.Category.Name)
                );

            // BookDto -> Book Entity
            CreateMap<BookDto, Book>()
                .ConstructUsing(bookDto => new Book(
                    bookDto.Title,
                    bookDto.ISBN,
                    bookDto.PublishedYear,
                    bookDto.Quantity,
                    bookDto.AuthorId,
                    bookDto.CategoryId
                ));

            // Author Entity -> AuthorDto
            CreateMap<Author, AuthorDto>();

            // AuthorDto -> Author Entity
            CreateMap<AuthorDto, Author>()
                .ConstructUsing(authorDto => new Author(
                    authorDto.Name,
                    authorDto.Biography
                ))
                .ForMember(
                    destination => destination.Books,
                    options => options.Ignore()
                );

            // Category Entity -> CategoryDto
            CreateMap<Category, CategoryDto>();

            // CategoryDto -> Category Entity
            CreateMap<CategoryDto, Category>()
                .ConstructUsing(categoryDto => new Category(
                    categoryDto.Name,
                    categoryDto.Description
                ))
                .ForMember(
                    destination => destination.Books,
                    options => options.Ignore()
                );

            // Borrowing Entity -> BorrowingDto
            CreateMap<Borrowing, BorrowingDto>()
                .ForMember(
                    destination => destination.BookTitle,
                    options => options.MapFrom(source => source.Book.Title)
                )
                .ForMember(
                    destination => destination.AuthorName,
                    options => options.MapFrom(source => source.Book.Author.Name)
                );
        }
    }
}
