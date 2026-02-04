using System;
using System.Drawing;
using System.Windows.Forms;
using SupportSystem.Desktop.Services;
using SupportSystem.Desktop.Models;

namespace SupportSystem.Desktop.Forms
{
    public class AdminDashboard : Form
    {
        private ApiService _apiService;
        private UserSession _session;
        private DataGridView dgvTickets;
        private Button btnRefresh;
        private Button btnLogout;

        public AdminDashboard(ApiService apiService, UserSession session)
        {
            _apiService = apiService;
            _session = session;
            InitializeComponent();
            LoadTickets();
        }

        private void InitializeComponent()
        {
            this.Text = $"Admin Dashboard - {_session.Username}";
            this.Size = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            dgvTickets = new DataGridView() { Left = 20, Top = 60, Width = 840, Height = 340, AutoGenerateColumns = true, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvTickets.DoubleClick += DgvTickets_DoubleClick;

            btnRefresh = new Button() { Text = "Refresh", Left = 20, Top = 20, Width = 120, Height = 30 };
            btnRefresh.Click += (s, e) => LoadTickets();

            btnLogout = new Button() { Text = "Logout", Left = 740, Top = 20, Width = 120, Height = 30 };
            btnLogout.Click += (s, e) => { Application.Restart(); };

            this.Controls.Add(dgvTickets);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(btnLogout);
        }

        private async void LoadTickets()
        {
            var tickets = await _apiService.GetTicketsAsync();
            dgvTickets.DataSource = tickets;
        }

        private void DgvTickets_DoubleClick(object? sender, EventArgs e)
        {
            if (dgvTickets.SelectedRows.Count > 0)
            {
                var ticket = (Ticket)dgvTickets.SelectedRows[0].DataBoundItem;
                new TicketDetailsForm(_apiService, _session, ticket).ShowDialog();
                LoadTickets();
            }
        }
    }
}
