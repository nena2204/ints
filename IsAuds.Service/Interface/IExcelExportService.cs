namespace IsAuds.Service.Interface;

public interface IExcelExportService
{
    Task<byte[]> ExportToExcel(Guid eventId);
}