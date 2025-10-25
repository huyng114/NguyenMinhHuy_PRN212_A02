using BusinessObjects.Entities;
using DataAccess.DAO;

namespace Repositories
{
    public class ReportRepository : IReportRepository
    {
        public Task<List<BookingReservation>> GetReportAsync(DateTime start, DateTime end)
            => ReportDAO.Instance.GetReportAsync(start, end);
    }
}
