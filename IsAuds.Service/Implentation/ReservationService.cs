using EventsManagement.Domain.Enums;
using IsAuds.Domain.Models;
using IsAuds.Repository.Interface;
using IsAuds.Service.Interface;
using Microsoft.EntityFrameworkCore;

namespace IsAuds.Service.Implentation;

public class ReservationService : IReservationService
{
    private readonly IRepository<Reservation> _reservationRepository;

    public ReservationService(IRepository<Reservation> reservationRepository)
    {
        _reservationRepository = reservationRepository;
    }

    public async Task<Reservation> InsertAsync(Guid eventId, string userId)
    {
        var reservation = new Reservation()
        {
            EventId = eventId,
            UserId = userId,
            ReservedAt = DateTime.Now,
            ExpiresAt = DateTime.Now.AddDays(10),
            Status = ReservationStatus.Pending
        };
        
        return await _reservationRepository.InsertAsync(reservation);
    }

    public async Task<Reservation> UpdateAsync(Guid reservationId, Guid eventId)
    {
        var reservation = await GetByIdNotNullAsync(reservationId);
        
        reservation.EventId = eventId;
        
        return await _reservationRepository.UpdateAsync(reservation);
        
    }

    public async Task<Reservation> ConfirmAsync(Guid reservationId)
    {
        var reservation = await GetByIdNotNullAsync(reservationId);
        
        reservation.Status = ReservationStatus.Confirmed;
        
        return await _reservationRepository.UpdateAsync(reservation);
    }

    public async Task<List<Reservation>> GetAllAsync()
    {
        var result =  await _reservationRepository.GetAllAsync(
            selector: x => x,
            include: x => x.Include(r => r.Event)
                .Include(r => r.User));
        return result.ToList();
    }

    public async Task<Reservation?> GetByIdAsync(Guid id)
    {
        return await _reservationRepository.Get(
            selector: x => x,
            predicate: x => x.Id == id);
    }

    public async Task<Reservation> GetByIdNotNullAsync(Guid id)
    {
        var result = await GetByIdAsync(id);

        if (result == null)
        {
            throw new InvalidOperationException($"Reservation with id {id} not found");
        }
        
        return result;
    }

    public async Task<Reservation> DeleteByIdAsync(Guid id)
    {
        var result = await GetByIdNotNullAsync(id);
        return await _reservationRepository.DeleteAsync(result);
    }

    public async Task<List<Reservation>> GetAllByDateReservedSince(DateTime date)
    {
        var result = await _reservationRepository.GetAllAsync(
            selector: x => x,
            predicate: x => x.Status == ReservationStatus.Pending && x.ReservedAt < date);
        return result.ToList();
    }
    
    public async Task<List<Reservation>> GetAllByEventIdAsync(Guid eventId)
    {
        var results = await _reservationRepository.GetAllAsync(
            selector: x => x,
            predicate: x => x.EventId == eventId,
            include: x => x.Include(r => r.User)
                .Include(r => r.Event));
        return results.ToList();
    }

    public async Task<Reservation> ExpireAsync(Reservation reservation)
    {
        reservation.Status = ReservationStatus.Expired;
        return await _reservationRepository.UpdateAsync(reservation);
    }
}