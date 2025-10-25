using BusinessObjects.Entities;

namespace Services
{
    public interface IReportService
    {
        Task<List<BookingReservation>> GetReportAsync(DateTime start, DateTime end);
    }
}
