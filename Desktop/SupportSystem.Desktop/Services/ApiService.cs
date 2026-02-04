using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RestSharp;
using Newtonsoft.Json;
using SupportSystem.Desktop.Models;

namespace SupportSystem.Desktop.Services
{
    public class ApiService
    {
        private readonly RestClient _client;
        private string? _token;

        public ApiService(string baseUrl)
        {
            _client = new RestClient(baseUrl);
        }

        public async Task<UserSession?> LoginAsync(string username, string password)
        {
            var request = new RestRequest("api/login", Method.Post);
            request.AddJsonBody(new { Username = username, Password = password });

            var response = await _client.ExecuteAsync(request);
            if (response.IsSuccessful && response.Content != null)
            {
                var session = JsonConvert.DeserializeObject<UserSession>(response.Content);
                _token = session?.Token;
                return session;
            }
            return null;
        }

        public async Task<List<Ticket>> GetTicketsAsync()
        {
            var request = new RestRequest("api/tickets", Method.Get);
            if (_token != null) request.AddHeader("Authorization", $"Bearer {_token}");

            var response = await _client.ExecuteAsync(request);
            if (response.IsSuccessful && response.Content != null)
            {
                return JsonConvert.DeserializeObject<List<Ticket>>(response.Content) ?? new List<Ticket>();
            }
            return new List<Ticket>();
        }

        public async Task<bool> CreateTicketAsync(string subject, string description, string priority)
        {
            var request = new RestRequest("api/tickets", Method.Post);
            if (_token != null) request.AddHeader("Authorization", $"Bearer {_token}");
            request.AddJsonBody(new { Subject = subject, Description = description, Priority = priority });

            var response = await _client.ExecuteAsync(request);
            return response.IsSuccessful;
        }

        public async Task<List<Comment>> GetCommentsAsync(int ticketId)
        {
            var request = new RestRequest($"api/tickets/{ticketId}/comments", Method.Get);
            if (_token != null) request.AddHeader("Authorization", $"Bearer {_token}");

            var response = await _client.ExecuteAsync(request);
            if (response.IsSuccessful && response.Content != null)
            {
                return JsonConvert.DeserializeObject<List<Comment>>(response.Content) ?? new List<Comment>();
            }
            return new List<Comment>();
        }

        public async Task<bool> AddCommentAsync(int ticketId, string content, bool isInternal = false)
        {
            var request = new RestRequest($"api/tickets/{ticketId}/comments", Method.Post);
            if (_token != null) request.AddHeader("Authorization", $"Bearer {_token}");
            request.AddJsonBody(new { Content = content, IsInternal = isInternal });

            var response = await _client.ExecuteAsync(request);
            return response.IsSuccessful;
        }

        public async Task<bool> UpdateTicketAsync(int ticketId, string status, int? assignedToId = null)
        {
            var request = new RestRequest($"api/tickets/{ticketId}", Method.Patch);
            if (_token != null) request.AddHeader("Authorization", $"Bearer {_token}");
            request.AddJsonBody(new { Status = status, AssignedToId = assignedToId });

            var response = await _client.ExecuteAsync(request);
            return response.IsSuccessful;
        }
    }
}
