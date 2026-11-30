
namespace LibraryManagement.Data.Entities
{
    public class Author
    {
        public int Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string Biography { get; private set; } = string.Empty;

        public ICollection<Book> Books { get; private set; }
            = new HashSet<Book>();

        private Author() { }

        public Author(string name, string? biography = null)
        {
            SetName(name);
            SetBiography(biography);
        }

        public void Update(string? name = null, string? biography = null)
        {
            if (name is not null)
                SetName(name);

            if (biography is not null)
                SetBiography(biography);
        }

        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Author name is required.");

            Name = name.Trim();
        }

        private void SetBiography(string? biography)
        {
            Biography = biography?.Trim() ?? string.Empty;
        }
    }
}
