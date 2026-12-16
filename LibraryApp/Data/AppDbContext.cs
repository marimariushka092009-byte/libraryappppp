using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Author> Authors { get; set; } = null!;
        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

             optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LibraryDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1001, Name = "romani" },
                new Category { Id = 1002, Name = "poezia" },
                new Category { Id = 1003, Name = "istoria" }
            );

            modelBuilder.Entity<Author>().HasData(
                new Author
                {
                    Id = 2001,
                    FirstName = "ilia",
                    LastName = "chavchavadze",
                    BirthDate = new DateTime(1837, 11, 8)
                },
                new Author
                {
                    Id = 2002,
                    FirstName = "akaki",
                    LastName = "wereteli",
                    BirthDate = new DateTime(1840, 6, 9)
                }
            );
        }
    }
}
