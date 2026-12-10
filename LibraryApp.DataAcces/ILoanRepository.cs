using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryApp.Entities;


namespace LibraryApp.DataAccess
{
    public interface ILoanRepository
    {
        bool IsBookOnLoan(int bookId);

        int GetActiveLoanCount(int memberId);

        void AddLoan(int bookId, int memberId);

        void ReturnBook(int bookId);

        List<Loan> GetActiveLoans();
    }
}