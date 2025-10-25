using BusinessObjects.Entities;
using NguyenMinhHuyWPF.Utils;
using NguyenMinhHuyWPF.ViewModels;
using NguyenMinhHuyWPF.Views.Admin.Dialogs;
using Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace NguyenMinhHuyWPF.ViewModels.Admin
{
    public class BookingViewModel : BaseViewModel
    {
        private readonly IBookingService service = ServiceFactory.CreateBookingService();

        public ObservableCollection<BookingReservation> Bookings { get; } = new();
        public BookingReservation? SelectedBooking { get; set; }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public BookingViewModel()
        {
            AddCommand = new RelayCommand(async _ => await AddAsync());
            EditCommand = new RelayCommand(async _ => await EditAsync());
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync());
            _ = LoadAsync();
        }

        // 🔹 Load danh sách Booking
        public async Task LoadAsync()
        {
            var list = await service.GetAllAsync();
            Bookings.Clear();
            foreach (var b in list) Bookings.Add(b);
        }

        // 🔹 Thêm booking mới
        private async Task AddAsync()
        {
            var dlg = new BookingDialog();
            if (dlg.ShowDialog() == true)
            {
                // Gọi service với 2 tham số Booking + Detail
                await service.AddAsync(dlg.ViewModel.Booking, dlg.ViewModel.Detail);
                await LoadAsync();
            }
        }

        // 🔹 Sửa booking
        private async Task EditAsync()
        {
            if (SelectedBooking == null)
            {
                MessageBox.Show("Please select a booking to edit.");
                return;
            }

            var dlg = new BookingDialog();

            // TODO: nếu muốn load data cũ lên dialog thì set vào dlg.ViewModel ở đây.
            // (phần này có thể thêm sau)

            if (dlg.ShowDialog() == true)
            {
                await service.UpdateAsync(dlg.ViewModel.Booking, dlg.ViewModel.Detail);
                await LoadAsync();
            }
        }

        // 🔹 Hủy booking
        private async Task DeleteAsync()
        {
            if (SelectedBooking == null)
            {
                MessageBox.Show("Please select a booking to cancel.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Cancel booking #{SelectedBooking.BookingReservationId}?",
                "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm == MessageBoxResult.Yes)
            {
                await service.CancelAsync(SelectedBooking.BookingReservationId);
                await LoadAsync();
            }
        }
    }
}
