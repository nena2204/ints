using System.Text.Json;
using System.Text.Json.Nodes;
using EventsManagement.Domain.Enums;
using IsAuds.Domain.Dto;
using IsAuds.Domain.Models;
using IsAuds.Repository.Interface;
using IsAuds.Service.Interface;
using Microsoft.AspNetCore.Mvc.Diagnostics;

namespace IsAuds.Service.Implentation;

public class InboundEventEntryProcessor
{
    private readonly IRepository<InboundEventEntry> _repository;
    private readonly IVenueService _venueService;

    public InboundEventEntryProcessor(IRepository<InboundEventEntry> repository, IVenueService venueService)
    {
        _repository = repository;
        _venueService = venueService;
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