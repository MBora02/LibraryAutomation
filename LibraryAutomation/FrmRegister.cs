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
    public partial class FrmRegister : Form
    {
        public FrmRegister()
        {
            InitializeComponent();
        }
        // SQL bağlantısı (kullanıcı kayıt işlemleri için)
        SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=LibraryAutomation;integrated Security=true;TrustServerCertificate=True;");
        
        // BUTON 2 - KAYIT OLMA İŞLEMİ
        // 1. Önce mail kontrolü yapılır (aynı mail var mı?)
        // 2. Eğer yoksa kullanıcı TblUsers tablosuna eklenir
        // 3. Kayıt başarılıysa kitaplar formuna yönlendirilir
        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();
            string sorgu = "INSERT INTO TblUsers (Name,Surname, Username, Mail, Password, Phone) VALUES (@Name, @Surname, @Username, @Mail, @Password, @Phone)";
            SqlCommand cmd = new SqlCommand(sorgu, con);
            string kontrolSorgu = "SELECT COUNT(*) FROM TblUsers WHERE Mail = @Mail";
            SqlCommand checkCmd = new SqlCommand(kontrolSorgu, con);
            checkCmd.Parameters.AddWithValue("@Mail", textBox2.Text); // Mail kutun

            int mailSayisi = Convert.ToInt32(checkCmd.ExecuteScalar());

            // 2. ADIM: Eğer mail bulunursa bağlantıyı kapatıp işlemi durduruyoruz
            if (mailSayisi > 0)
            {
                MessageBox.Show("Bu mail adresi ile zaten bir kayıt mevcut!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                con.Close();
                return; // Aşağıdaki INSERT kodlarına geçmeden metottan çıkar
            }

            cmd.Parameters.AddWithValue("@Name", textBox3.Text);
            cmd.Parameters.AddWithValue("@Surname", textBox1.Text);
            cmd.Parameters.AddWithValue("@Username", textBox4.Text);
            cmd.Parameters.AddWithValue("@Mail", textBox2.Text);
            cmd.Parameters.AddWithValue("@Password", textBox6.Text);
            cmd.Parameters.AddWithValue("@Phone", textBox5.Text);

            cmd.ExecuteNonQuery(); // Ekleme işlemini çalıştırır
            con.Close();

            MessageBox.Show("Kayıt Başarılı!", "Tebrikler", MessageBoxButtons.OK);
            FrmBooks frmBooks = new FrmBooks();
            frmBooks.Show();
            this.Hide();
        }
        // BUTON 1 - GİRİŞ FORMUNA DÖNME
        private void button1_Click(object sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();
            this.Hide();
        }

        private void FrmRegister_Load(object sender, EventArgs e)
        {

        }
    }
}
