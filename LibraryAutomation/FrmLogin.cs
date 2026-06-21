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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }
        // SQL bağlantısı (kullanıcı giriş kontrolü için)
        SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=LibraryAutomation;integrated Security=true;TrustServerCertificate=True;");
        

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        // RADIOBUTTON - KAYIT FORMUNA YÖNLENDİRME
        // Kullanıcı register seçerse kayıt formuna gider
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                FrmRegister frmRegister = new FrmRegister();
                frmRegister.Show();
                this.Hide();
            }
        }
        // BUTON 1 - GİRİŞ YAPMA İŞLEMİ
        // 1. Kullanıcı adı ve şifre veritabanında var mı kontrol edilir
        // 2. COUNT(*) ile kullanıcı doğrulama yapılır
        // 3. Sonuca göre giriş izni verilir
        private void button1_Click(object sender, EventArgs e)
        {
            con.Open(); 
            string sorgu = "SELECT COUNT(*) FROM TblUsers WHERE Username = @Username AND Password = @Password";
            SqlCommand cmd = new SqlCommand(sorgu, con);

            cmd.Parameters.AddWithValue("@Username", textBox3.Text);
            cmd.Parameters.AddWithValue("@Password", textBox2.Text);

            int sonuc = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            if (sonuc > 0)
            {
                MessageBox.Show("Giriş Başarılı! Hoş geldiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                FrmBooks frmBooks = new FrmBooks();
                frmBooks.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}