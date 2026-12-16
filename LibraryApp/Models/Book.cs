using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public decimal Price { get; set; }
        public string? Isbn { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;
   
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
  
    }
}
