using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SupportSystem.Desktop.Services;
using SupportSystem.Desktop.Models;

namespace SupportSystem.Desktop.Forms
{
    public class TicketDetailsForm : Form
    {
        private ApiService _apiService;
        private UserSession _session;
        private Ticket _ticket;
        private ListBox lbComments;
        private TextBox txtNewComment;
        private CheckBox cbInternal;
        private ComboBox cmbStatus;
        private Button btnAddComment;
        private Button btnUpdate;

        public TicketDetailsForm(ApiService apiService, UserSession session, Ticket ticket)
        {
            _apiService = apiService;
            _session = session;
            _ticket = ticket;
            InitializeComponent();
            LoadComments();
        }

        private void InitializeComponent()
        {
            this.Text = $"Ticket Details: {_ticket.Subject}";
            this.Size = new Size(600, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblInfo = new Label() { Text = $"From: {_ticket.CreatedBy} | Priority: {_ticket.Priority} | Status: {_ticket.Status}", Left = 20, Top = 20, Width = 540 };
            
            Label lblDesc = new Label() { Text = "Description:", Left = 20, Top = 50 };
            TextBox txtDesc = new TextBox() { Text = _ticket.Description, Left = 20, Top = 75, Width = 540, Height = 100, Multiline = true, ReadOnly = true };

            Label lblComments = new Label() { Text = "Comments:", Left = 20, Top = 190 };
            lbComments = new ListBox() { Left = 20, Top = 215, Width = 540, Height = 150 };

            txtNewComment = new TextBox() { Left = 20, Top = 380, Width = 540, Height = 60, Multiline = true };
            
            cbInternal = new CheckBox() { Text = "Internal Comment (Admin only)", Left = 20, Top = 450, Width = 250, Visible = (_session.Role == "Admin") };
            
            btnAddComment = new Button() { Text = "Add Comment", Left = 440, Top = 450, Width = 120, Height = 30 };
            btnAddComment.Click += BtnAddComment_Click;

            this.Controls.Add(lblInfo);
            this.Controls.Add(lblDesc);
            this.Controls.Add(txtDesc);
            this.Controls.Add(lblComments);
            this.Controls.Add(lbComments);
            this.Controls.Add(txtNewComment);
            this.Controls.Add(cbInternal);
            this.Controls.Add(btnAddComment);

            if (_session.Role == "Admin")
            {
                Label lblStatus = new Label() { Text = "Update Status:", Left = 20, Top = 490 };
                cmbStatus = new ComboBox() { Left = 20, Top = 515, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbStatus.Items.AddRange(new string[] { "Open", "Assigned", "Resolved", "Closed" });
                cmbStatus.SelectedItem = _ticket.Status;

                btnUpdate = new Button() { Text = "Update Status", Left = 180, Top = 515, Width = 120, Height = 30 };
                btnUpdate.Click += async (s, e) => {
                    var success = await _apiService.UpdateTicketAsync(_ticket.Id, cmbStatus.SelectedItem!.ToString()!);
                    if (success) MessageBox.Show("Status updated.");
                };

                this.Controls.Add(lblStatus);
                this.Controls.Add(cmbStatus);
                this.Controls.Add(btnUpdate);
            }
        }

        private async void LoadComments()
        {
            var comments = await _apiService.GetCommentsAsync(_ticket.Id);
            lbComments.Items.Clear();
            foreach (var c in comments)
            {
                string tag = c.IsInternal ? "[INTERNAL] " : "";
                lbComments.Items.Add($"{tag}{c.Author} ({c.CreatedAt:g}): {c.Content}");
            }
        }

        private async void BtnAddComment_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewComment.Text)) return;

            var success = await _apiService.AddCommentAsync(_ticket.Id, txtNewComment.Text, cbInternal.Checked);
            if (success)
            {
                txtNewComment.Clear();
                LoadComments();
            }
        }
    }
}
