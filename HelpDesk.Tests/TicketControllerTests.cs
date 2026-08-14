using Moq;
using Microsoft.AspNetCore.Mvc;
using HelpDesk.Api.Controllers;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Xunit;

namespace HelpDesk.Tests;

public class TicketControllerTests
{
    private readonly Mock<ITicketRepository> _mockRepo;
    private readonly TicketController _controller;

    public TicketControllerTests()
    {
        _mockRepo = new Mock<ITicketRepository>();
        _controller = new TicketController(_mockRepo.Object);
    }

    [Fact]
    public async Task GetAllTickets_ReturnsOkResult_WhenTicketsExist()
    {
        // Arrange
        var tickets = new List<Ticket>
        {
            new Ticket { Id = 1, Title = "Issue 1" },
            new Ticket { Id = 2, Title = "Issue 2" }
        };
        _mockRepo.Setup(repo => repo.GetAllTicketsAsync()).ReturnsAsync(tickets);

        // Act
        var result = await _controller.GetAllTickets();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
        Assert.Equal(2, returnTickets.Count);
    }

    [Fact]
    public async Task GetTicketById_ReturnsOkResult_WhenTicketExists()
    {
        // Arrange
        var ticketId = 1;
        var ticket = new Ticket { Id = ticketId, Title = "Test Issue" };
        _mockRepo.Setup(repo => repo.GetTicketByIdAsync(ticketId)).ReturnsAsync(ticket);

        // Act
        var result = await _controller.GetTicketById(ticketId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnTicket = Assert.IsType<Ticket>(okResult.Value);
        Assert.Equal(ticketId, returnTicket.Id);
    }

    [Fact]
    public async Task GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist()
    {
        // Arrange
        var ticketId = 99;
        _mockRepo.Setup(repo => repo.GetTicketByIdAsync(ticketId)).ReturnsAsync((Ticket)null);

        // Act
        var result = await _controller.GetTicketById(ticketId);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully()
    {
        // Arrange
        var ticket = new Ticket { Id = 1, Title = "New Issue" };
        _mockRepo.Setup(repo => repo.CreateTicketAsync(ticket)).ReturnsAsync(ticket.Id);

        // Act
        var result = await _controller.CreateTicket(ticket);

        // Assert
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(_controller.GetTicketById), createdAtActionResult.ActionName);
        Assert.Equal(ticket.Id, createdAtActionResult.RouteValues["id"]);
    }

    [Fact]
    public async Task CreateTicket_ReturnsBadRequest_WhenTicketIsNull()
    {
        // Arrange
        Ticket ticket = null;

        // Act
        var result = await _controller.CreateTicket(ticket);

        // Assert
        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketExist()
    {
        // Arrange
        var status = "Open";
        var tickets = new List<Ticket>
        {
            new Ticket { Id = 1, Status = status }
        };
        _mockRepo.Setup(repo => repo.GetTicketsByStatusAsync(status)).ReturnsAsync(tickets);

        // Act
        var result = await _controller.GetTicketsByStatus(status);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
        Assert.Single(returnTickets);
    }
}
