namespace WinFormsApp1
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblJudul = new Label();
            btnDataBuku = new Button();
            btnDataAnggota = new Button();
            btnPinjaman = new Button();
            btnPengembalian = new Button();
            btnRefresh = new Button();
            btnLogout = new Button();
            dataGridView = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();

            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblJudul.Location = new Point(250, 20);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(300, 41);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Menu Utama Perpustakaan";

            // 
            // btnDataBuku
            // 
            btnDataBuku.Location = new Point(20, 80);
            btnDataBuku.Name = "btnDataBuku";
            btnDataBuku.Size = new Size(150, 45);
            btnDataBuku.TabIndex = 1;
            btnDataBuku.Text = "Data Buku";
            btnDataBuku.UseVisualStyleBackColor = true;
            btnDataBuku.Click += btnDataBuku_Click;

            // 
            // btnDataAnggota
            // 
            btnDataAnggota.Location = new Point(185, 80);
            btnDataAnggota.Name = "btnDataAnggota";
            btnDataAnggota.Size = new Size(150, 45);
            btnDataAnggota.TabIndex = 2;
            btnDataAnggota.Text = "Data Anggota";
            btnDataAnggota.UseVisualStyleBackColor = true;
            btnDataAnggota.Click += btnDataAnggota_Click;

            // 
            // btnPinjaman
            // 
            btnPinjaman.Location = new Point(350, 80);
            btnPinjaman.Name = "btnPinjaman";
            btnPinjaman.Size = new Size(150, 45);
            btnPinjaman.TabIndex = 3;
            btnPinjaman.Text = "Peminjaman";
            btnPinjaman.UseVisualStyleBackColor = true;
            btnPinjaman.Click += btnPeminjaman_Click;

            // 
            // btnPengembalian
            // 
            btnPengembalian.Location = new Point(515, 80);
            btnPengembalian.Name = "btnPengembalian";
            btnPengembalian.Size = new Size(150, 45);
            btnPengembalian.TabIndex = 4;
            btnPengembalian.Text = "Pengembalian";
            btnPengembalian.UseVisualStyleBackColor = true;
            btnPengembalian.Click += btnPengembalian_Click;

            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(680, 80);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 45);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;

            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(680, 350);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(90, 40);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;

            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(20, 145);
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(750, 190);
            dataGridView.TabIndex = 7;

            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 420);

            Controls.Add(dataGridView);
            Controls.Add(btnLogout);
            Controls.Add(btnRefresh);
            Controls.Add(btnPengembalian);
            Controls.Add(btnPinjaman);
            Controls.Add(btnDataAnggota);
            Controls.Add(btnDataBuku);
            Controls.Add(lblJudul);

            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu Utama Perpustakaan";

            Load += Form2_Load;

            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJudul;
        private Button btnDataBuku;
        private Button btnDataAnggota;
        private Button btnPinjaman;
        private Button btnPengembalian;
        private Button btnRefresh;
        private Button btnLogout;
        private DataGridView dataGridView;
    }
}