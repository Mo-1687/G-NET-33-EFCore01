using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_33_EFCore01
{
    internal class BookStoreContext: DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                     "Server=.;Database=ReadMoreBooksDB;Trusted_Connection=True;TrustServerCertificate=True"
                   );
        }
    }

}
