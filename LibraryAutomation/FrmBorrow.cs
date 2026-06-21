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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LibraryAutomation
{
    public partial class FrmBorrow : Form
    {
        // SQL bağlantısı oluşturuluyor
        // Server adı, veritabanı adı ve güvenlik ayarları burada belirtilmiş
        SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=LibraryAutomation;integrated Security=true;TrustServerCertificate=True;");
        // Listeleme işlemi yapan metod
        // Parametre olarak SQL sorgusu alıyor
        public void Listele(string listele)
        {// SQL sorgusunu çalıştıracak adapter oluşturuluyor
            // Verileri geçici tutacak DataSet oluşturuluyor
            // SQL'den gelen veriler DataSet içine dolduruluyor
            // DataGridView'e ilk tablo bağlanıyor
            SqlDataAdapter da = new SqlDataAdapter(listele, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
        }
        public FrmBorrow()
        {
            InitializeComponent();
        }
        // FORM AÇILDIĞINDA:
        // - ComboBox'lara kitap ve kullanıcı verileri doldurulur
        // - Tarih alanı ayarlanır
        // - Grid başlangıçta gizlenir
        private void FrmBorrow_Load(object sender, EventArgs e)//foreing key alanalrı ekleme
        {
            dataGridView1.Visible = false;
            dateTimePicker1.Value = DateTime.Now;

            try
            {
                con.Open();

                // 1. Kitapları ComboBox1'e dolduruyoruz (Sadece kütüphanede mevcut olanları getirelim: Status = 'Available')
                SqlCommand cmdKitap = new SqlCommand("SELECT BookID, BookName FROM tblBooks ", con);
                SqlDataAdapter daKitap = new SqlDataAdapter(cmdKitap);
                DataTable dtKitap = new DataTable();
                daKitap.Fill(dtKitap);

                comboBox1.DisplayMember = "BookName"; // Ekranda kitap adı görünecek
                comboBox1.ValueMember = "BookID";     // Arka planda ID'si tutulur
                comboBox1.DataSource = dtKitap;

                // 2. Kullanıcıları ComboBox2'ye dolduruyoruz (Ad ve Soyadı birleştirerek)
                SqlCommand cmdUser = new SqlCommand("SELECT UserID, (Name + ' ' + Surname) AS AdSoyad FROM TblUsers", con);
                SqlDataAdapter daUser = new SqlDataAdapter(cmdUser);
                DataTable dtUser = new DataTable();
                daUser.Fill(dtUser);

                comboBox2.DisplayMember = "AdSoyad";  // Ekranda Ad Soyad görünecek
                comboBox2.ValueMember = "UserID";     // Arka planda ID'si tutulur
                comboBox2.DataSource = dtUser;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message);
                con.Close();
            }
        }
        // MENÜ: ÜYELER FORMUNA GEÇİŞ
        private void üyelerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUsers frmUsers= new FrmUsers();
            frmUsers.Show();
            this.Hide();
        }
        // MENÜ: KİTAPLAR FORMUNA GEÇİŞ
        private void kitaplarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBooks frmBooks= new FrmBooks();
            frmBooks.Show();
            this.Hide();
        }
        // BUTON 2 - TÜM ÖDÜNÇ ALMA KAYITLARINI LİSTELEME
        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            Listele("Select * from TblBorrowings");
        }
        // BUTON 1 - KİTAP ÖDÜNÇ VERME İŞLEMİ
        // 1. Kitap müsait mi kontrol edilir
        // 2. Borrowings tablosuna kayıt atılır
        // 3. Kitap "Not Available" yapılır
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null || comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Lütfen geçerli bir kitap ve kullanıcı seçin!", "Uyarı");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();

                // 1. ÖNCE KİTABIN DURUMUNA BAK (tblBooks tablosundaki Status'ü kontrol et)
                string durumKontrolSorgu = "SELECT Status FROM tblBooks WHERE BookID = @BookID";
                SqlCommand cmdDurum = new SqlCommand(durumKontrolSorgu, con);
                cmdDurum.Parameters.AddWithValue("@BookID", comboBox1.SelectedValue);

                object durum = cmdDurum.ExecuteScalar();

                if (durum == null || durum.ToString() != "Available")
                {
                    MessageBox.Show("Bu kitap şu an müsait değil!", "Hata");
                    con.Close();
                    return;
                }

                // 2. ÖDÜNÇ TABLOSUNA KAYIT EKLE 
                string sorgu = "INSERT INTO TblBorrowings (BookId, UserId, BorrowDate, ReturnDate) VALUES (@BookId, @UserId, @BorrowDate, @ReturnDate)";
                SqlCommand cmd = new SqlCommand(sorgu, con);

                cmd.Parameters.AddWithValue("@BookId", comboBox1.SelectedValue);
                cmd.Parameters.AddWithValue("@UserId", comboBox2.SelectedValue);
                cmd.Parameters.AddWithValue("@BorrowDate", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@ReturnDate", dateTimePicker2.Value);

                cmd.ExecuteNonQuery();

                // 3. KİTABI MÜSAİT OLMAYAN DURUMA GETİR (tblBooks güncellenir)
                string updateSorgu = "UPDATE tblBooks SET Status = 'Not Available' WHERE BookID = @BookID";
                SqlCommand cmdUpdate = new SqlCommand(updateSorgu, con);
                cmdUpdate.Parameters.AddWithValue("@BookID", comboBox1.SelectedValue);
                cmdUpdate.ExecuteNonQuery();

                con.Close();
                MessageBox.Show("İşlem başarılı.");

                Listele("Select * from TblBorrowings");
                FrmBorrow_Load(sender, e); // Listeleri tazele
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
            dataGridView1.Visible = true;
            Listele("Select * from TblBorrowings");
        }
        // GRID SATIR SEÇİLİNCE:
        // - Seçilen kayıt form alanlarına doldurulur
        // - Güncelleme / iade işlemi için veri hazırlanır
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            comboBox1.Tag = dataGridView1.CurrentRow.Cells["BorrowId"].Value.ToString();

            comboBox1.SelectedValue = dataGridView1.CurrentRow.Cells["BookId"].Value;
            comboBox2.SelectedValue = dataGridView1.CurrentRow.Cells["UserId"].Value;

            dateTimePicker1.Value = Convert.ToDateTime(
                dataGridView1.CurrentRow.Cells["BorrowDate"].Value);

            // 🔥 RETURN DATE KONTROL
            object returnDate = dataGridView1.CurrentRow.Cells["ReturnDate"].Value;

            if (returnDate == DBNull.Value || returnDate == null)
            {
                dateTimePicker2.Enabled = false;   //  iade yok → false
            }
            else
            {
                dateTimePicker2.Enabled = true;    //iade var → true
                dateTimePicker2.Value = Convert.ToDateTime(returnDate);
            }
        }
        // BUTON 3 - SİLME İŞLEMİ
        // - Seçilen ödünç kaydı silinir
        // - Kitap iade edilmemişse silme engellenir
        private void button3_Click(object sender, EventArgs e) // Silme İşlemi
        {
            string selectedBorrowId = dataGridView1.CurrentRow.Cells["BorrowId"].Value.ToString();

            con.Open();

            // 2. Kontrol: Kitap iade edildi mi?
            string kontrolSorgu = @"SELECT b.Status 
                                FROM tblBooks b 
                                INNER JOIN TblBorrowings br ON b.BookID = br.BookId 
                                WHERE br.BorrowId = @BorrowId";

            SqlCommand cmdKontrol = new SqlCommand(kontrolSorgu, con);
            cmdKontrol.Parameters.AddWithValue("@BorrowId", selectedBorrowId);

            object result = cmdKontrol.ExecuteScalar();

            // Kitap hala "Not Available" ise silmeyi engelle
            if (result != null && result.ToString() == "Not Available")
            {
                MessageBox.Show("Bu kitap henüz iade edilmemiş! Önce iade işlemini yapın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                con.Close();
                return;
            }

            // 3. Silme İşlemi
            SqlCommand command = new SqlCommand("DELETE FROM TblBorrowings WHERE BorrowId = @BorrowId", con);
            command.Parameters.AddWithValue("@BorrowId", selectedBorrowId);
            command.ExecuteNonQuery();

            MessageBox.Show("Kayıt başarıyla silindi.");

            // Tabloyu güncelle
            Listele("SELECT * FROM TblBorrowings");
            con.Close();
        }
        // BUTON 4 - İADE İŞLEMİ
        // 1. Seçilen ödünç kaydını bulur
        // 2. ReturnDate günceller
        // 3. Kitabı tekrar "Available" yapar
        private void button4_Click(object sender, EventArgs e)
        {
            // 1. Kullanıcı listeden bir satır seçti mi?
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen listeden iade edilecek kaydı seçin!");
                return;
            }

            try
            {
                // 2. Satırdaki BorrowId'yi otomatik al
                // Sütun ismin "BorrowId" ise böyle, değilse Cells[0].Value kullan
                string borrowId = dataGridView1.CurrentRow.Cells["BorrowId"].Value.ToString();

                con.Open();

                // 3. Bu BorrowId'ye ait BookId'yi bul
                string bookIdBulSorgu = "SELECT BookId FROM TblBorrowings WHERE BorrowId = @BorrowId";
                SqlCommand cmdBul = new SqlCommand(bookIdBulSorgu, con);
                cmdBul.Parameters.AddWithValue("@BorrowId", borrowId);

                object bookIdObj = cmdBul.ExecuteScalar();

                if (bookIdObj == null)
                {
                    MessageBox.Show("Bu kayda ait bir kitap bulunamadı!");
                    con.Close();
                    return;
                }

                int bookId = Convert.ToInt32(bookIdObj);

                // 4. İade tarihini güncelle
                string iadeSorgu = "UPDATE TblBorrowings SET ReturnDate = @ReturnDate WHERE BorrowId = @BorrowId";
                SqlCommand cmdIade = new SqlCommand(iadeSorgu, con);
                cmdIade.Parameters.AddWithValue("@ReturnDate", dateTimePicker2.Value);
                cmdIade.Parameters.AddWithValue("@BorrowId", borrowId);
                cmdIade.ExecuteNonQuery();

                // 5. Kitabı tekrar 'Available' yap
                string updateKitapSorgu = "UPDATE tblBooks SET Status = 'Available' WHERE BookID = @BookID";
                SqlCommand cmdUpdate = new SqlCommand(updateKitapSorgu, con);
                cmdUpdate.Parameters.AddWithValue("@BookID", bookId);
                cmdUpdate.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Kitap başarıyla iade alındı ve rafa eklendi.");

                // 6. Listeyi tazele
                Listele("Select * from TblBorrowings");
                FrmBorrow_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("İade işlemi sırasında hata: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }
        // BUTON 5 - KİTABA GÖRE ARAMA
        // Seçilen kitaba ait ödünç kayıtlarını filtreler
        private void button5_Click(object sender, EventArgs e)
        {
            con.Open();
            string sorgu = "SELECT * FROM TblBorrowings WHERE BookId = @BookId";

            SqlCommand command = new SqlCommand(sorgu, con);
            // Önemli: .Text yerine .SelectedValue kullanıyoruz!
            command.Parameters.AddWithValue("@BookId", comboBox1.SelectedValue);

            SqlDataAdapter da = new SqlDataAdapter(command);
            DataTable dt = new DataTable(); // DataSet yerine DataTable daha pratiktir
            da.Fill(dt);

            dataGridView1.DataSource = dt;
            dataGridView1.Visible = true;

            con.Close();
        }
        // MENÜ: RAPOR FORMUNA GEÇİŞ
        private void raporToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRapor frmRapor = new FrmRapor();
            frmRapor.Show();
            this.Hide();
        }
    }
}
