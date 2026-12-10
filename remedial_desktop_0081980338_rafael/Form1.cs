using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Mysqlx.Prepare;

namespace remedial_desktop_0081980338_rafael
{
    public partial class Form1 : Form
    {
        string koneksi = "server=localhost;port=3306;user=root;passwoerd=;database=db_laundry_remedial2";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tampildata();
            
        }
        private void tampildata()
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            try
            {
                con.Open();
                string query = "select kode_order,nama_pelanggan,jenis_layanan,berat_kg,status cucian";
                MySqlCommand cmd = new MySqlCommand(query, con);


            }
            catch (Exception.ex)
            {

            }
        }
        private void txtKodeOrder_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTotalOrder_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            string query = "select count(id_order) as total FROM tb_order_laundry";
            MySqlCommand cmd = new MySqlCommand(query,con);
            MySqlDataAdapter adp = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dgvLaundry.DataSource = dt;
       }

        private void btnCari_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            con.Open();
            string query = "select kode_order,nama_pelanggan,jenis_layanan,berat_kg,status cucian from tb_order_laundry where nama pelanggan LIKE @keywork or kode_order";
            MySqlCommand cmd = new MySqlCommand(query, con);
            MySqlDataAdapter ad = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            ad.Fill(dt);
            dgvLaundry.DataSource = dt; 
            cmd.ExecuteReader();

        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            try
            {
                con.Open();
                string query = "DELETE FROM tb_order_laundry where kode_order = @kode_order";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@kode_order", txtKodeOrder.Text);
                cmd.Parameters.AddWithValue("@nama_pelanggan", txtNamaPelanggan.Text);
                cmd.Parameters.AddWithValue("@jenis_layanan", txtJenisLayanan.Text);
                cmd.Parameters.AddWithValue("@berat_kg", txtBerat.Text);
                cmd.Parameters.AddWithValue("@status_cucian", cmbStatus.Text);
                cmd.ExecuteNonQuery();
                tampildata();
                txtKodeOrder.Clear();
                txtNamaPelanggan.Clear();
                txtJenisLayanan.Clear();
                txtBerat.Clear();
            }
            catch
            {
                MessageBox.Show("gagal menghapus data");
                con.Close();
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);

            
            try
            {
                con.Open();
                if (string.IsNullOrEmpty(txtKodeOrder.Text) ||
                    string.IsNullOrEmpty(txtNamaPelanggan.Text) ||
                    string.IsNullOrEmpty(txtNamaPelanggan.Text) ||
                    string.IsNullOrEmpty(txtJenisLayanan.Text) ||
                    string.IsNullOrEmpty(txtBerat.Text) ||
                    string.IsNullOrEmpty(cmbStatus.Text) ||
                    string.IsNullOrEmpty(txtJenisLayanan.Text)
                    )
                string query = "INSERT INTO tb_order_laundry (id_order,kode_order,nama_pelanggan,jenis_layanan, berat_kg, total_biaya, status_cucian) VALUES (@id_order,@kode_order,@nama_pelanggan,@jenis_layanan,@berat_kg,@total_biaya,@status_cucian)";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@kode_order", txtKodeOrder.Text);
                cmd.Parameters.AddWithValue("@nama_pelanggan", txtNamaPelanggan.Text);
                cmd.Parameters.AddWithValue("@jenis_layanan", txtJenisLayanan.Text);
                cmd.Parameters.AddWithValue("@berat_kg", txtBerat.Text);
                cmd.Parameters.AddWithValue("@status_cucian", cmbStatus.Text);
                cmd.ExecuteNonQuery();
                tampildata();
                else
                {
                    MessageBox.Show("semua feild harus di isi");
                }
                    txtKodeOrder.Clear();
                    txtNamaPelanggan.Clear();
                    txtJenisLayanan.Clear();
                    txtBerat.Clear();

            }
            catch
            {
                MessageBox.Show("gagal menyimpan");
                    con.Close();
            }
        }

        private void dgvLaundry_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            string query = "";
            MySqlCommand cmd = new MySqlCommand(query, con);
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlconnection(koneksi);
            con.Open();
            string query = "select
        }
    }
}
