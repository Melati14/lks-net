namespace LKS_NET
{
    partial class ReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartTasks = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelReport = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.chartTasks)).BeginInit();
            this.SuspendLayout();
            // 
            // chartTasks
            // 
            chartArea1.Name = "ChartArea1";
            this.chartTasks.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartTasks.Legends.Add(legend1);
            this.chartTasks.Location = new System.Drawing.Point(90, 60);
            this.chartTasks.Name = "chartTasks";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartTasks.Series.Add(series1);
            this.chartTasks.Size = new System.Drawing.Size(628, 300);
            this.chartTasks.TabIndex = 0;
            this.chartTasks.Text = "chart1";
            // 
            // panelReport
            // 
            this.panelReport.Location = new System.Drawing.Point(0, 0);
            this.panelReport.Name = "panelReport";
            this.panelReport.Size = new System.Drawing.Size(806, 458);
            this.panelReport.TabIndex = 1;
            this.panelReport.Paint += new System.Windows.Forms.PaintEventHandler(this.panelReport_Paint);
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.chartTasks);
            this.Controls.Add(this.panelReport);
            this.Name = "ReportForm";
            this.Text = "ReportForm";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartTasks)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartTasks;
        private System.Windows.Forms.Panel panelReport;
    }
}