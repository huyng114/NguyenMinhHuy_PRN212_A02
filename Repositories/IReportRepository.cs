using BusinessObjects.Entities;  

namespace Repositories
{
    public interface IReportRepository
    {
        Task<List<BookingReservation>> GetReportAsync(DateTime start, DateTime end);
    }
}
