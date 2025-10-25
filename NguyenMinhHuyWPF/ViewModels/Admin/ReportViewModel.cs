using BusinessObjects.Entities;
using NguyenMinhHuyWPF.Utils;
using NguyenMinhHuyWPF.ViewModels;
using Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace NguyenMinhHuyWPF.ViewModels.Admin
{
    public class ReportItem
    {
        public int BookingId { get; set; }
        public string? CustomerName { get; set; }
        public DateTime? BookingDate { get; set; }
        public decimal? Total { get; set; }
    }

    public class ReportViewModel : BaseViewModel
    {
        private readonly IReportService reportService = ServiceFactory.CreateReportService();

        public DateTime StartDate { get; set; } = DateTime.Now.AddMonths(-1);
        public DateTime EndDate { get; set; } = DateTime.Now;
        public ObservableCollection<ReportItem> Reports { get; } = new();

        public ICommand GenerateCommand { get; }

        public decimal TotalRevenue => Reports.Sum(r => r.Total ?? 0);

        public ReportViewModel()
        {
            GenerateCommand = new RelayCommand(async _ => await GenerateAsync());
        }

        public async Task GenerateAsync()
        {
            // Giờ truyền DateTime trực tiếp, không cần FromDateTime
            var data = await reportService.GetReportAsync(StartDate, EndDate);

            Reports.Clear();

            foreach (var b in data)
            {
                decimal sum = 0;
                if (b.BookingDetails != null)
                {
                    foreach (var d in b.BookingDetails)
                        sum += d.Room?.RoomPricePerDay ?? 0;
                }

                Reports.Add(new ReportItem
                {
                    BookingId = b.BookingReservationId,
                    CustomerName = b.Customer?.CustomerFullName,
                    BookingDate = b.BookingDate?.ToDateTime(TimeOnly.MinValue),
                    Total = sum
                });
            }

            OnPropertyChanged(nameof(TotalRevenue));
        }
    }
}
