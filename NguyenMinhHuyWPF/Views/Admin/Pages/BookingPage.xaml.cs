using System.Windows.Controls;
using NguyenMinhHuyWPF.ViewModels.Admin;

namespace NguyenMinhHuyWPF.Views.Admin.Pages
{
    public partial class BookingPage : Page
    {
        public BookingPage()
        {
            InitializeComponent();
            DataContext = new BookingViewModel();
        }
    }
}
