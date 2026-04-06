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
using System.Drawing.Drawing2D; 

namespace LKS_NET
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
            SetupModernUI();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            LoadChart();
        }

        private void LoadChart()
        {
            using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
            {
                // Query Agregat untuk menghitung distribusi status tugas 
                string query = "SELECT Status, COUNT(TaskID) AS TotalTasks FROM Tasks GROUP BY Status";


                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                chartTasks.DataSource = dt;

                // Menentukan nama kolom untuk Sumbu X dan Sumbu Y 
                chartTasks.Series[0].XValueMember = "Status";
                chartTasks.Series[0].YValueMembers = "TotalTasks";

                // Mengubah tipe grafik menjadi bentuk kue (Pie) 
                chartTasks.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;

                chartTasks.DataBind();
            }
        }

        private void SetupModernUI()
        {
            // --- 3. Gradient Background ---
            panelReport.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(panelReport.ClientRectangle,
                    Color.FromArgb(135, 206, 250),
                    Color.FromArgb(163, 142, 255),
                    LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(brush, panelReport.ClientRectangle);
                }
            };

            }
            

        private void panelReport_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
