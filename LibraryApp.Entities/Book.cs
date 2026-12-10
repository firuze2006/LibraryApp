using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LibraryApp.Entities
{
    public class Book
    {
        public int BookId { get; set; }

        public string Title { get; set; }

        public int PublishYear { get; set; }

        public int AuthorId { get; set; }

        public decimal Price { get; set; }

        public string AuthorName { get; set; }
    }
}
