using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LKS_NET
{

    public enum UserRole
    {
        Admin,
        User
    }

    public partial class DashboardForm : Form
    {
        private DataTable dtTasks;

        public DashboardForm()
        {
            InitializeComponent();
            SetupModernUI();


        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {


            if (UserSession.CurrentUserRole == "Admin")
            {
                btnUbah.Visible = true;
                btnHapus.Visible = true;
            }
            else if (UserSession.CurrentUserRole == "User")
            {
                btnUbah.Visible = false;
                btnHapus.Visible = false;
            }

            LoadTasks();
        }

        private void LoadTasks()
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
            {
                string query = @"SELECT t.TaskID, t.Title, t.Description, t.Status, c.CategoryID FROM Tasks t INNER JOIN Categories c ON t.CategoryID = c.CategoryID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                dtTasks = new DataTable();   
                adapter.Fill(dtTasks);

                dgvTasks.DataSource = dtTasks;
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            TaskForm form = new TaskForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
               
                LoadTasks();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvTasks.SelectedRows[0];
                int id = Convert.ToInt32(row.Cells["TaskID"].Value);
                string title = row.Cells["Title"].Value.ToString();
                string description = row.Cells["Description"].Value.ToString();
                string status = row.Cells["Status"].Value.ToString();
                int CategoryID = Convert.ToInt32(row.Cells["CategoryID"].Value);

                TaskForm form = new TaskForm(id, title, description, status, CategoryID);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadTasks();
                }
            }
            else
            {
                MessageBox.Show("Pilih baris data yang ingin diubah.", "Peringatan", MessageBoxButtons.OK);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvTasks.SelectedRows[0];
                int id = Convert.ToInt32(row.Cells["TaskID"].Value);

                if (MessageBox.Show("Anda yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM Tasks WHERE TaskID=@TaskID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@TaskID", id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadTasks();
                }
            }
            else
            {
                MessageBox.Show("Pilih baris data yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK);
            }


        }

        private void SetupModernUI()
        {
            // Tambahkan ini di dalam private void SetupModernUI()
            if (cmbStatusFilter != null)
            {
                cmbStatusFilter.Items.Clear();
                cmbStatusFilter.Items.Add("Semua");
                cmbStatusFilter.Items.Add("Pending");
                cmbStatusFilter.Items.Add("In Progress");
                cmbStatusFilter.Items.Add("Done");
                cmbStatusFilter.SelectedIndex = 0; // Pilih "Semua" secara default
            }

            // --- 1. Pengaturan Dasar Form ---
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 245, 250);
            this.Font = new Font("Segoe UI", 10);
           
            // Label Selamat Datang
            Label lblWelcome = new Label();
            string roleIcon = UserSession.CurrentUserRole == "Admin" ? "⚡" : "👤";
            lblWelcome.Text = roleIcon + " Selamat Datang, " + UserSession.CurrentUserRole;
            lblWelcome.Font = new Font("Poppins", 10, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(44, 62, 80);
           
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(25, 12);
            panelDashboard.Controls.Add(lblWelcome);
            lblWelcome.BringToFront();

            // Label Task Overview
            Label lblTitle = new Label();
            lblTitle.Text = "📑 TASK OVERVIEW"; // Icon Task Overview
            lblTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(22, 35);
            panelDashboard.Controls.Add(lblTitle);
            lblTitle.BringToFront();

            // --- 3. Gradient Background ---
            panelDashboard.Paint += (s, e) => {
                using (LinearGradientBrush brush = new LinearGradientBrush(panelDashboard.ClientRectangle,
                    Color.FromArgb(135, 206, 250),
                    Color.FromArgb(163, 142, 255),
                    LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(brush, panelDashboard.ClientRectangle);
                }
            };

            // --- 4. Styling Tabel (Dibuat lebih tinggi/lega) ---
            // --- 4. Styling Tabel (Update agar teks panjang turun ke bawah) ---
            dgvTasks.DefaultCellStyle.WrapMode = DataGridViewTriState.True; // 1. Aktifkan bungkus teks
            dgvTasks.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; // 2. Tinggi baris menyesuaikan isi
            dgvTasks.RowTemplate.Height = 40; // 3. Tinggi minimal awal (biar tetep lega)

            dgvTasks.BackgroundColor = Color.White;
            dgvTasks.BorderStyle = BorderStyle.None;
            dgvTasks.CellBorderStyle = DataGridViewCellBorderStyle.Single; // Menggunakan garis tunggal penuh
            dgvTasks.GridColor = Color.Black; // Memberikan warna hitam pada garis
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.RowHeadersVisible = false;
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTasks.EnableHeadersVisualStyles = false;



            // Styling Header (Kepala Tabel)
            dgvTasks.ColumnHeadersHeight = 40; // Bikin header lebih tinggi
            dgvTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTasks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvTasks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTasks.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvTasks.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Styling Baris Isi (Ini yang bikin "Gak Kurus")
            dgvTasks.RowTemplate.Height = 35; // Nambahin tinggi tiap baris (tadinya cuma ~22)
            dgvTasks.DefaultCellStyle.SelectionBackColor = Color.FromArgb(26, 188, 156); // Warna pas diklik (senada gradient)
            dgvTasks.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvTasks.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; // Teks rata kiri tengah
            dgvTasks.DefaultCellStyle.Padding = new Padding(5, 0, 0, 0); // Kasih jarak dikit dari garis kiri

            // --- 5. Styling Tombol (Tanpa mengubah Posisi) ---
            StyleButton(btnTambah, Color.FromArgb(46, 204, 113));
            StyleButton(btnUbah, Color.FromArgb(52, 152, 219));
            StyleButton(btnHapus, Color.FromArgb(231, 76, 60));
            StyleButton(btnReport, Color.FromArgb(12, 171, 151));

            if (btnLogout != null)
            {
                StyleButton(btnLogout, Color.FromArgb(149, 165, 166));
                btnLogout.Text = "🚪 Logout";
                btnLogout.BringToFront();
            }

            // Pastikan semua kelihatan di atas gradient
            dgvTasks.BringToFront();
            btnTambah.BringToFront();
            btnHapus.BringToFront();
            btnUbah.BringToFront();
            btnReport.BringToFront();

        }

        // Fungsi pembantu buat bikin tombol cantik
        private void StyleButton(Button btn, Color backColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // --- TAMBAHKAN INI ---
            btn.AutoSize = false;        // Matikan hitungan otomatis biar gak menciut
            btn.Width = 100;             // Atur lebar tombol (100 sudah cukup buat teks "Tambah")
            btn.Height = 35;             // Atur tinggi tombol biar lebih proporsional
            btn.TextAlign = ContentAlignment.MiddleCenter; // Pastikan teks di tengah
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            ReportForm report = new ReportForm();
            report.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Konfirmasi sebelum logout
            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 1. Bersihkan session (opsional)
                UserSession.CurrentUserID = 0;
                UserSession.CurrentUsername = null;
                UserSession.CurrentUserRole = null;

                // 2. Tampilkan kembali LoginForm
                LoginForm login = new LoginForm();
                login.Show();

                // 3. Tutup dashboard ini
                this.Close();
            }
        }

            private void ApplyFilter()
        {
            if (dtTasks == null) return;

            DataView dv = dtTasks.DefaultView;

            // Asumsi nama control: txtSearch (TextBox) dan cmbStatusFilter (ComboBox)
            string searchText = txtSearch.Text.Replace("'", "''"); // Handle single quote agar tidak error SQL
            string statusFilter = cmbStatusFilter.SelectedItem?.ToString() ?? "Semua";

            List<string> filters = new List<string>();

            // Filter berdasarkan Judul atau Deskripsi
            if (!string.IsNullOrEmpty(searchText))
            {
                filters.Add($"(Title LIKE '%{searchText}%' OR Description LIKE '%{searchText}%')");
            }

            // Filter berdasarkan Status (Jika user memilih selain "Semua")
            if (statusFilter != "Semua")
            {
                filters.Add($"Status = '{statusFilter}'");
            }

            // Gabungkan semua filter
            dv.RowFilter = string.Join(" AND ", filters);
            dgvTasks.DataSource = dv;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }
    }
    }


      