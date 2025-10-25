using BusinessObjects.Entities;
using NguyenMinhHuyWPF.ViewModels;
using NguyenMinhHuyWPF.Utils;
using Services;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Threading.Tasks;

namespace NguyenMinhHuyWPF.ViewModels.Admin
{
    public class BookingDialogViewModel : BaseViewModel
    {
        private readonly IBookingService bookingService = ServiceFactory.CreateBookingService();
        private readonly ICustomerService customerService = ServiceFactory.CreateCustomerService();
        private readonly IRoomService roomService = ServiceFactory.CreateRoomService();

        public BookingReservation Booking { get; set; } = new();
        public BookingDetail Detail { get; set; } = new();

        public string DialogTitle { get; set; } = "Booking";

        public ObservableCollection<Customer> Customers { get; set; } = new();
        public ObservableCollection<RoomInformation> Rooms { get; set; } = new();

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public bool DialogResult { get; private set; }

        public BookingDialogViewModel()
        {
            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => Cancel());
            _ = LoadLookupAsync();
        }

        private async Task LoadLookupAsync()
        {
            var customers = await customerService.GetAllAsync();
            var rooms = await roomService.GetAllAsync();

            Customers.Clear();
            Rooms.Clear();
            foreach (var c in customers) Customers.Add(c);
            foreach (var r in rooms) Rooms.Add(r);
        }

        private void Save()
        {
            if (Booking.CustomerId == 0 || Detail.RoomId == 0)
            {
                MessageBox.Show("Please select Customer and Room.");
                return;
            }
            if (Detail.StartDate > Detail.EndDate)
            {
                MessageBox.Show("End Date must be after Start Date.");
                return;
            }

            DialogResult = true;
        }

        private void Cancel() => DialogResult = false;
    }
}
