
using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

using var context = new AppDbContext();

var category = new Category
{
    Name = "Fantasy"
};

var author = new Author
{
    FirstName = "J.K.",
    LastName = "Rowling",
    BirthDate = new DateTime(1965, 7, 31)
};

var book1 = new Book
{
    Title = "- Harry Potter and the Chamber of Secrets",
    PublishedYear = 2022,
    Price = 35,
    Author = author,
    Category = category
};

var book2 = new Book
{
    Title = "- Harry Potter and the Philosopher's Stonee",
    PublishedYear = 2024,
    Price = 50,
    Author = author,
    Category = category
};

context.Books.AddRange(book1, book2);

context.SaveChanges();

var books = context.Books
    .Include(b => b.Author)
    .ToList();

foreach (var book in books)
{
    Console.WriteLine($"Title: {book.Title}");
    Console.WriteLine($"Author: {book.Author.FirstName} {book.Author.LastName}");
    Console.WriteLine($"Year: {book.PublishedYear}");
    Console.WriteLine($"Price: {book.Price}");
    Console.WriteLine("-------------------------");
}
