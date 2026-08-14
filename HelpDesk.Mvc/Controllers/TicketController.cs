using Microsoft.AspNetCore.Mvc;
using HelpDesk.Api.Models;
using HelpDesk.Mvc.Services;

namespace HelpDesk.Mvc.Controllers;

public class TicketController : Controller
{
    private readonly TicketService _ticketService;

    public TicketController(TicketService ticketService)
    {
        _ticketService = ticketService;
    }

    public async Task<IActionResult> Dashboard()
    {
        var tickets = await _ticketService.GetAllTicketsAsync() ?? new List<Ticket>();
        ViewBag.TotalTickets = tickets.Count;
        ViewBag.OpenTickets = tickets.Count(t => t.Status == "Open");
        ViewBag.ClosedTickets = tickets.Count(t => t.Status == "Closed");
        return View();
    }

    public async Task<IActionResult> Index(string status)
    {
        List<Ticket> tickets;
        if (!string.IsNullOrEmpty(status))
        {
            tickets = await _ticketService.GetTicketsByStatusAsync(status) ?? new List<Ticket>();
            ViewBag.SelectedStatus = status;
        }
        else
        {
            tickets = await _ticketService.GetAllTicketsAsync() ?? new List<Ticket>();
        }
        return View(tickets);
    }

    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket == null) return NotFound();
        return View(ticket);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Ticket ticket)
    {
        if (ModelState.IsValid)
        {
            ticket.Status = "Open";
            await _ticketService.CreateTicketAsync(ticket);
            return RedirectToAction(nameof(Index));
        }
        return View(ticket);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket == null) return NotFound();
        return View(ticket);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Ticket ticket)
    {
        if (id != ticket.Id) return BadRequest();

        if (ModelState.IsValid)
        {
            await _ticketService.UpdateTicketAsync(id, ticket);
            return RedirectToAction(nameof(Index));
        }
        return View(ticket);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket == null) return NotFound();
        return View(ticket);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _ticketService.DeleteTicketAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
