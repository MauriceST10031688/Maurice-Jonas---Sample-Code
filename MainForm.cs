using System;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalityApp
{
    public partial class MainForm : Form
    {
        private Button btnReportIssues;
        private Button btnLocalEvents;
        private Button btnServiceStatus;

        public MainForm()
        {
            // Remove InitializeComponent();
            SetupUI();   // Our custom UI builder
        }

        private void SetupUI()
        {
            this.Text = "Municipality App - Main Menu";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            Label lblTitle = new Label();
            lblTitle.Text = "Welcome to the Municipality App";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(120, 40);
            this.Controls.Add(lblTitle);

            // Report Issues Button
            btnReportIssues = new Button();
            btnReportIssues.Text = "Report Issues";
            btnReportIssues.Size = new Size(200, 50);
            btnReportIssues.Location = new Point(200, 100);
            btnReportIssues.BackColor = Color.SeaGreen;
            btnReportIssues.ForeColor = Color.White;
            btnReportIssues.Click += BtnReportIssues_Click;
            this.Controls.Add(btnReportIssues);

            // Local Events (disabled)
            btnLocalEvents = new Button();
            btnLocalEvents.Text = "Local Events & Announcements (Not functional yet (Disabled))";
            btnLocalEvents.Size = new Size(300, 50);
            btnLocalEvents.Location = new Point(150, 170);
            btnLocalEvents.Enabled = false;
            this.Controls.Add(btnLocalEvents);

            // Service Status (disabled)
            btnServiceStatus = new Button();
            btnServiceStatus.Text = "Service Request Status (Not functional yet (Disabled))";
            btnServiceStatus.Size = new Size(300, 50);
            btnServiceStatus.Location = new Point(150, 240);
            btnServiceStatus.Enabled = false;
            this.Controls.Add(btnServiceStatus);
        }

        private void BtnReportIssues_Click(object sender, EventArgs e)
        {
            ReportIssuesForm reportForm = new ReportIssuesForm();
            reportForm.Show();
        }
    }
}
