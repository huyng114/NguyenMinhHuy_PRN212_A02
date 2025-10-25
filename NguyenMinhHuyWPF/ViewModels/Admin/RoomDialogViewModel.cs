using BusinessObjects.Entities;
using NguyenMinhHuyWPF.Utils;
using NguyenMinhHuyWPF.ViewModels;
using Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace NguyenMinhHuyWPF.ViewModels.Admin
{
    public class RoomDialogViewModel : BaseViewModel
    {
        private readonly IRoomService roomService = ServiceFactory.CreateRoomService();

        public RoomInformation Model { get; set; } = new();
        public string DialogTitle { get; set; } = "Room";
        public bool IsNew { get; set; } = true;

        public ObservableCollection<RoomType> RoomTypes { get; set; } = new();

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public bool DialogResult { get; private set; }

        public RoomDialogViewModel(RoomInformation? model = null)
        {
            if (model != null)
            {
                Model = new RoomInformation
                {
                    RoomId= model.RoomId,
                    RoomNumber = model.RoomNumber,
                    RoomDetailDescription = model.RoomDetailDescription,
                    RoomMaxCapacity = model.RoomMaxCapacity,
                    RoomTypeId= model.RoomTypeId,
                    RoomStatus = model.RoomStatus,
                    RoomPricePerDay = model.RoomPricePerDay
                };
                DialogTitle = "Edit Room";
                IsNew = false;
            }
            else
            {
                DialogTitle = "New Room";
                IsNew = true;
            }

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => Cancel());
            _ = LoadRoomTypesAsync();
        }

        private async Task LoadRoomTypesAsync()
        {
            var types = await roomService.GetTypesAsync();
            RoomTypes.Clear();
            foreach (var t in types) RoomTypes.Add(t);
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Model.RoomNumber))
            {
                MessageBox.Show("Room number is required");
                return;
            }
            if (Model.RoomTypeId== 0)
            {
                MessageBox.Show("Please select a room type");
                return;
            }
            DialogResult = true;
        }

        private void Cancel() => DialogResult = false;
    }
}
