using ClosedXML.Excel;
using IsAuds.Domain.Dto;
using IsAuds.Domain.Models;
using IsAuds.Repository.Interface;
using IsAuds.Service.Interface;

namespace IsAuds.Service.Implentation;

public class ExcelImportService : IExcelImportService
{
    private readonly IVenueService _venueService;
    private readonly IRepository<Event> _eventRepository;

    public ExcelImportService(IVenueService venueService, IRepository<Event> eventRepository)
    {
        _venueService = venueService;
        _eventRepository = eventRepository;
    }

    public async Task<ImportResult<EventImportDto>> ImportEventsAsync(Stream fileStream)
    {
        var result = new ImportResult<EventImportDto>();

        using var workbook = new XLWorkbook(fileStream);
        var ws = workbook.Worksheet(1);

        var expectedHeaders = new Dictionary<string, int>();
        var headerRow = ws.Row(1);
        for (int col = 1; col <= headerRow.LastCellUsed().Address.ColumnNumber; col++)
        {
            expectedHeaders[headerRow.Cell(col).GetString().Trim().ToLower()] = col;
        }

        var requiredHeaders = new[] { "title", "startdate", "enddate", "venue" };
        foreach (var h in requiredHeaders)
        {
            if (!expectedHeaders.ContainsKey(h))
            {
                result.Errors.Add(new ImportError
                {
                    Row = 1,
                    Column = h,
                    Message = $"Missing required column: '{h}'"
                });
            }
        }

        if (result.HasErrors) return result;

        var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;
        result.TotalRows = lastRow - 1;

        var venueCol = expectedHeaders["venue"];
        var requestedVenueNames = Enumerable.Range(2, lastRow - 1)
            .Select(r => ws.Cell(r, venueCol).GetString().Trim())
            .Where(name => !string.IsNullOrEmpty(name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        
        var venues = await _venueService.GetAllByNamesInAsync(requestedVenueNames);
        var venueMap = venues.ToDictionary(
            v => v.Name.ToLower(), v => v);

        // Validate rows and build DTOs
        for (int row = 2; row <= lastRow; row++)
        {
            var title = ws.Cell(row, expectedHeaders["title"]).GetString().Trim();
            if (string.IsNullOrEmpty(title))
            {
                result.Errors.Add(new ImportError
                    { Row = row, Column = "Title", Message = "Title is required" });
                continue;
            }

            if (!ws.Cell(row, expectedHeaders["startdate"]).TryGetValue(out DateTime startDate))
            {
                result.Errors.Add(new ImportError
                    { Row = row, Column = "StartDate", Message = "Invalid date format" });
                continue;
            }

            if (!ws.Cell(row, expectedHeaders["enddate"]).TryGetValue(out DateTime endDate))
            {
                result.Errors.Add(new ImportError
                    { Row = row, Column = "EndDate", Message = "Invalid date format" });
                continue;
            }

            if (endDate <= startDate)
            {
                result.Errors.Add(new ImportError
                { Row = row, Column = "EndDate",
                    Message = "End date must be after start date" });
                continue;
            }

            var venueName = ws.Cell(row, expectedHeaders["venue"]).GetString().Trim();
            if (!venueMap.TryGetValue(venueName.ToLower(), out var venue))
            {
                result.Errors.Add(new ImportError
                { Row = row, Column = "Venue",
                    Message = $"Venue '{venueName}' not found in system" });
                continue;
            }

            result.SuccessfulRecords.Add(new EventImportDto
            {
                Title = title,
                Description = expectedHeaders.ContainsKey("description")
                    ? ws.Cell(row, expectedHeaders["description"]).GetString()
                    : null,
                StartDate = startDate,
                EndDate = endDate,
                VenueName = venue.Name,
                VenueId =  venue.Id,
            });
        }
        
        return result;
    }
}