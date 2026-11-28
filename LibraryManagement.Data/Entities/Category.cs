namespace LibraryManagement.Data.Entities
{
    public class Category
    {
        public int Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        public ICollection<Book> Books { get; private set; } = new HashSet<Book>();

        private Category() { }

        public Category(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public void Update(string? name = null, string? description = null)
        {
            if (name is not null)
                Name = name;

            if (description is not null)
                Description = description;
        }
    }


}
