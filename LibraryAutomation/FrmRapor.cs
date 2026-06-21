using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryAutomation
{
    public partial class FrmRapor : Form
    {
        // SQL bağlantısı (raporlama sorguları için)
        SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=LibraryAutomation;integrated Security=true;TrustServerCertificate=True;");

        public FrmRapor()
        {
            InitializeComponent();
        }
        // GENEL RAPOR METODU
        // Gelen SQL sorgusunu çalıştırır ve DataGridView'e basar
        // Tüm rapor butonları bu metodu kullanır
        public void Raporla(string sorgu)
        {
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter(sorgu, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void FrmRapor_Load(object sender, EventArgs e)
        {

        }
        // BUTON 9 - MÜSAİT KİTAPLAR RAPORU
        private void button9_Click(object sender, EventArgs e)
        {
            Raporla("SELECT BookName, Author, PageCount FROM tblBooks WHERE Status = 'Available'");
        }
        // BUTON 2 - ÖDÜNÇTEKİ KİTAPLAR RAPORU
        private void button2_Click(object sender, EventArgs e)
        {
            Raporla("SELECT BookName, Author FROM tblBooks WHERE Status = 'Not Available'");
        }
        // BUTON 1 - 300 SAYFADAN FAZLA KİTAPLAR
        private void button1_Click(object sender, EventArgs e)
        {
            Raporla("SELECT BookName, Author, PageCount FROM tblBooks WHERE PageCount > 300");
        }
        // BUTON 3 - YAZARA GÖRE KİTAP SAYISI
        private void button3_Click(object sender, EventArgs e)
        {
            Raporla("SELECT Author, COUNT(*) AS [Adet] FROM tblBooks GROUP BY Author");
        }
        // BUTON 4 - EN ÇOK KİTAP ALAN 5 KULLANICI
        private void button4_Click(object sender, EventArgs e)
        {
            Raporla("SELECT TOP 5 u.Name, u.Surname, COUNT(br.BorrowId) AS [Ödünç Sayısı] FROM TblBorrowings " +
                "br INNER JOIN TblUsers u ON br.UserId = u.UserID GROUP BY u.Name, u.Surname ORDER BY COUNT(br.BorrowId) DESC");
        }
        // BUTON 5 - HİÇ KİTAP ALMAYAN KULLANICILAR
        private void button5_Click(object sender, EventArgs e)
        {
            Raporla("SELECT Name, Surname FROM TblUsers WHERE UserId NOT IN (SELECT UserId FROM TblBorrowings)");
        }
        // BUTON 6 - AYLARA GÖRE ÖDÜNÇ İŞLEM SAYISI
        private void button6_Click(object sender, EventArgs e)
        {
            Raporla("SELECT MONTH(BorrowDate) AS[Ay], COUNT(*) AS[İşlem Sayısı] FROM TblBorrowings GROUP BY MONTH(BorrowDate)");
        }
        // BUTON 7 - EN ÇOK ALINAN 3 KİTAP
        private void button7_Click(object sender, EventArgs e)
        {
            Raporla("SELECT TOP 3 BookId, COUNT(*) AS Sayı FROM TblBorrowings GROUP BY BookId ORDER BY Sayı DESC");
        }
        // BUTON 8 - EKSİK YAZAR BİLGİSİ OLAN KİTAPLAR
        private void button8_Click(object sender, EventArgs e)
        {
            Raporla("SELECT* FROM tblBooks WHERE Author IS NULL OR Author = '' OR Author='Anonim'");
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
