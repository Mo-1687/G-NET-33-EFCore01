using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_33_EFCore01
{
    internal class Category
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; } = default!;
        public bool IsActive { get; set; }

        // Navigation
        public List<Book> Books { get; set; } = new();
    }
}
