using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_33_EFCore01
{
    internal class Author
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Bio { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }

        // Navigation
        public List<Book> Books { get; set; } = new();
    }
}
