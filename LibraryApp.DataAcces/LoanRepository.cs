using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class LoanRepository : ILoanRepository
    {
        public bool IsBookOnLoan(int bookId)
        {
            string query = @"
                SELECT COUNT(*)
                FROM Loans
                WHERE BookId = @BookId
                AND ReturnDate IS NULL";

            using (SqlConnection con = DbConnection.CreateConnection())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@BookId", bookId);

                    int count = (int)cmd.ExecuteScalar();

                    return count > 0;
                }
            }
        }

        public int GetActiveLoanCount(int memberId)
        {
            string query = @"
                SELECT COUNT(*)
                FROM Loans
                WHERE MemberId = @MemberId
                AND ReturnDate IS NULL";

            using (SqlConnection con = DbConnection.CreateConnection())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MemberId", memberId);

                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public void AddLoan(int bookId, int memberId)
        {
            string query = @"
                INSERT INTO Loans
                (LoanId, BookId, MemberId, LoanDate, ReturnDate)
                VALUES
                (
                    (SELECT ISNULL(MAX(LoanId), 0) + 1 FROM Loans),
                    @BookId,
                    @MemberId,
                    GETDATE(),
                    NULL
                )";

            using (SqlConnection con = DbConnection.CreateConnection())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@BookId", bookId);
                    cmd.Parameters.AddWithValue("@MemberId", memberId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ReturnBook(int bookId)
        {
            string query = @"
                UPDATE Loans
                SET ReturnDate = GETDATE()
                WHERE BookId = @BookId
                AND ReturnDate IS NULL";

            using (SqlConnection con = DbConnection.CreateConnection())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@BookId", bookId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Loan> GetActiveLoans()
        {
            List<Loan> loans = new List<Loan>();

            string query = @"
                SELECT
                    l.LoanId,
                    l.BookId,
                    l.MemberId,
                    l.LoanDate,
                    l.ReturnDate,
                    b.Title AS BookTitle,
                    m.FullName AS MemberName
                FROM Loans l
                INNER JOIN Books b ON l.BookId = b.BookId
                INNER JOIN Members m ON l.MemberId = m.MemberId
                WHERE l.ReturnDate IS NULL";

            using (SqlConnection con = DbConnection.CreateConnection())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Loan loan = new Loan();

                            loan.LoanId = (int)reader["LoanId"];
                            loan.BookId = (int)reader["BookId"];
                            loan.MemberId = (int)reader["MemberId"];
                            loan.LoanDate = (DateTime)reader["LoanDate"];
                            loan.ReturnDate = null;
                            loan.BookTitle = reader["BookTitle"].ToString();
                            loan.MemberName = reader["MemberName"].ToString();

                            loans.Add(loan);
                        }
                    }
                }
            }

            return loans;
        }
    }
}