using System.Text.Json;
using System.Text.Json.Nodes;
using EventsManagement.Domain.Enums;
using IsAuds.Domain.Dto;
using IsAuds.Domain.Models;
using IsAuds.Repository.Interface;
using IsAuds.Service.Interface;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.Extensions.Logging;

namespace IsAuds.Service.Implentation;

public class InboundEventEntryProcessor
{
    private readonly IRepository<InboundEventEntry> _repository;
    private readonly IVenueService _venueService;
    private readonly ILogger<InboundEventEntryProcessor> _logger;

    public InboundEventEntryProcessor(IRepository<InboundEventEntry> repository, IVenueService venueService, ILogger<InboundEventEntryProcessor> logger)
    {
        _repository = repository;
        _venueService = venueService;
        _logger = logger;
    }
    
    public async Task ProcessPendingEventsAsync()
    {
        var pending = await _repository.GetAllAsync(
            selector: x => x,
            predicate: e => e.Status == InboundEventStatus.Pending,
            orderBy: q => q.OrderBy(e => e.ReceivedAt),
            take: 10);

        foreach (var entry in pending)
        {
            try
            {
                entry.Status = InboundEventStatus.Processing;
                await _repository.UpdateAsync(entry);

                await ProcessEventEntry(entry);

                entry.Status = InboundEventStatus.Completed;
                entry.ProcessedAt = DateTime.UtcNow;

                _logger.LogInformation("Processed {Id} for Event {EventId}", entry.Id, entry.CreatedEventId);
            }
            catch (Exception ex)
            {
                entry.Status = InboundEventStatus.Failed;
                entry.ErrorMessage = ex.Message;
                entry.ProcessedAt = DateTime.UtcNow;

                _logger.LogError(ex, "Failed to process {Id}", entry.Id);
            }

            await _repository.UpdateAsync(entry);
        }
    }


    public async Task ProcessEventEntry(InboundEventEntry entry)
    {
        var request = JsonSerializer.Deserialize<InboundEventRequest>(entry.RawPayload);

        // 1. Find venue by city and name

        var venue = await _venueService.GetByNameAndCityAsync(request.VenueName, request.VenueCity);

        if (venue == null)
        {
            throw new InvalidOperationException($"Venue with name {request.VenueName} does not exist");
        }

        var eventCreate = new Event()
        {
            Title = request.Title,
            Description = request.Description,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = EventStatus.Draft,
            VenueId = venue.Id
        };

        foreach (var pricing in request.Pricing)
        {
            var section = venue.Sections.FirstOrDefault(x => x.Name == pricing.SectionName);

            if (section == null)
            {
                throw new InvalidOperationException($"Section with name {pricing.SectionName} does not exist");
            }

            var eventSectionPricing = new EventSectionPricing()
            {
                EventId = eventCreate.Id,
                Currency = pricing.Currency,
                Price = pricing.Price,
                SectionId = section.Id,
            };
        }
    }
}