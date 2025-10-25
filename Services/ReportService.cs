using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository repo;

        public ReportService(IReportRepository repo)
        {
            this.repo = repo;
        }

        public Task<List<BookingReservation>> GetReportAsync(DateTime start, DateTime end)
            => repo.GetReportAsync(start, end);
    }
}
