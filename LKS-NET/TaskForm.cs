﻿using System;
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

namespace LKS_NET
{
    public partial class TaskForm : Form
    {
        private int TaskID = 0;

        public TaskForm()
        {
            InitializeComponent();
            LoadStatuses();
            LoadCategories();
            SetupTaskUI();
        }

        public TaskForm(int id, string title, string description, string status, int categoryId)
        {
            InitializeComponent();
            LoadStatuses();
            LoadCategories();

            this.TaskID = id;
            txtTitle.Text = title;
            txtDescription.Text = description;
            cmbStatus.SelectedItem = status;
            cmbCategory.SelectedValue = categoryId;
            SetupTaskUI();

        }

        private void LoadStatuses()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("In Progress");
            cmbStatus.Items.Add("Done");

            cmbStatus.SelectedIndex = 0;
        }

        private void LoadCategories()
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
            {
                string query = "SELECT CategoryID, CategoryName FROM Categories";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cmbCategory.DataSource = dt;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title tidak boleh kosong.", "Peringatan", MessageBoxButtons.OK);
            }

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
            {
                conn.Open();
                string query;

                if (TaskID == 0)
                {
                    query = "INSERT INTO Tasks (Title, Description, Status, CategoryID, UserID) VALUES(@Title, @Description, @Status, @CategoryID, @UserID)";
                }
                else
                {
                    query = "UPDATE Tasks SET Title=@Title, Description=@Description, Status=@Status, CategoryID=@CategoryID, UserID=@UserID WHERE TaskID=@TaskID";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                    cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@CategoryID", cmbCategory.SelectedValue);
                    cmd.Parameters.AddWithValue("@UserID", UserSession.CurrentUserID);

                    if (TaskID != 0)
                    {
                        cmd.Parameters.AddWithValue("@TaskID", TaskID);
                    }

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Data Berhasil disimpan.", "Informasi", MessageBoxButtons.OK);

                    this.DialogResult = DialogResult.OK;
                }


            }
        }

        private void SetupTaskUI()
        {
            // --- 1. Form Settings ---
            this.Size = new Size(480, 650);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;

            // --- 2. Gradient pada PANEL ---
            // Ganti 'panel1' dengan nama ID Panel background kamu
            panel1.Dock = DockStyle.Fill;
            panel1.Paint += (s, e) => {
                using (LinearGradientBrush brush = new LinearGradientBrush(panel1.ClientRectangle,
                    Color.FromArgb(135, 206, 250), // Sky Blue
                    Color.FromArgb(230, 190, 255), // Soft Purple
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, panel1.ClientRectangle);
                }
            };

            // --- 3. Header Title ---
            Label lblHeader = new Label();
            lblHeader.Text = TaskID == 0 ? "NEW TASK" : "UPDATE TASK";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(44, 62, 80);
            lblHeader.BackColor = Color.Transparent; // Agar menyatu dengan gradient panel
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point((panel1.Width - 180) / 2, 30);
            panel1.Controls.Add(lblHeader); // Masukkan ke panel
            lblHeader.BringToFront();

            // --- 4. Styling Elemen ---
            int startY = 110;
            int spacing = 85;
            int elWidth = 350;
            int centerX = (panel1.Width - elWidth) / 2;

            // Memindahkan & Merapikan kontrol ke dalam Panel
            AddStyledControlToPanel(panel1, txtTitle, "Title Task", new Point(centerX, startY), elWidth, 32);
            AddStyledControlToPanel(panel1, txtDescription, "Description", new Point(centerX, startY + spacing), elWidth, 100);
            txtDescription.Multiline = true;

            // Geser sedikit ke bawah untuk ComboBox karena Description itu tinggi (100px)
            AddStyledControlToPanel(panel1, cmbCategory, "Category", new Point(centerX, startY + spacing + 125), elWidth, 35);
            AddStyledControlToPanel(panel1, cmbStatus, "Status Progress", new Point(centerX, startY + (spacing * 2) + 140), elWidth, 35);

            // --- 5. Button Save ---
            btnSave.Parent = panel1; // Pastikan parent-nya adalah panel
            btnSave.Size = new Size(elWidth, 50);
            btnSave.Location = new Point(centerX, panel1.Height - 110);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = Color.FromArgb(72, 126, 176);
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSave.Cursor = Cursors.Hand;
            btnSave.BringToFront();
        }

        // Helper khusus untuk memasukkan kontrol ke Panel secara rapi
        private void AddStyledControlToPanel(Panel p, Control ctrl, string labelName, Point loc, int w, int h)
        {
            // Pastikan kontrol pindah ke panel jika sebelumnya di Form
            ctrl.Parent = p;

            Label lbl = new Label();
            lbl.Parent = p; // Label juga harus di dalam panel
            lbl.Text = labelName;
            lbl.Font = new Font("Segoe UI Semibold", 9);
            lbl.ForeColor = Color.FromArgb(60, 60, 60);
            lbl.BackColor = Color.Transparent;
            lbl.Location = new Point(loc.X, loc.Y - 22);
            lbl.AutoSize = true;
            lbl.BringToFront();

            ctrl.Location = loc;
            ctrl.Size = new Size(w, h);
            ctrl.Font = new Font("Segoe UI", 11);
            ctrl.BackColor = Color.White;
            ctrl.BringToFront();
        }
    }
    }

