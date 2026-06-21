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
    public partial class FrmUsers : Form
    {
        // SQL bağlantısı (kullanıcı işlemleri için)
        SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=LibraryAutomation;integrated Security=true;TrustServerCertificate=True;");
        
        // GENEL LİSTELEME METODU
        // Kullanıcıları DataGridView'e yükler
        // Password kolonunu gizler (güvenlik için)
        public void Listele(string listele)
        {
            SqlDataAdapter da = new SqlDataAdapter(listele, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];

            if (dataGridView1.Columns["Password"] != null)
            {
                dataGridView1.Columns["Password"].Visible = false;
            }
        }
        public FrmUsers()
        {
            InitializeComponent();
        }
        // MENÜ - KİTAPLAR FORMUNA GEÇİŞ
        private void kitaplarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBooks frmBooks = new FrmBooks();
            frmBooks.Show();
            this.Hide();
        }
        // MENÜ - ÖDÜNÇ ALMA FORMUNA GEÇİŞ
        private void ödünçAlmaİşlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBorrow frmBorrow = new FrmBorrow();
            frmBorrow.Show();
            this.Hide();
        }
        // BUTON 2 - TÜM KULLANICILARI LİSTELEME
        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            Listele("Select * from TblUsers");

        }

        private void FrmUsers_Load(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
        }
        // BUTON 1 - KULLANICI EKLEME
        // 1. Mail kontrol edilir (duplicate kayıt engeli)
        // 2. Eğer yoksa kullanıcı eklenir
        // 3. Liste güncellenir
        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            con.Open();
            string sorgu = "INSERT INTO TblUsers (Name,Surname, Username, Mail, Password, Phone) VALUES (@Name, @Surname, @Username, @Mail, @Password, @Phone)";
            SqlCommand cmd = new SqlCommand(sorgu, con);
            string kontrolSorgu = "SELECT COUNT(*) FROM TblUsers WHERE Mail = @Mail";
            SqlCommand checkCmd = new SqlCommand(kontrolSorgu, con);
            checkCmd.Parameters.AddWithValue("@Mail", textBox5.Text); // Mail kutun

            int mailSayisi = Convert.ToInt32(checkCmd.ExecuteScalar());

            // 2. ADIM: Eğer mail bulunursa bağlantıyı kapatıp işlemi durduruyoruz
            if (mailSayisi > 0)
            {
                MessageBox.Show("Bu mail adresi ile zaten bir kayıt mevcut!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                con.Close();
                return; // Aşağıdaki INSERT kodlarına geçmeden metottan çıkar
            }

            cmd.Parameters.AddWithValue("@Name", textBox2.Text);
            cmd.Parameters.AddWithValue("@Surname", textBox3.Text);
            cmd.Parameters.AddWithValue("@Username", textBox4.Text);
            cmd.Parameters.AddWithValue("@Mail", textBox5.Text);
            cmd.Parameters.AddWithValue("@Password", textBox7.Text);
            cmd.Parameters.AddWithValue("@Phone", textBox6.Text);

            cmd.ExecuteNonQuery(); // Ekleme işlemini çalıştırır
            con.Close();
            MessageBox.Show("Kullanıcı ekleme işlemi başarılı.", "tebrikler" ,MessageBoxButtons.OK);
            Listele("Select * from TblUsers");
        }
        // GRID SATIR SEÇİMİ
        // Seçilen kullanıcıyı textboxlara doldurur (update/delete için)
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satir = dataGridView1.SelectedCells[0].RowIndex;
            textBox2.Tag = dataGridView1.Rows[satir].Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.Rows[satir].Cells[1].Value.ToString();
            textBox3.Text = dataGridView1.Rows[satir].Cells[2].Value.ToString();
            textBox4.Text = dataGridView1.Rows[satir].Cells[3].Value.ToString();
            textBox7.Text= dataGridView1.Rows[satir].Cells[5].Value.ToString();
            textBox5.Text = dataGridView1.Rows[satir].Cells[4].Value.ToString();
            textBox6.Text = dataGridView1.Rows[satir].Cells[6].Value.ToString();
        }
        // BUTON 3 - KULLANICI SİLME
        // Önce kullanıcıya ait ödünç kayıt var mı kontrol edilir
        // Varsa silinmez
        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();

            // 1) Önce kontrol et
            SqlCommand checkCmd = new SqlCommand(
                "SELECT COUNT(*) FROM TblBorrowings WHERE UserId=@UserId", con);

            checkCmd.Parameters.AddWithValue("@UserId", textBox2.Tag);

            int count = (int)checkCmd.ExecuteScalar();

            if (count > 0)
            {
                MessageBox.Show("Bu kullanıcıya ait ödünç kayıtları var, silinemez!");
                con.Close();
                return;
            }

            // 2) Eğer sorun yoksa sil
            SqlCommand deleteCmd = new SqlCommand(
                "DELETE FROM TblUsers WHERE UserId=@UserId", con);

            deleteCmd.Parameters.AddWithValue("@UserId", textBox2.Tag);
            deleteCmd.ExecuteNonQuery();

            Listele("SELECT * FROM TblUsers");
            con.Close();

        }
        // BUTON 4 - KULLANICI GÜNCELLEME
        private void button4_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand command = new SqlCommand("Update TblUsers set Name='" + textBox2.Text.ToString() + "',Surname='" + textBox3.Text.ToString() +
                "',Username='" + textBox4.Text.ToString() + "',Mail='" + textBox5.Text.ToString() + "',Password='" + textBox7.Text.ToString() +
                "',Phone='" + textBox6.Text.ToString() +"' where UserId='" + textBox2.Tag.ToString() + "'", con);
            command.ExecuteNonQuery();
            Listele("select* from TblUsers");

            con.Close();
        }
        // BUTON 5 - KULLANICI ARAMA
        private void button5_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand command = new SqlCommand("select * from TblUsers where Name like '%" + textBox2.Text + "%'", con);
            SqlDataAdapter da = new SqlDataAdapter(command);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];

            con.Close();
        }
        // MENÜ - RAPOR FORMUNA GEÇİŞ
        private void raporToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRapor frmRapor = new FrmRapor();
            frmRapor.Show();
            this.Hide();
        }
    }
}
