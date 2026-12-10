using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class LoanService
    {
        private ILoanRepository loanRepository;

        public LoanService()
        {
            loanRepository = new LoanRepository();
        }

        // Kitab vermək
        public void IssueBook(int bookId, int memberId)
        {
            // Kitabın artıq verilib-verilmədiyini yoxlayırıq
            if (loanRepository.IsBookOnLoan(bookId))
            {
                throw new Exception("Bu kitab artıq başqa üzvə verilib!");
            }

            // Üzvün aktiv kitablarının sayını yoxlayırıq
            int activeCount = loanRepository.GetActiveLoanCount(memberId);

            if (activeCount >= 3)
            {
                throw new Exception("Bir üzv maksimum 3 aktiv kitab götürə bilər!");
            }

            // Bütün yoxlamalar keçərsə, kitabı veririk
            loanRepository.AddLoan(bookId, memberId);
        }

        // Kitabı qaytarmaq
        public void ReturnBook(int bookId)
        {
            if (!loanRepository.IsBookOnLoan(bookId))
            {
                throw new Exception("Bu kitab hazırda heç kimə verilməyib!");
            }

            loanRepository.ReturnBook(bookId);
        }

        // Aktiv kitabların siyahısı
        public List<Loan> GetActiveLoans()
        {
            return loanRepository.GetActiveLoans();
        }
    }
}
