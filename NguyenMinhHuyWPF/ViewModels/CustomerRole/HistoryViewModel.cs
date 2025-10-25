using BusinessObjects.Entities;
using NguyenMinhHuyWPF.Utils;
using NguyenMinhHuyWPF.ViewModels;
using Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace NguyenMinhHuyWPF.ViewModels.CustomerRole
{
    public class HistoryItem
    {
        public int BookingId { get; set; }
        public string? RoomNumber { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public decimal? PricePerDay { get; set; }
        public decimal? Total => PricePerDay ?? 0 * ((EndDate?.DayNumber ?? 0) - (StartDate?.DayNumber ?? 0));
        public string? Status { get; set; }
    }

    public class HistoryViewModel : BaseViewModel
    {
        private readonly IBookingHistoryService historyService = new BookingHistoryService();
        private readonly Customer currentCustomer;

        public ObservableCollection<HistoryItem> Histories { get; } = new();

        public HistoryViewModel(Customer customer)
        {
            currentCustomer = customer;
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var bookings = await historyService.GetHistoryByCustomerIdAsync(currentCustomer.CustomerId);
            MessageBox.Show($"Bookings count: {bookings.Count}");

            Histories.Clear();

            foreach (var b in bookings)
            {
                foreach (var d in b.BookingDetails)
                {
                    Histories.Add(new HistoryItem
                    {
                        BookingId = b.BookingReservationId,
                        RoomNumber = d.Room?.RoomNumber,
                        StartDate = d.StartDate,
                        EndDate = d.EndDate,
                        PricePerDay = d.Room?.RoomPricePerDay,
                        Status = b.BookingStatus == 1 ? "Active"
                                 : b.BookingStatus == 2 ? "Canceled"
                                 : "Pending"
                    });
                }
            }
        }
    }
}
