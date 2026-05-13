using IsAuds.Domain.Dto.Email;
using IsAuds.Domain.Models;
using IsAuds.Repository.Interface;
using IsAuds.Service.Interface;
using Microsoft.EntityFrameworkCore;

namespace IsAuds.Service.Implentation;

public class TicketService : ITicketService
{
    
    private readonly IRepository<Ticket> _ticketRepository;
    private readonly IRepository<SeatReservation> _seatReservationRepository;
    private readonly IEmailQueue _emailQueue;

    public TicketService(IRepository<Ticket> ticketRepository, IRepository<SeatReservation> seatReservationRepository, IEmailQueue emailQueue)
    {
        _ticketRepository = ticketRepository;
        _seatReservationRepository = seatReservationRepository;
        _emailQueue = emailQueue;
    }
    
    
    public async Task<Ticket> Issue(Guid eventId, Guid seatReservationId)
    {
        var ticket = new Ticket()
        {
            Barcode = Guid.NewGuid().ToString("N"),
            EventId = eventId,
            IssuedAt = DateTime.Now,
            SeatReservationId = seatReservationId
        };
        
        
        ticket = await _ticketRepository.InsertAsync(ticket);
        
        var reservation = await _seatReservationRepository.Get(
            selector: x => x.Reservation, 
            predicate: x => x.Id == seatReservationId,
            include: x => x.Include(r => r.Event)
                .Include(r => r.Reservation.User));


        _emailQueue.EnqueueAsync(new EmailMessage()
        {
            To = reservation.User.Email,
            Subject = $"Your Ticket for {reservation.Event.Title}",
            HtmlBody = $"""
                        <h2>Ticket Confirmed!</h2>
                        <p>Event: <strong>{reservation.Event.Title}</strong></p>
                        <p>Date: {reservation.Event.StartDate:MMMM dd, yyyy}</p>
                        <p>Barcode: <strong>{ticket.Barcode}</strong></p>
                        <p>Thank you for your purchase!</p>
                        """
        });
        
        return ticket;

    }
}