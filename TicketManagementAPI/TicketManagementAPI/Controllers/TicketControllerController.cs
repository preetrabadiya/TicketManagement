using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TicketManagementAPI.DTOs;
using TicketManagementAPI.Models;

namespace TicketManagementAPI.Controllers
{
    [ApiController]
    [Route("tickets")]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TicketsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Authorize(Roles = "USER,MANAGER")]
        public IActionResult CreateTicket(Tickets ticket)
        {
            _context.Tickets.Add(ticket);
            _context.SaveChanges();
            return Ok(ticket);
        }

        [HttpGet]
        public IActionResult GetTickets()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            IQueryable<Tickets> query = _context.Tickets;

            if (role == "SUPPORT")
                query = query.Where(t => t.AssignedToId == userId);

            if (role == "USER")
                query = query.Where(t => t.CreatedById == userId);

            return Ok(query.ToList());
        }

        [HttpPatch("{id}/assign")]
        [Authorize(Roles = "MANAGER,SUPPORT")]
        public IActionResult AssignTicket(int id, AssignDTO dto)
        {
            var ticket = _context.Tickets.Find(id);
            if (ticket == null) return NotFound();

            ticket.AssignedToId = dto.UserId;
            _context.SaveChanges();

            return Ok(ticket);
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = "MANAGER,SUPPORT")]
        public IActionResult UpdateStatus(int id, StatusDTO dto)
        {
            var ticket = _context.Tickets.Find(id);
            if (ticket == null) return NotFound();

            ticket.Status = dto.Status;

            _context.SaveChanges();
            return Ok(ticket);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "MANAGER")]
        public IActionResult DeleteTicket(int id)
        {
            var ticket = _context.Tickets.Find(id);
            if (ticket == null) return NotFound();

            _context.Tickets.Remove(ticket);
            _context.SaveChanges();

            return Ok("Deleted");
        }
    }
}