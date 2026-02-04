using System;
using System.Drawing;
using System.Windows.Forms;
using SupportSystem.Desktop.Services;

namespace SupportSystem.Desktop.Forms
{
    public class CreateTicketForm : Form
    {
        private ApiService _apiService;
        private TextBox txtSubject;
        private TextBox txtDescription;
        private ComboBox cmbPriority;
        private Button btnSubmit;

        public CreateTicketForm(ApiService apiService)
        {
            _apiService = apiService;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Create New Support Ticket";
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblSubject = new Label() { Text = "Subject:", Left = 20, Top = 20, Width = 340 };
            txtSubject = new TextBox() { Left = 20, Top = 45, Width = 340 };

            Label lblDesc = new Label() { Text = "Description:", Left = 20, Top = 80, Width = 340 };
            txtDescription = new TextBox() { Left = 20, Top = 105, Width = 340, Height = 150, Multiline = true };

            Label lblPriority = new Label() { Text = "Priority:", Left = 20, Top = 270, Width = 340 };
            cmbPriority = new ComboBox() { Left = 20, Top = 295, Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPriority.Items.AddRange(new string[] { "Low", "Medium", "High" });
            cmbPriority.SelectedIndex = 0;

            btnSubmit = new Button() { Text = "Submit Ticket", Left = 20, Top = 340, Width = 340, Height = 40 };
            btnSubmit.Click += BtnSubmit_Click;

            this.Controls.Add(lblSubject);
            this.Controls.Add(txtSubject);
            this.Controls.Add(lblDesc);
            this.Controls.Add(txtDescription);
            this.Controls.Add(lblPriority);
            this.Controls.Add(cmbPriority);
            this.Controls.Add(btnSubmit);
        }

        private async void BtnSubmit_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubject.Text) || string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            var success = await _apiService.CreateTicketAsync(txtSubject.Text, txtDescription.Text, cmbPriority.SelectedItem!.ToString()!);
            if (success)
            {
                MessageBox.Show("Ticket created successfully.");
                this.Close();
            }
            else
            {
                MessageBox.Show("Error creating ticket.");
            }
        }
    }
}
