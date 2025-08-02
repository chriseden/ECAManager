using ECAManager.Global;
using ECAManager.Models.Models;

namespace ECAManager.Services.Interfaces
{
    public interface IMeterReadingProcessorService
    {
        Task<Result<IList<MeterReadingDTO>>> ProcessMeterReadingsAsync(string? readingContent);
    }
}