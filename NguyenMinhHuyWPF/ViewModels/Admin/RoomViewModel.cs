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
    public class RoomViewModel : BaseViewModel
    {
        private readonly IRoomService service = ServiceFactory.CreateRoomService();

        public ObservableCollection<RoomInformation> Rooms { get; } = new();
        public RoomInformation? SelectedRoom { get; set; }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public RoomViewModel()
        {
            AddCommand = new RelayCommand(async _ => await AddAsync());
            EditCommand = new RelayCommand(async _ => await EditAsync());
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync());
            _ = LoadAsync();
        }

        public async Task LoadAsync()
        {
            var list = await service.GetAllAsync();
            Rooms.Clear();
            foreach (var r in list) Rooms.Add(r);
        }

        private async Task AddAsync()
        {
            var dlg = new RoomDialog();
            if (dlg.ShowDialog() == true)
            {
                await service.AddAsync(dlg.ViewModel.Model);
                await LoadAsync();
            }
        }

        private async Task EditAsync()
        {
            if (SelectedRoom == null) return;
            var dlg = new RoomDialog(SelectedRoom);
            if (dlg.ShowDialog() == true)
            {
                await service.UpdateAsync(dlg.ViewModel.Model);
                await LoadAsync();
            }
        }

        private async Task DeleteAsync()
        {
            if (SelectedRoom == null) return;
            var confirm = MessageBox.Show($"Delete room '{SelectedRoom.RoomNumber}'?", "Confirm", MessageBoxButton.YesNo);
            if (confirm == MessageBoxResult.Yes)
            {
                bool deleted = await service.SafeDeleteAsync(SelectedRoom.RoomId); // CHUẨN scaffold
                MessageBox.Show(deleted ? "Room deleted." : "Room already has booking → set inactive.");
                await LoadAsync();
            }
        }
    }
}
