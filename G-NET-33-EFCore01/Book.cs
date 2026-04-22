using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_33_EFCore01
{
    internal class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string ISBN { get; set; } = default!;
        public decimal Price { get; set; }
        public int Pages { get; set; }
        public int PublishedYear { get; set; }
        public bool InStock { get; set; }

        // Relationships
        public int AuthorId { get; set; }
        public Author Author { get; set; } = default!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = default!;

        public override string ToString()
        {
            return $"Book: {Title}, ISBN: {ISBN}, Price: {Price:C}, Pages: {Pages}, Published Year: {PublishedYear}, In Stock: {InStock}, Author: {Author.FirstName} {Author.LastName}, Category: {Category.Name}";
        }
    }
}
