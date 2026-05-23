using IsAuds.Domain.Dto;

namespace IsAuds.Service.Interface;


public interface IExcelImportService
{
    public Task<ImportResult<EventImportDto>> ImportEventsAsync(Stream fileStream);
}