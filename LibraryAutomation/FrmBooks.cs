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
    public partial class FrmBooks : Form
    {
        public FrmBooks()
        {
            InitializeComponent();
        }
        // SQL bağlantısı (Kitap işlemleri için)
        SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=LibraryAutomation;integrated Security=true;TrustServerCertificate=True;");
        // GENEL LİSTELEME METODU
        // Verilen SQL sorgusunu çalıştırır ve DataGridView'e basar
        public void Listele(string listele)
        {
            SqlDataAdapter da = new SqlDataAdapter(listele, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
        }
        // BUTON 1 - KİTAP EKLEME
        // TextBox'lardan alınan verileri tblBooks tablosuna INSERT eder
        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            con.Open();
            SqlCommand command = new SqlCommand("INSERT INTO tblBooks(BookName,Author,PageCount)values(@BookName,@Author,@PageCount)", con);
            command.Parameters.AddWithValue("@BookName", textBox2.Text);
            command.Parameters.AddWithValue("@Author", textBox3.Text);
            command.Parameters.AddWithValue("@PageCount", int.Parse(textBox4.Text));
            command.ExecuteNonQuery();

            con.Close();
            Listele("Select * from TblBooks");
        }
        // MENÜ - ÖDÜNÇ ALMA FORMUNA GEÇİŞ
        private void ödünçAlmaİşlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBorrow frmBorrow=new FrmBorrow();
            frmBorrow.Show();
            this.Hide();
        }
        // MENÜ - ÜYELER FORMUNA GEÇİŞ
        private void üyelerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUsers frmUsers=new FrmUsers();
            frmUsers.Show(); 
            this.Hide();
        }
        // FORM YÜKLENİNCE
        // Grid ve bazı alanlar gizlenir (ilk ekran temiz görünüm)
        private void FrmBooks_Load(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
            label1.Visible = false;
            textBox1.Visible = false;
        }
        // BUTON 2 - TÜM KİTAPLARI LİSTELE
        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            Listele("Select * from TblBooks");

            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        // GRID SATIR SEÇİMİ
        // Seçilen kitabı TextBox'lara doldurur (güncelleme/silme için)
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satir = dataGridView1.SelectedCells[0].RowIndex;
            textBox2.Tag = dataGridView1.Rows[satir].Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.Rows[satir].Cells[1].Value.ToString();
            textBox3.Text = dataGridView1.Rows[satir].Cells[2].Value.ToString();
            textBox4.Text = dataGridView1.Rows[satir].Cells[3].Value.ToString();
            textBox5.Text = dataGridView1.Rows[satir].Cells[4].Value.ToString();
        }
        // BUTON 3 - KİTAP SİLME
        // Önce kitabın Status kontrol edilir
        // Eğer "Not Available" ise silinmez (ödünçte demek)
        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand checkCmd = new SqlCommand(
        "SELECT Status FROM TblBooks WHERE BookId=@BookId", con);

            checkCmd.Parameters.AddWithValue("@BookId", textBox2.Tag);

            object result = checkCmd.ExecuteScalar();

            if (result == null)
            {
                MessageBox.Show("Kitap bulunamadı!");
                con.Close();
                return;
            }

            string status = result.ToString();

            // 2) Eğer Not Available ise silme
            if (status == "Not Available")
            {
                MessageBox.Show("Bu kitap şu anda 'Not Available' olduğu için silinemez!");
                con.Close();
                return;
            }

            // 3) Silme işlemi
            SqlCommand deleteCmd = new SqlCommand(
                "DELETE FROM TblBooks WHERE BookId=@BookId", con);

            deleteCmd.Parameters.AddWithValue("@BookId", textBox2.Tag);
            deleteCmd.ExecuteNonQuery();
            Listele("SELECT * FROM TblBooks");
            con.Close();

            
        }
        // BUTON 4 - KİTAP GÜNCELLEME
        // Seçilen kitabın bilgilerini UPDATE eder
        private void button4_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand command = new SqlCommand("Update TblBooks set BookName='" + textBox2.Text.ToString() + "',Author='" + textBox3.Text.ToString() +
                "',PageCount='" + textBox4.Text.ToString() + "',Status='" + textBox5.Text.ToString() + "' where BookId='" + textBox2.Tag.ToString() + "'", con);
            command.ExecuteNonQuery();
            Listele("select* from TblBooks");

            con.Close();
        }
        // BUTON 5 - KİTAP ARAMA
        // BookName içinde geçen kelimeye göre filtreleme yapar
        private void button5_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand command = new SqlCommand("select * from TblBooks where BookName like '%" + textBox2.Text + "%'", con);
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
