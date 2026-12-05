using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        // Saat Form2 dibuka
        private void Form2_Load(object sender, EventArgs e)
        {
            TampilDataUser();
        }

        // Menampilkan data user dari SQL Server
        private void TampilDataUser()
        {
            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT id_users, username, role
                        FROM users
                        ORDER BY id_users ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        dataGridView.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal mengambil data:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Tombol Data Buku
        private void btnDataBuku_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Menu Data Buku",
                "Informasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Tombol Data Anggota
        private void btnDataAnggota_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Menu Data Anggota",
                "Informasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Tombol Peminjaman
        private void btnPeminjaman_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Menu Peminjaman",
                "Informasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Tombol Pengembalian
        private void btnPengembalian_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Menu Pengembalian",
                "Informasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Tombol Refresh
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            TampilDataUser();
        }

        // Tombol Logout
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult hasil = MessageBox.Show(
                "Apakah Anda yakin ingin logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hasil == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}