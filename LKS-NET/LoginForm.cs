using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace LKS_NET
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            SetupLoginUI();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username dan Password tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK);
                return;
            }

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT UserID, Username, Role FROM Users WHERE Username = @Username AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                UserSession.CurrentUserID = Convert.ToInt32(reader["UserID"]);
                                UserSession.CurrentUsername = reader["Username"].ToString();
                                UserSession.CurrentUserRole = reader["Role"].ToString();

                                MessageBox.Show("Login berhasil sebagai " + UserSession.CurrentUserRole, "Sukses", MessageBoxButtons.OK);

                                DashboardForm dashboard = new DashboardForm();
                                dashboard.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Username atau Password salah!", "Kesalahan", MessageBoxButtons.OK);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK);
                }
            }
        }

        private void SetupLoginUI()
        {
            // --- 1. Form Settings ---
            this.Text = "✨ Login System";
            this.Size = new Size(500, 480);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- 2. Gradient Background pada Panel ---
            panelLogin.Dock = DockStyle.Fill;
            panelLogin.Paint += (s, e) => {
                using (LinearGradientBrush brush = new LinearGradientBrush(panelLogin.ClientRectangle,
                    Color.FromArgb(135, 206, 250), // Sky Blue
                    Color.FromArgb(163, 142, 255), // Soft Purple
                    LinearGradientMode.ForwardDiagonal)) // Diagonal biar lebih aesthetic
                {
                    e.Graphics.FillRectangle(brush, panelLogin.ClientRectangle);
                }
            };

            // --- 3. UI Elements Styling ---
            int elWidth = 300;
            int centerX = (panelLogin.Width - elWidth) / 2;

            // Judul
            Label lblTitle = new Label();
            lblTitle.Text = "🔐USER LOGIN";
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point((panelLogin.Width - 240) / 2, 60);
            panelLogin.Controls.Add(lblTitle);

            // Styling TextBox (Tanpa Placeholder, dengan Label di atas)
            ConfigureInput(txtUsername, centerX, 160, elWidth, "Username");
            ConfigureInput(txtPassword, centerX, 230, elWidth, "Password"); // Jarak y ditambah sedikit agar tidak tumpang tindih
            txtPassword.PasswordChar = '●';

            // Styling Button
            btnLogin.Size = new Size(elWidth, 50);
            btnLogin.Location = new Point(centerX, 310);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.BackColor = Color.FromArgb(72, 126, 176);
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Parent = panelLogin;
            btnLogin.BringToFront();

            panelLogin.Invalidate();
        }

        private void ConfigureInput(TextBox txt, int x, int y, int w, string labelText)
        {
            int lebarBox = 260;
            int tinggiBox = 30;
            int xTengah = (panelLogin.Width - lebarBox) / 2;

            // Tambahkan Label di atas Box
            Label lblInput = new Label();
            lblInput.Text = labelText;
            lblInput.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblInput.ForeColor = Color.White;
            lblInput.BackColor = Color.Transparent;
            lblInput.AutoSize = true;
            lblInput.Location = new Point(xTengah, y - 20); // Letakkan 20px di atas box
            lblInput.Parent = panelLogin;

            // Buat Panel sebagai "Background" putihnya
            Panel pnlBackground = new Panel();
            pnlBackground.Size = new Size(lebarBox, tinggiBox);
            pnlBackground.Location = new Point(xTengah, y);
            pnlBackground.BackColor = Color.White;
            pnlBackground.Parent = panelLogin;

            // Atur TextBox-nya di dalam Panel tadi
            txt.Parent = pnlBackground;
            txt.BorderStyle = BorderStyle.None;
            txt.AutoSize = true;
            txt.BackColor = Color.White;
            txt.TextAlign = HorizontalAlignment.Center;
            txt.Font = new Font("Segoe UI", 12f);

            txt.Width = pnlBackground.Width - 10;
            int yTengah = (pnlBackground.Height - txt.Height) / 2;
            txt.Location = new Point(5, yTengah);

            txt.BringToFront();
            // SetPlaceholder dihapus sesuai permintaan
        }
        // --- FIX ERROR CS0103: Method SetPlaceholder ---
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        private void SetPlaceholder(TextBox txt, string placeholder)
        {
            SendMessage(txt.Handle, 0x1501, 1, placeholder);
        }
    }
}