using Microsoft.AspNetCore.Mvc;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;

namespace HelpDesk.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TicketController : ControllerBase
{
    private readonly ITicketRepository _repository;

    public TicketController(ITicketRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("All")]
    public async Task<ActionResult<IEnumerable<Ticket>>> GetAllTickets()
    {
        var tickets = await _repository.GetAllTicketsAsync();
        return Ok(tickets);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Ticket>> GetTicketById(int id)
    {
        var ticket = await _repository.GetTicketByIdAsync(id);
        if (ticket == null)
        {
            return NotFound();
        }
        return Ok(ticket);
    }

    [HttpPost]
    public async Task<ActionResult> CreateTicket(Ticket ticket)
    {
        if (ticket == null)
        {
            return BadRequest();
        }
        var id = await _repository.CreateTicketAsync(ticket);
        return CreatedAtAction(nameof(GetTicketById), new { id = id }, ticket);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateTicket(int id, Ticket ticket)
    {
        if (id != ticket.Id)
        {
            return BadRequest();
        }

        var existingTicket = await _repository.GetTicketByIdAsync(id);
        if (existingTicket == null)
        {
            return NotFound();
        }

        // To avoid tracking issues if we reuse the tracked entity
        ticket.Id = id; // Ensure ID is correct
        
        // Let's use the repository to update, but since we fetched it, we should update properties and save
        existingTicket.Title = ticket.Title;
        existingTicket.Description = ticket.Description;
        existingTicket.Priority = ticket.Priority;
        existingTicket.Status = ticket.Status;
        existingTicket.RaisedBy = ticket.RaisedBy;
        existingTicket.CreatedDate = ticket.CreatedDate;

        await _repository.UpdateTicketAsync(existingTicket);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTicket(int id)
    {
        var ticket = await _repository.GetTicketByIdAsync(id);
        if (ticket == null)
        {
            return NotFound();
        }

        await _repository.DeleteTicketAsync(id);
        return Ok();
    }

    [HttpGet("Status/{status}")]
    public async Task<ActionResult<IEnumerable<Ticket>>> GetTicketsByStatus(string status)
    {
        var tickets = await _repository.GetTicketsByStatusAsync(status);
        if (tickets == null || tickets.Count == 0)
        {
            // Requirement says GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist
            // And potentially GetTicketsByStatus_ReturnsEmptyList_WhenNoMatchingTicketExist
            return Ok(tickets);
        }
        return Ok(tickets);
    }
}
