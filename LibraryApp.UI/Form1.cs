
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LibraryApp.Entities;
using LibraryApp.DataAccess;
using LibraryApp.Business;

namespace LibraryApp.UI
{
    public partial class Form1 : Form
    {
        private IBookRepository bookRepository = new BookRepository();
        private IMemberRepository memberRepository = new MemberRepository();
        private LoanService loanService = new LoanService();

        public Form1()
        {
            InitializeComponent();

            btnKitabVer.Click += btnKitabVer_Click;
            btnKitabQaytar.Click += btnKitabQaytar_Click;
            btnYenile.Click += btnYenile_Click;
            btnCixis.Click += btnCixis_Click;

            MelumatlariGetir();
        }

   
        private void MelumatlariGetir()
        {
            List<Book> books = bookRepository.GetAll();

            dgvKitablar.DataSource = books;

            cmbKitab.DataSource = bookRepository.GetAll();
            cmbKitab.DisplayMember = "Title";
            cmbKitab.ValueMember = "BookId";

            cmbUzv.DataSource = memberRepository.GetAll();
            cmbUzv.DisplayMember = "FullName";
            cmbUzv.ValueMember = "MemberId";

            AktivKitablariGetir();
        }


        private void AktivKitablariGetir()
        {
            dgvAktivKitablar.DataSource = null;
            dgvAktivKitablar.DataSource =
                loanService.GetActiveLoans();
        }

       
        private void btnKitabVer_Click(object sender, EventArgs e)
        {
            if (cmbKitab.SelectedValue == null ||
                cmbUzv.SelectedValue == null)
            {
                MessageBox.Show("Kitab və üzv seçin!");
                return;
            }

            try
            {
                int bookId = Convert.ToInt32(cmbKitab.SelectedValue);
                int memberId = Convert.ToInt32(cmbUzv.SelectedValue);

                loanService.IssueBook(bookId, memberId);

                MessageBox.Show("Kitab uğurla verildi!");

                AktivKitablariGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        
        private void btnKitabQaytar_Click(object sender, EventArgs e)
        {
            if (dgvAktivKitablar.CurrentRow == null)
            {
                MessageBox.Show("Qaytarmaq üçün kitab seçin!");
                return;
            }

            try
            {
                int bookId = Convert.ToInt32(
                    dgvAktivKitablar.CurrentRow.Cells["BookId"].Value
                );

                loanService.ReturnBook(bookId);

                MessageBox.Show("Kitab uğurla qaytarıldı!");

                AktivKitablariGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnYenile_Click(object sender, EventArgs e)
        {
            MelumatlariGetir();
        }

        
        private void btnCixis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
