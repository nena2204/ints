using ClosedXML.Excel;
using IsAuds.Repository.Interface;
using IsAuds.Service.Interface;

namespace IsAuds.Service.Implentation;

public class ExcelExportService : IExcelExportService
{
    
    private readonly IReservationService _reservationService;

    public ExcelExportService(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }
    
    
    public async Task<byte[]> ExportToExcel(Guid eventId)
    {
        var reservations = await _reservationService.GetAllByEventIdAsync(eventId);
        
        using var workbook = new XLWorkbook();

        var ws = workbook.Worksheets.Add("Reservations");
        
        var headers = new[]
        {
            "Reservation ID", "User", "Reserved At",
            "Expires At", "Status", "Seats", "Section"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i+1).Value = headers[i];
        }
        
        // Style the header
        var headerRange = ws.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#4F46E5");
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        int row = 2;

        foreach (var reservation in reservations)
        {
            ws.Cell(row, 1).Value = reservation.Id.ToString();
            ws.Cell(row, 2).Value = $"{reservation.User.FirstName} {reservation.User.LastName}";
            ws.Cell(row, 3).Value = reservation.ReservedAt;
            ws.Cell(row, 4).Value = reservation.ExpiresAt;
            ws.Cell(row, 5).Value = reservation.Status.ToString();
            ws.Cell(row, 6).Value = reservation.SeatReservations.Count.ToString();
            ws.Cell(row, 7).Value = string.Join(", ",
                reservation.SeatReservations
                    .Select(sr => sr.Seat.Section.Name)
                    .Distinct());
            
            row++;
        }
        
        // Format date columns
        ws.Column(3).Style.DateFormat.Format = "yyyy-MM-dd HH:mm";
        ws.Column(4).Style.DateFormat.Format = "yyyy-MM-dd HH:mm";

        // Auto-fit columns
        ws.Columns().AdjustToContents();

        // Add auto-filter
        ws.RangeUsed()?.SetAutoFilter();

        // Freeze header row
        ws.SheetView.FreezeRows(1);
        
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}