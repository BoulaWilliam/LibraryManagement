
namespace LibraryManagement.Data.Entities
{
    public class Category
    {
        public int Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        public ICollection<Book> Books { get; private set; }
            = new HashSet<Book>();

        private Category() { }

        public Category(string name, string? description = null)
        {
            SetName(name);
            SetDescription(description);
        }

        public void Update(string? name = null, string? description = null)
        {
            if (name is not null)
                SetName(name);

            if (description is not null)
                SetDescription(description);
        }

        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name is required.");

            Name = name.Trim();
        }

        private void SetDescription(string? description)
        {
            Description = description?.Trim() ?? string.Empty;
        }
    }
}
