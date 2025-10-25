using Services;
using Repositories;

namespace NguyenMinhHuyWPF.Utils
{
    public static class ServiceFactory
    {
        public static ICustomerService CreateCustomerService()
            => new CustomerService(new CustomerRepository());

        public static IRoomService CreateRoomService()
            => new RoomService(new RoomRepository());

        public static IBookingService CreateBookingService()
            => new BookingService(new BookingRepository());

        public static IReportService CreateReportService()
            => new ReportService(new ReportRepository());
    }
}
