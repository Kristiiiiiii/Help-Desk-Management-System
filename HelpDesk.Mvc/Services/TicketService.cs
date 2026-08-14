using HelpDesk.Api.Models;

namespace HelpDesk.Mvc.Services;

public class TicketService
{
    private readonly HttpClient _httpClient;

    public TicketService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Ticket>> GetAllTicketsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Ticket>>("api/Ticket/All");
    }

    public async Task<Ticket> GetTicketByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Ticket>($"api/Ticket/{id}");
    }

    public async Task CreateTicketAsync(Ticket ticket)
    {
        ticket.CreatedDate = DateTime.Now;
        await _httpClient.PostAsJsonAsync("api/Ticket", ticket);
    }

    public async Task UpdateTicketAsync(int id, Ticket ticket)
    {
        await _httpClient.PutAsJsonAsync($"api/Ticket/{id}", ticket);
    }

    public async Task DeleteTicketAsync(int id)
    {
        await _httpClient.DeleteAsync($"api/Ticket/{id}");
    }

    public async Task<List<Ticket>> GetTicketsByStatusAsync(string status)
    {
        return await _httpClient.GetFromJsonAsync<List<Ticket>>($"api/Ticket/Status/{status}");
    }
}
