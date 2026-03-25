using System;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalityApp
{
    public partial class ReportIssuesForm : Form
    {
        private TextBox txtLocation;
        private ComboBox cmbCategory;
        private RichTextBox rtbDescription;
        private Button btnAttach;
        private Button btnSubmit;
        private Button btnBack;
        private Label lblEngagement;
        private ProgressBar progressBar;

        public ReportIssuesForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Report an Issue";
            this.Size = new Size(700, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Honeydew;

            Label lblTitle = new Label();
            lblTitle.Text = "Report an Issue";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(250, 20);
            this.Controls.Add(lblTitle);

            // Location
            Label lblLocation = new Label();
            lblLocation.Text = "Location:";
            lblLocation.Location = new Point(50, 80);
            lblLocation.AutoSize = true;
            this.Controls.Add(lblLocation);

            txtLocation = new TextBox();
            txtLocation.Size = new Size(500, 30);
            txtLocation.Location = new Point(150, 80);
            this.Controls.Add(txtLocation);

            // Category
            Label lblCategory = new Label();
            lblCategory.Text = "Category:";
            lblCategory.Location = new Point(50, 130);
            lblCategory.AutoSize = true;
            this.Controls.Add(lblCategory);

            cmbCategory = new ComboBox();
            cmbCategory.Size = new Size(300, 30);
            cmbCategory.Location = new Point(150, 130);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new string[] { "Sanitation", "Roads", "Utilities", "Other" });
            this.Controls.Add(cmbCategory);

            // Description
            Label lblDescription = new Label();
            lblDescription.Text = "Description:";
            lblDescription.Location = new Point(50, 180);
            lblDescription.AutoSize = true;
            this.Controls.Add(lblDescription);

            rtbDescription = new RichTextBox();
            rtbDescription.Size = new Size(500, 150);
            rtbDescription.Location = new Point(150, 180);
            this.Controls.Add(rtbDescription);

            // Attachment
            btnAttach = new Button();
            btnAttach.Text = "Attach Image/Document";
            btnAttach.Size = new Size(200, 40);
            btnAttach.Location = new Point(150, 350);
            btnAttach.BackColor = Color.SeaGreen;
            btnAttach.ForeColor = Color.White;
            btnAttach.Click += BtnAttach_Click;
            this.Controls.Add(btnAttach);

            // Submit
            btnSubmit = new Button();
            btnSubmit.Text = "Submit";
            btnSubmit.Size = new Size(120, 40);
            btnSubmit.Location = new Point(150, 410);
            btnSubmit.BackColor = Color.ForestGreen;
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Click += BtnSubmit_Click;
            this.Controls.Add(btnSubmit);

            // Engagement (Label + ProgressBar)
            lblEngagement = new Label();
            lblEngagement.Text = "We value your input!";
            lblEngagement.Location = new Point(150, 470);
            lblEngagement.AutoSize = true;
            lblEngagement.Font = new Font("Segoe UI", 10F, FontStyle.Italic, GraphicsUnit.Point);
            this.Controls.Add(lblEngagement);

            progressBar = new ProgressBar();
            progressBar.Size = new Size(300, 20);
            progressBar.Location = new Point(150, 500);
            progressBar.Value = 40; 
            this.Controls.Add(progressBar);

            // Back Button
            btnBack = new Button();
            btnBack.Text = "Back to Main Menu";
            btnBack.Size = new Size(180, 40);
            btnBack.Location = new Point(450, 500);
            btnBack.BackColor = Color.DarkGreen;
            btnBack.ForeColor = Color.White;
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);
        }

        private void BtnAttach_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Attach File";
            ofd.Filter = "Images|*.jpg;*.png;*.jpeg|Documents|*.pdf;*.docx|All Files|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("File attached: " + ofd.FileName, "Attachment", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
           
            MessageBox.Show("Thank you for submitting your report!", "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close(); // Go back to MainForm
        }
    }
}
