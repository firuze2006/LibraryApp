using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class BookRepository : IBookRepository
    {
        public List<Book> GetAll()
        {
            List<Book> books = new List<Book>();

            string query = @"
                SELECT
                    b.BookId,
                    b.Title,
                    b.PublishYear,
                    b.AuthorId,
                    b.Price,
                    a.FullName AS AuthorName
                FROM Books b
                INNER JOIN Authors a
                ON b.AuthorId = a.AuthorId";

            using (SqlConnection con = DbConnection.CreateConnection())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Book book = new Book();

                            book.BookId = (int)reader["BookId"];
                            book.Title = reader["Title"].ToString();
                            book.PublishYear = (int)reader["PublishYear"];
                            book.AuthorId = (int)reader["AuthorId"];
                            book.Price = (decimal)reader["Price"];
                            book.AuthorName = reader["AuthorName"].ToString();

                            books.Add(book);
                        }
                    }
                }
            }

            return books;
        }
    }
}
