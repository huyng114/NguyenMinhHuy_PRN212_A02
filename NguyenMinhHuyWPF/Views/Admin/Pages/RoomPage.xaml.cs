using System.Windows.Controls;
using NguyenMinhHuyWPF.ViewModels.Admin;

namespace NguyenMinhHuyWPF.Views.Admin.Pages
{
    public partial class RoomPage : Page
    {
        private readonly RoomViewModel viewModel;

        public RoomPage()
        {
            InitializeComponent();

            viewModel = new RoomViewModel();
            DataContext = viewModel;

            this.Loaded += RoomPage_Loaded;
        }

        private async void RoomPage_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            await viewModel.LoadAsync();
        }
    }
}
