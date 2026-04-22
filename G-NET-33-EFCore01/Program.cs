using G_NET_33_EFCore01;

using var context = new BookStoreContext();

context.Database.EnsureCreated();

Console.WriteLine("Database created successfully.");


var author = new Author
{
    FirstName = "John",
    LastName = "Doe",
    Email = "john@example.com",
    Bio = "Writer",
    DateOfBirth = new DateTime(1980, 1, 1)
};

var category = new Category
{
    Name = "Programming",
    Description = "Tech books",
    IsActive = true
};

var book = new Book
{
    Title = "C# Basics",
    ISBN = "123456",
    Price = 100,
    Pages = 300,
    PublishedYear = 2024,
    InStock = true,
    Author = author,
    Category = category
};

context.Add(book);

context.SaveChanges();

var books = context.Books
    .Select(b => new
    {
        b.Title,
        AuthorName = b.Author.FirstName + " " + b.Author.LastName,
        CategoryName = b.Category.Name
    })
    .ToList();

foreach (var item in books)
{
    Console.WriteLine(item);
}