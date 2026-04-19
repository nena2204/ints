using EFCore.BulkExtensions;
using IsAuds.Domain.Models;
using IsAuds.Repository.Interface;

namespace IsAuds.Repository.Implementation;

public class VenueRepository : Repository<Venue>, IVenueRepository
{
    public VenueRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task BulkInsertOrUpdateVenuesAsync(List<Venue> venues)
    {
        await _context.BulkInsertOrUpdateAsync(venues);
    }

    public async Task BulkInsertOrUpdateSectionsAsync(List<Section> sections)
    {
        await _context.BulkInsertOrUpdateAsync(sections);
    }

    public async Task BulkInsertOrUpdateSeatsAsync(List<Seat> seats)
    {
        await _context.BulkInsertOrUpdateAsync(seats);
    }
}