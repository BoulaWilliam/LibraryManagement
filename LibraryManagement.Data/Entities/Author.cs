
namespace LibraryManagement.Data.Entities
{
    public class Author
    {
        public int Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string Biography { get; private set; } = string.Empty;

        public ICollection<Book> Books { get; private set; } = new HashSet<Book>();

        private Author() { }

        public Author(string name, string biography)
        {
            Name = name;
            Biography = biography;
        }

        public void Update(string? name = null, string? biography = null)
        {
            if (name is not null)
                Name = name;

            if (biography is not null)
                Biography = biography;
        }
    }

}
